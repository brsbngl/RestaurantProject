using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.GalleryDtos;
using RestaurantProject.Services.GalleryServices;

namespace RestaurantProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GalleryController : Controller
    {
        private readonly IGalleryService _galleryService;

        public GalleryController(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        public async Task<IActionResult> Index()
        {
            var galleries = await _galleryService.GetAllAsync();
            return View(galleries);
        }

        public IActionResult CreateGallery()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateGallery(CreateGalleryDto galleryDto)
        {
            await _galleryService.CreateAsync(galleryDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateGallery(string id)
        {
            var gallery = await _galleryService.GetByIdAsync(id);
            return View(gallery);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGallery(UpdateGalleryDto galleryDto)
        {
            await _galleryService.UpdateAsync(galleryDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteGallery(string id)
        {
            await _galleryService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
