using Microsoft.AspNetCore.Mvc;
using RestaurantProject.Services.ContactServices;

namespace RestaurantProject.Controllers
{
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
            var result = contacts.FirstOrDefault();
            return View(result);
        }
    }
}