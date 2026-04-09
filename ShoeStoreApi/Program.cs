using Microsoft.EntityFrameworkCore;
using ShoeStoreApi.Data;
using ShoeStoreApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.WebHost.UseUrls("http://localhost:5000", "https://localhost:5001");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure EF Core InMemory for demo purposes
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ShoeStore"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Seed some demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
       if (!db.Products.Any())
    {
        // seed categories
        var catCasual = new Category { Name = "Casual", Description = "Everyday shoes" };
        var catRunning = new Category { Name = "Running", Description = "Performance running shoes" };
        db.Categories.AddRange(catCasual, catRunning);
        db.SaveChanges();

        db.Products.AddRange(new[] {
            new Product { Name = "Classic Sneaker", Brand = "Acme", Size = 42, Price = 59.99m, Stock = 10, Description = "Everyday sneaker.", CategoryId = catCasual.Id, ImageUrl = "https://example.com/images/classic.jpg" },
            new Product { Name = "Running Pro", Brand = "FastFeet", Size = 40, Price = 89.50m, Stock = 5, Description = "Lightweight running shoe.", CategoryId = catRunning.Id, ImageUrl = "https://example.com/images/running.jpg" }
        });
        db.SaveChanges();
    }
}

app.Run();
