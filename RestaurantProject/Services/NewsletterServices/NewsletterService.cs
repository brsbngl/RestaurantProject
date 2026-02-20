using Mapster;
using Microsoft.Build.Experimental;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using RestaurantProject.DTOs.NewsletterDtos;
using RestaurantProject.Entities;
using RestaurantProject.Settings;

namespace RestaurantProject.Services.NewsletterServices
{
    public class NewsletterService : INewsletterService
    {
        private readonly IMongoCollection<Newsletter> _newsletterCollection;

        public NewsletterService(IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _newsletterCollection = database.GetCollection<Newsletter>(databaseSettings.NewsletterCollectionName);
        }
        public async Task CreateAsync(CreateNewsletterDto newsletterDto)
        {
            var newsletter = newsletterDto.Adapt<Newsletter>();
            await _newsletterCollection.InsertOneAsync(newsletter);
        }

        public async Task DeleteAsync(string id)
        {
            await _newsletterCollection.DeleteOneAsync(x=> x.Id ==id);

        }

        public async Task<List<ResultNewsletterDto>> GetAllAsync()
        {
           var newsletters = await _newsletterCollection.AsQueryable().ToListAsync();
           return newsletters.Adapt<List<ResultNewsletterDto>>();
        }

        public async Task<UpdateNewsletterDto> GetByIdAsync(string id)
        {
            var newsletter = await _newsletterCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return newsletter.Adapt<UpdateNewsletterDto>();
        }

        public async Task UpdateAsync(UpdateNewsletterDto newsletterDto)
        {
            var newsletter = newsletterDto.Adapt<Newsletter>();
            await _newsletterCollection.FindOneAndReplaceAsync(x=> x.Id == newsletter.Id, newsletter);
        }
    }
}
