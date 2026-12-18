// Importing necessary namespaces
using JwtAuthDotnet9.Data; // Namespace for data-related classes and DbContext
using JwtAuthDotnet9.Services; // Namespace for application services
using Microsoft.AspNetCore.Authentication.JwtBearer; // Namespace for JWT authentication
using Microsoft.EntityFrameworkCore; // Namespace for Entity Framework Core
using Microsoft.IdentityModel.Tokens; // Namespace for token validation
using Scalar.AspNetCore; // Namespace for Scalar API integration
using System.Text; // Namespace for text encoding utilities

// Building the application
var builder = WebApplication.CreateBuilder(args);

// Adding services to the dependency injection container

// Adding controller services to handle HTTP requests
builder.Services.AddControllers();

// Adding OpenAPI (Swagger) services for API documentation
builder.Services.AddOpenApi();

// Configuring the database context with SQL Server and connection string from configuration
builder.Services.AddDbContext<UserDbContext>(options =>
           options.UseSqlServer(builder.Configuration.GetConnectionString("UserDatabase")));

// Configuring JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
{
    // Setting up token validation parameters
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, // Validate the token issuer
        ValidIssuer = builder.Configuration.GetValue<string>("Appsettings:Issuer"), // Expected issuer
        ValidateAudience = true, // Validate the token audience
        ValidAudience = builder.Configuration["Appsettings:Audience"], // Expected audience
        ValidateLifetime = true, // Ensure the token has not expired
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Appsettings:Token"]!)), // Signing key for token validation
        ValidateIssuerSigningKey = true, // Validate the signing key
    };
});

// Registering the authentication service in the dependency injection container
builder.Services.AddScoped<IAuthService, AuthService>();

// Building the application
var app = builder.Build();


// Configuring the HTTP request pipeline

// If the environment is development, enable OpenAPI and Scalar API reference mapping
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi(); // Map OpenAPI endpoints
//    app.MapScalarApiReference(); // Map Scalar API reference endpoints
//}
app.MapOpenApi();
app.MapScalarApiReference();

// Enabling HTTPS redirection
app.UseHttpsRedirection();

// Enabling authorization middleware
//app.UseAuthorization();
app.UseAuthentication();
app.UseAuthorization();
//Validating the application running by mapping a simple GET endpoint that returns a success message
app.MapGet("/", () => "JWT API Running Successfully with Git Hub Action setup CI/CD Pipeline"); 
// Mapping controller endpoints
app.MapControllers();

// Running the application
app.Run();
