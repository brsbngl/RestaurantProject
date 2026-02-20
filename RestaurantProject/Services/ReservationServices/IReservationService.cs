using RestaurantProject.DTOs.ReservationDtos;

namespace RestaurantProject.Services.ReservationServices
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllAsync();
        Task<UpdateReservationDto> GetByIdAsync(string id);
        Task CreateAsync(CreateReservationDto reservationDto);
        Task UpdateAsync (UpdateReservationDto reservationDto);
        Task DeleteAsync (string id);
    }
}
