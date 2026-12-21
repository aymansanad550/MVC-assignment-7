using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementSystemG02.Controllers
{
    // Session 07: only signed-in staff can manage the gym
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        // List All Plans
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);

            return View(plans); // Passing Plans To The Index View
        }

        #region Edit [GET & POST]

        // Open The Edit Form Filled With The Plan Data
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan id";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planService.GetPlanToUpdateAsync(id, ct);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan can't be edited (not found, inactive, or it has current memberships)";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaxDays = 365;

            return View(plan);
        }

        // Save The Changes, Then Redirect (Post / Redirect / Get)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MaxDays = 365;
                return View(updatedPlan);
            }

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan updated successfully";
            else
                TempData["ErrorMessage"] = "Failed to update the plan";

            return RedirectToAction(nameof(Index));
        }

        #endregion

        // Activate / Deactivate: it changes data, so it is a POST with an anti-forgery token
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleStatusAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan status changed successfully";
            else
                TempData["ErrorMessage"] = "Failed to change the plan status";

            return RedirectToAction(nameof(Index));
        }
    }
}
