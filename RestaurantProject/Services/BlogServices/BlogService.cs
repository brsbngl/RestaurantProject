using Mapster;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using RestaurantProject.DTOs.BlogDtos;
using RestaurantProject.Entities;
using RestaurantProject.Settings;
using System.Globalization;

namespace RestaurantProject.Services.BlogServices
{
    public class BlogService : IBlogService
    {
        private readonly IMongoCollection<Blog> _blogCollection;

        public BlogService(IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _blogCollection = database.GetCollection<Blog>(databaseSettings.BlogCollectionName);
        }

        public async Task CreateAsync(CreateBlogDto blogDto)
        {
            var turkishCulture = new CultureInfo("tr-TR");
            var blog = blogDto.Adapt<Blog>();
            blog.CreateTime = DateTime.Now.ToString("dd MMMM yyyy HH:mm ", turkishCulture); 
            await _blogCollection.InsertOneAsync(blog);
        }

        public async Task DeleteAsync(string id)
        {
            await _blogCollection.DeleteOneAsync(x => x.Id == id);
        }

        public async Task<List<ResultBlogDto>> GetAllAsync()
        {
            var blogs = await _blogCollection.AsQueryable().ToListAsync();
            return blogs.Adapt<List<ResultBlogDto>>();
        }

        public async Task<UpdateBlogDto> GetByIdAsync(string id)
        {
            var blog = await _blogCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return blog.Adapt<UpdateBlogDto>();
        }

        public async Task UpdateAsync(UpdateBlogDto blogDto)
        {
            var existingBlog = await _blogCollection.Find(x => x.Id == blogDto.Id).FirstOrDefaultAsync();
            var blog = blogDto.Adapt<Blog>();
            blog.CreateTime = existingBlog.CreateTime; 
            await _blogCollection.FindOneAndReplaceAsync(x => x.Id == blog.Id, blog);
        }
    }
}