using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.ContactDtos;
using RestaurantProject.Services.ContactServices;

namespace RestaurantProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public async Task<IActionResult> Index()
        {
            var contacts = await _contactService.GetAllAsync();
            return View(contacts);
        }

        public IActionResult CreateContact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact(CreateContactDto contactDto)
        {
            await _contactService.CreateAsync(contactDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateContact(string id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            return View(contact);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateContact(UpdateContactDto contactDto)
        {
            await _contactService.UpdateAsync(contactDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteContact(string id)
        {
            await _contactService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
