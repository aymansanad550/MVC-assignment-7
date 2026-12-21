using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG02.Controllers
{
    /// <summary>
    /// Session 07 - Analytics module. The signed-in user's dashboard: the KPI cards, the session
    /// bar and the coverage ring, all fed by AnalyticsService.
    /// </summary>
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(IAnalyticsService analyticsService, UserManager<ApplicationUser> userManager)
        {
            _analyticsService = analyticsService;
            _userManager = userManager;
        }

        // GET /Dashboard
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user!);
            var role = roles.FirstOrDefault() ?? "Staff";

            var model = await _analyticsService.GetDashboardAsync(user!.FullName, user.UserName!, role, ct);

            return View(model);
        }
    }
}
