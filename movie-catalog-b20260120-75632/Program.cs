using Microsoft.EntityFrameworkCore;
using movie_catalog_b20260120_75632.Data;
using movie_catalog_b20260120_75632.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("MovieDb"));

var app = builder.Build();

//Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Movies.Any())
    {
        db.Movies.AddRange(
            new Movie { Title = "The Shawshank Redemption", Genre = "Drama", ReleaseYear = 1994, Rating = 9.3 },
            new Movie { Title = "The Godfather", Genre = "Crime", ReleaseYear = 1972, Rating = 9.2 },
            new Movie { Title = "The Dark Knight", Genre = "Action", ReleaseYear = 2008, Rating = 9.0 }
        );
        db.SaveChanges();
    }
}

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();