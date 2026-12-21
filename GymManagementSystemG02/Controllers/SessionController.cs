using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementSystemG02.Controllers
{
    // Session 07: only signed-in staff can manage the gym
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerRepository _trainerRepository;

        public SessionController(ISessionService sessionService, ITrainerRepository trainerRepository)
        {
            _sessionService = sessionService;
            _trainerRepository = trainerRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null) return NotFound();

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await FillTrainersAsync(ct);
            return View(new CreateSessionViewModel { StartDate = DateTime.Now.AddDays(1).Date.AddHours(18), EndDate = DateTime.Now.AddDays(1).Date.AddHours(19) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await FillTrainersAsync(ct);
                return View(model);
            }

            var error = await _sessionService.CreateSessionAsync(model, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await FillTrainersAsync(ct);
                return View(model);
            }

            TempData["Success"] = "Session scheduled.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null) return NotFound();

            await FillTrainersAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await FillTrainersAsync(ct);
                return View(model);
            }

            var error = await _sessionService.UpdateSessionAsync(id, model, ct);

            if (error is not null)
            {
                ModelState.AddModelError(string.Empty, error);
                await FillTrainersAsync(ct);
                return View(model);
            }

            TempData["Success"] = "Session updated.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null) return NotFound();

            return View(session);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var deleted = await _sessionService.DeleteSessionAsync(id, ct);

            TempData[deleted ? "Success" : "Error"] = deleted
                ? "Session deleted."
                : "This session can't be deleted while it is ongoing.";

            return RedirectToAction(nameof(Index));
        }

        private async Task FillTrainersAsync(CancellationToken ct)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
