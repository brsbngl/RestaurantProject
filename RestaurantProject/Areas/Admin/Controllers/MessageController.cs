using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.MessageDtos;
using RestaurantProject.Services.MessageServices;

namespace RestaurantProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _messageService.GetAllAsync();
            return View(messages);
        }

        public async Task<IActionResult> ChangeStatus(string id)
        {
            
            var message = await _messageService.GetByIdAsync(id);

         
            message.IsRead = !message.IsRead;

        
            await _messageService.UpdateAsync(message);

            
            return RedirectToAction("Index");
        }

        public IActionResult CreateMessage()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateMessageDto messageDto)
        {
            await _messageService.CreateAsync(messageDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateMessage(string id)
        {
            var message = await _messageService.GetByIdAsync(id);
            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMessage(UpdateMessageDto messageDto)
        {
            await _messageService.UpdateAsync(messageDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteMessage(string id)
        {
            await _messageService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
