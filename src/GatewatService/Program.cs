using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
    AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["IdentityServerUrl"]; // Set the authority for JWT validation
    options.Audience = builder.Configuration["Authentication:Audience"]; // Set the audience for JWT validation
    options.RequireHttpsMetadata = false; // Disable HTTPS metadata requirement (for development purposes)
    options.TokenValidationParameters.ValidateAudience = false; // Disable audience validation
    options.TokenValidationParameters.NameClaimType = "username"; // Enable issuer validation
});

var app = builder.Build();

app.MapReverseProxy();

app.UseAuthentication();
app.UseAuthorization();

app.Run();
