using Mapster;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using RestaurantProject.DTOs.BlogCommentDtos;
using RestaurantProject.Entities;
using RestaurantProject.Settings;
using System.Globalization;

namespace RestaurantProject.Services.BlogCommentServices
{
    public class BlogCommentService : IBlogCommentService
    {
        private readonly IMongoCollection<BlogComment> _blogCommentCollection;
        public BlogCommentService(IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _blogCommentCollection = database.GetCollection<BlogComment>(databaseSettings.BlogCommentCollectionName);
        }
        public async Task CreateAsync(CreateBlogCommentDto blogCommentDto)
        {
            var blogComment = blogCommentDto.Adapt<BlogComment>();
            blogComment.CommentTime = DateTime.UtcNow.AddHours(3); // Türkiye saati UTC+3
            await _blogCommentCollection.InsertOneAsync(blogComment);
        }

        public async Task DeleteAsync(string id)
        {
            await _blogCommentCollection.DeleteOneAsync(x => x.Id == id);
        }
        public async Task<List<ResultBlogCommentDto>> GetAllAsync()
        {
            var blogComments = await _blogCommentCollection.AsQueryable().ToListAsync();
            return blogComments.Adapt<List<ResultBlogCommentDto>>();
        }

        public async Task<UpdateBlogCommentDto> GetByIdAsync(string id)
        {
           var blogComment = await _blogCommentCollection.Find(x=> x.Id == id).FirstOrDefaultAsync();
            
            return blogComment.Adapt<UpdateBlogCommentDto>();
        }

        public async Task UpdateAsync(UpdateBlogCommentDto blogCommentDto)
        {
            var existingBlogComment = await _blogCommentCollection.Find(x => x.Id == blogCommentDto.Id).FirstOrDefaultAsync();
            var blogComment = blogCommentDto.Adapt<BlogComment>();
            blogComment.CommentTime = existingBlogComment.CommentTime; 
            await _blogCommentCollection.FindOneAndReplaceAsync(x => x.Id == blogComment.Id, blogComment);
        }
    }
}
