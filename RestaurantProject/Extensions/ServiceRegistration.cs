using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RestaurantProject.Settings;
using RestaurantProject.Services.AboutServices;
using RestaurantProject.Services.BlogServices;
using RestaurantProject.Services.BlogCommentServices;
using RestaurantProject.Services.CategoryServices;
using RestaurantProject.Services.ChefServices;
using RestaurantProject.Services.ContactServices;
using RestaurantProject.Services.GalleryServices;
using RestaurantProject.Services.MessageServices;
using RestaurantProject.Services.NewsletterServices;
using RestaurantProject.Services.ProductServices;
using RestaurantProject.Services.ReservationServices;
using RestaurantProject.Services.TestimonialServices;
using RestaurantProject.Entities;

namespace RestaurantProject.Extensions
{
    public static class ServiceRegistration
    {
        public static void AddMongoDbServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DatabaseSettings>(configuration.GetSection(nameof(DatabaseSettings)));

            
            services.AddSingleton<IDatabaseSettings>(sp =>
            {
                return sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;
            });

            services.AddSingleton<IMongoClient>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;
                return new MongoClient(settings.ConnectionString);
            });

            services.AddSingleton<IMongoDatabase>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;
                var client = sp.GetRequiredService<IMongoClient>();
                return client.GetDatabase(settings.DatabaseName);
            });

            services.AddSingleton<IMongoCollection<Category>>(sp => GetCollection<Category>(sp, s => s.CategoryCollectionName));
            services.AddSingleton<IMongoCollection<Product>>(sp => GetCollection<Product>(sp, s => s.ProductCollectionName));
            services.AddSingleton<IMongoCollection<About>>(sp => GetCollection<About>(sp, s => s.AboutCollectionName));
            services.AddSingleton<IMongoCollection<Blog>>(sp => GetCollection<Blog>(sp, s => s.BlogCollectionName));
            services.AddSingleton<IMongoCollection<BlogComment>>(sp => GetCollection<BlogComment>(sp, s => s.BlogCommentCollectionName));
            services.AddSingleton<IMongoCollection<Chef>>(sp => GetCollection<Chef>(sp, s => s.ChefCollectionName));
            services.AddSingleton<IMongoCollection<Contact>>(sp => GetCollection<Contact>(sp, s => s.ContactCollectionName));
            services.AddSingleton<IMongoCollection<Message>>(sp => GetCollection<Message>(sp, s => s.MessageCollectionName));
            services.AddSingleton<IMongoCollection<Reservation>>(sp => GetCollection<Reservation>(sp, s => s.ReservationCollectionName));
            services.AddSingleton<IMongoCollection<Testimonial>>(sp => GetCollection<Testimonial>(sp, s => s.TestimonialCollectionName));
            services.AddSingleton<IMongoCollection<Newsletter>>(sp => GetCollection<Newsletter>(sp, s => s.NewsletterCollectionName));
            services.AddSingleton<IMongoCollection<Gallery>>(sp => GetCollection<Gallery>(sp, s => s.GalleryCollectionName));
        }

        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAboutService, AboutService>();
            services.AddScoped<IBlogService, BlogService>();
            services.AddScoped<IBlogCommentService, BlogCommentService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IChefService, ChefService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IGalleryService, GalleryService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<INewsletterService, NewsletterService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<ITestimonialService, TestimonialService>();
        }

        private static IMongoCollection<T> GetCollection<T>(IServiceProvider sp, Func<DatabaseSettings, string> collectionNameSelector)
        {
            var settings = sp.GetRequiredService<IOptions<DatabaseSettings>>().Value;   
            var db = sp.GetRequiredService<IMongoDatabase>();
            return db.GetCollection<T>(collectionNameSelector(settings));
        }
    }
}