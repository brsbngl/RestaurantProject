using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.ReservationDtos;
using RestaurantProject.Services.ReservationServices;

namespace RestaurantProject.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var reservations = await _reservationService.GetAllAsync();
            ViewBag.ReservationCount = reservations.Count;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(CreateReservationDto createReservationDto)
        {
            if (!ModelState.IsValid)
                return View(createReservationDto);

            await _reservationService.CreateAsync(createReservationDto);
            return RedirectToAction("Index", "Home");
        }
    }
}