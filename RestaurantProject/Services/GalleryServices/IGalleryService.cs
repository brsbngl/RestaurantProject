using RestaurantProject.DTOs.GalleryDtos;

namespace RestaurantProject.Services.GalleryServices
{
    public interface IGalleryService
    {
        Task<List<ResultGalleryDto>> GetAllAsync();
        Task<UpdateGalleryDto> GetByIdAsync(string id);

        Task CreateAsync(CreateGalleryDto galleryDto);

        Task UpdateAsync(UpdateGalleryDto galleryDto);

        Task DeleteAsync(string id);

    }
}
