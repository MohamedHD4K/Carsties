using AuctionService.Data;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
builder.Services.AddMassTransit(x =>
{
    x.AddEntityFrameworkOutbox<AuctionDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromSeconds(10); // Set the query delay for the outbox
        o.UsePostgres(); // Use PostgreSQL for the outbox
        o.UseBusOutbox(); // Enable bus outbox 
    });

    x.AddConsumersFromNamespaceContaining<AuctionService.Consumers.AuctionCreatedFaultConsumer>(); // Register consumers from the specified namespace

    x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter(false)); // Set endpoint name formatter

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context); // Configure RabbitMQ endpoints
    });
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
    AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["IdentityServerUrl"]; // Set the authority for JWT validation
    options.Audience = builder.Configuration["Authentication:Audience"]; // Set the audience for JWT validation
    options.RequireHttpsMetadata = false; // Disable HTTPS metadata requirement (for development purposes)
    options.TokenValidationParameters.ValidateAudience = false; // Disable audience validation
    options.TokenValidationParameters.NameClaimType = "username"; // Enable issuer validation
});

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
