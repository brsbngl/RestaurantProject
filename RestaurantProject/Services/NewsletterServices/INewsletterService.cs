using RestaurantProject.DTOs.NewsletterDtos;

namespace RestaurantProject.Services.NewsletterServices
{
    public interface INewsletterService
    {
        Task<List<ResultNewsletterDto>> GetAllAsync();
        Task<UpdateNewsletterDto> GetByIdAsync(string id);

        Task CreateAsync(CreateNewsletterDto newsletterDto);

        Task UpdateAsync (UpdateNewsletterDto newsletterDto);

        Task DeleteAsync(string id);    
    }
}
