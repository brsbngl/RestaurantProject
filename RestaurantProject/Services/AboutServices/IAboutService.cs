using RestaurantProject.DTOs.AboutDtos;
using RestaurantProject.DTOs.CategoryDtos;
using RestaurantProject.Entities;

namespace RestaurantProject.Services.AboutServices
{
    public interface IAboutService
    {
        Task<List<ResultAboutDto>> GetAllAsync();
        Task<UpdateAboutDto> GetByIdAsync(string id);
        Task CreateAsync(CreateAboutDto aboutDto);
        Task UpdateAsync(UpdateAboutDto aboutDto);

        
        Task DeleteAsync (string id);   
    }
}
