using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementSystemG02.Controllers
{
    // Session 07: only signed-in staff can manage the gym
    [Authorize]
    public class PlansController : Controller
    {
        // BaseUrl/Plans/Test
        public IActionResult Test()
        {
            return View(); // Razor Page Test
        }
    }
}
