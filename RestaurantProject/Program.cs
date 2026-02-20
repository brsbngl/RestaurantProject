using Microsoft.Extensions.Options;
using RestaurantProject.Extensions;
using RestaurantProject.Services.CategoryServices;
using RestaurantProject.Services.ProductServices;
using RestaurantProject.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMongoDbServices(builder.Configuration);

builder.Services.AddApplicationServices();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();


//Areas klasörü için sonradan eklendi.
    app.MapControllerRoute(
      name: "areas",
      pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
