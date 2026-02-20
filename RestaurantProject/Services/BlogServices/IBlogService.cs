using RestaurantProject.DTOs.BlogDtos;

namespace RestaurantProject.Services.BlogServices
{
    public interface IBlogService
    {
        Task<List<ResultBlogDto>> GetAllAsync();
        Task<UpdateBlogDto> GetByIdAsync(string id);

        Task CreateAsync(CreateBlogDto blogDto);

        Task UpdateAsync(UpdateBlogDto blogDto);

        Task DeleteAsync (string id);   
    }
}
