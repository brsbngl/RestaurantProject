using Mapster;
using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.ChefDtos;
using RestaurantProject.Services.ChefServices;

namespace RestaurantProject.ViewComponents.Home
{
    public class _HomeChefComponentPartial : ViewComponent
    {
        private readonly IChefService _chefService;

        public _HomeChefComponentPartial(IChefService chefService)
        {
            _chefService = chefService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await _chefService.GetAllAsync();
            return View(result);
        }
    }
}