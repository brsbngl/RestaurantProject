using RestaurantProject.DTOs.BlogCommentDtos;

namespace RestaurantProject.Services.BlogCommentServices
{
    public interface IBlogCommentService
    {
        Task<List<ResultBlogCommentDto>> GetAllAsync();

        Task<UpdateBlogCommentDto> GetByIdAsync(string id);

        Task CreateAsync(CreateBlogCommentDto blogCommentDto);

        Task UpdateAsync(UpdateBlogCommentDto blogCommentDto);

        Task DeleteAsync(string id);   
    }
}
