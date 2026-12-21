using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementSystemG02.Controllers
{
    // Session 07: only signed-in staff can manage the gym
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await FillDropdownsAsync(ct);

            // The member details page links here with ?memberId=, so the dropdown arrives preselected
            return View(new CreateMembershipViewModel
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await FillDropdownsAsync(ct);
                return View(model);
            }

            var error = await _membershipService.CreateMembershipAsync(model, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await FillDropdownsAsync(ct);
                return View(model);
            }

            TempData["Success"] = "Membership created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var cancelled = await _membershipService.CancelMembershipAsync(id, ct);

            TempData[cancelled ? "Success" : "Error"] = cancelled
                ? "Membership cancelled."
                : "There is no current membership to cancel.";

            return RedirectToAction(nameof(Index));
        }

        private async Task FillDropdownsAsync(CancellationToken ct)
        {
            var members = await _membershipService.GetMembersWithoutCurrentMembershipAsync(ct);
            var plans = await _membershipService.GetActivePlansAsync(ct);

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans.Select(P => new { P.Id, Label = $"{P.Name} - {P.DurationDays} days" }), "Id", "Label");
        }
    }
}
