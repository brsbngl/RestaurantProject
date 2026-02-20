using RestaurantProject.DTOs.GalleryDtos;
using RestaurantProject.DTOs.MessageDtos;

namespace RestaurantProject.Services.MessageServices
{
    public interface IMessageService
    {
        Task<List<ResultMessageDto>> GetAllAsync();
        Task<UpdateMessageDto> GetByIdAsync(string id);

        Task CreateAsync(CreateMessageDto messageDto);

        Task UpdateAsync(UpdateMessageDto messageDto);

        Task DeleteAsync(string id);
    }
}
