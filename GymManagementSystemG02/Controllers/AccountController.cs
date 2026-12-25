using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Models;
using GymManagementSystemG02.Services.Classes;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG02.Controllers
{
    /// <summary>
    /// Session 07 - Identity.
    /// Login (GET + POST), Logout (POST), AccessDenied, Forget Password, CheckYourInbox and
    /// Reset Password. There is no Register action on purpose: staff accounts are seeded.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMailService mailService,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
            _logger = logger;
        }

        // GET /Account/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // POST /Account/Login
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The form asks for the email (that is what staff know), but Identity signs a user in by
            // UserName. So find the account by email first, then hand Identity the UserName it knows.
            var user = await _userManager.FindByEmailAsync(model.UserName);

            if (user is null)
            {
                // Same generic message as a wrong password: never reveal which emails exist.
                ModelState.AddModelError(string.Empty, "Wrong email or password.");
                return View(model);
            }

            // PasswordSignInAsync checks the password and, when it matches, creates the auth cookie.
            // lockoutOnFailure: 5 wrong tries lock the account for 5 minutes (see Program.cs).
            var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                _logger.LogInformation("[Identity] {UserName} signed in.", model.UserName);

                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Dashboard");
            }

            if (result.IsLockedOut)
            {
                // One generic message: never tell an anonymous visitor which accounts exist.
                ModelState.AddModelError(string.Empty, "This account is locked for 5 minutes after 5 wrong attempts. Try again later.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Wrong email or password.");
            return View(model);
        }

        // POST /Account/Logout
        // POST, not GET: a GET link could log the user out from an <img> on another site.
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        // GET /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET /Account/ForgetPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgetPassword()
        {
            return View(new ForgetPasswordViewModel());
        }

        // POST /Account/ForgetPassword
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                // A signed, one-time token that proves the request came from this email.
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                // A full absolute link, built from the request itself (scheme + host + route).
                var resetLink = Url.Action(nameof(ResetPassword), "Account",
                    new { email = user.Email, token }, protocol: Request.Scheme)!;

                await _mailService.SendEmailAsync(new Email
                {
                    To = user.Email!,
                    Subject = "Reset your password - Route Gym Management",
                    Body = EmailTemplates.ResetPassword(user.FullName, resetLink)
                }, ct);

                _logger.LogInformation("[Identity] Password reset link generated for {Email}.", user.Email);
            }

            // The same page for every email, registered or not, so nobody can test which emails exist.
            return RedirectToAction(nameof(CheckYourInbox));
        }

        // GET /Account/CheckYourInbox
        [HttpGet]
        [AllowAnonymous]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        // GET /Account/ResetPassword?email=...&token=...
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction(nameof(Login));
            }

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        // POST /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                // Same message as a bad token: nothing to learn about which emails exist.
                ModelState.AddModelError(string.Empty, "The reset link is not valid any more. Ask for a new one.");
                return View(model);
            }

            // ResetPasswordAsync checks the token itself; a used, expired or tampered token fails here.
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            _logger.LogInformation("[Identity] Password changed for {Email}.", user.Email);

            TempData["Success"] = "Your password was changed. Sign in with the new one.";
            return RedirectToAction(nameof(Login));
        }
    }
}
