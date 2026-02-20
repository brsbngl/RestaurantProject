using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.ReservationDtos;
using RestaurantProject.Services.ReservationServices;

namespace RestaurantProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IActionResult> Index()
        {
            var reservations = await _reservationService.GetAllAsync();
            return View(reservations);
        }

        public IActionResult CreateReservation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto reservationDto)
        {
            await _reservationService.CreateAsync(reservationDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateReservation(string id)
        {
            var reservation = await _reservationService.GetByIdAsync(id);
            return View(reservation);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto reservationDto)
        {
            await _reservationService.UpdateAsync(reservationDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _reservationService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
