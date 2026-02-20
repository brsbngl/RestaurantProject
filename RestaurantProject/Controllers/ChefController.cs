using Microsoft.AspNetCore.Mvc;
using RestaurantProject.Services.ChefServices;

namespace RestaurantProject.Controllers
{
    public class ChefController : Controller
    {
        private readonly IChefService _chefService;

        public ChefController(IChefService chefService)
        {
            _chefService = chefService;
        }

        
        public async Task<IActionResult> Index()
        {
            var chefs = await _chefService.GetAllAsync();
            return View(chefs);
        }

       
       
    }
}