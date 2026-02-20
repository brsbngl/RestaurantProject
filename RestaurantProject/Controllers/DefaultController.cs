using Microsoft.AspNetCore.Mvc;

namespace RestaurantProject.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
