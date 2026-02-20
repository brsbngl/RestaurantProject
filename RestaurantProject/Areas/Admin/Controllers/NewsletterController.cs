using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.NewsletterDtos;
using RestaurantProject.Services.NewsletterServices;

namespace RestaurantProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NewsletterController : Controller
    {
        private readonly INewsletterService _newsletterService;

        public NewsletterController(INewsletterService newsletterService)
        {
            _newsletterService = newsletterService;
        }

        public async Task<IActionResult> Index()
        {
            var newsletters = await _newsletterService.GetAllAsync();
            return View(newsletters);
        }

        public IActionResult CreateNewsletter()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewsletter(CreateNewsletterDto newsletterDto)
        {
            await _newsletterService.CreateAsync(newsletterDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateNewsletter(string id)
        {
            var newsletter = await _newsletterService.GetByIdAsync(id);
            return View(newsletter);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateNewsletter(UpdateNewsletterDto newsletterDto)
        {
            await _newsletterService.UpdateAsync(newsletterDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteNewsletter(string id)
        {
            await _newsletterService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
