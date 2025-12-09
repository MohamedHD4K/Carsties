using AuctionService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args); // Create a builder for the web application.

builder.Services.AddControllers(); // Add services to the container.
builder.Services.AddAuthentication(); // Configure your authentication schemes here
builder.Services.AddAuthorization(); // Add your authorization policies here
builder.Services.AddDbContext<AuctionDbContext>(opt => // Configure your database options here
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")); // Example for PostgreSQL
});
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies()); // Add AutoMapper for object mapping.

var app = builder.Build(); // Build the app.

app.UseAuthentication(); // Enable authentication middleware
app.UseAuthorization(); // Enable authorization middleware

app.MapControllers(); // Map controller routes


try
{
    DbInitializer.InitDb(app); // Initialize the database
}
catch (Exception e)
{
    Console.WriteLine($"Error during database initialization: {e.Message}", e);
}

app.Run(); // Run the application
