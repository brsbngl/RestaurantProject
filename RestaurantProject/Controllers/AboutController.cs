using Microsoft.AspNetCore.Mvc;
using RestaurantProject.Services.AboutServices;

namespace RestaurantProject.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _aboutService.GetAllAsync();
            return View(values.FirstOrDefault());
        }
    }
}
