using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.ProductDtos;
using RestaurantProject.Services.CategoryServices;
using RestaurantProject.Services.ProductServices;

namespace RestaurantProject.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllAsync();
                ViewBag.Categories = categories;
                return View(productDto);
            }
            await _productService.CreateAsync(productDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _productService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var product = await _productService.GetByIdAsync(id);
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories;
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllAsync();
                ViewBag.Categories = categories;
                return View(productDto);
            }
            await _productService.UpdateAsync(productDto);
            return RedirectToAction("Index");
        }
    }
}