using ECommerceApp.Data;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    if(!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Laptop", Price = 1200, Description = "Powerful laptop" },
            new Product { Name = "Smartphone", Price = 800, Description = "Latest model" },
            new Product { Name = "Headphones", Price = 150, Description = "Noise-cancelling" }
        );
        context.SaveChanges();
    }
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
