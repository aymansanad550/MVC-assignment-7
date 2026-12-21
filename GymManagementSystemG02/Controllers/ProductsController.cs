using Microsoft.AspNetCore.Mvc;
using GymManagementSystemG02.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymManagementSystemG02.Controllers
{
    // CLR
    //[Route("[controller]")]
    // Session 07: only signed-in staff can manage the gym
    [Authorize]
    public class ProductsController : Controller
    {
        public IActionResult Search(ProductFilter productFilter)
        {
            return Json(new { productFilter.Term, productFilter.Page, productFilter.MinPrice });
        }
    }
}
