using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.ProductDtos;
using RestaurantProject.Services.ProductServices;

namespace RestaurantProject.ViewComponents.Home
{
    public class _HomeProductComponentPartial : ViewComponent
    {
        private readonly IProductService _productService;

        public _HomeProductComponentPartial(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var result = await _productService.GetAllAsync();
            return View(result);
        }
    }
}