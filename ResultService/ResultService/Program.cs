using Microsoft.EntityFrameworkCore;
using ResultService.Data;

// Create application builder
var builder = WebApplication.CreateBuilder(args);

// =====================
// Add services to container
// =====================

// Register DbContext and connect to SQL Server
builder.Services.AddDbContext<HcaDbContext>(options =>
    options.UseSqlServer(
        "Server=localhost;Database=HCA;Trusted_Connection=True;TrustServerCertificate=True;"));

// Register HttpClient for calling other microservices
builder.Services.AddHttpClient();

// Register Controllers and configure JSON behavior
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Prevent JSON error due to circular references
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Register Swagger (API documentation tool)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Result Service API",
        Version = "v1",
        Description = "Microservice for managing lab results"
    });
});

// Register CORS policy (allows frontend to call this API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()   // Allow requests from any domain
              .AllowAnyMethod()   // Allow GET, POST, PUT, DELETE
              .AllowAnyHeader();  // Allow all headers
    });
});

// Build the application
var app = builder.Build();

// =====================
// Configure request pipeline
// =====================

// Enable Swagger only in development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // Generate Swagger JSON
    app.UseSwaggerUI();    // Show Swagger UI in browser
}

// Enable CORS
app.UseCors("AllowAll");

// Enable authorization middleware
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// Run application on port 5001
app.Urls.Add("http://localhost:5001");

// Console messages for developer reference
Console.WriteLine("Result Service started on http://localhost:5001");
Console.WriteLine("Swagger UI: http://localhost:5001/swagger");

// Start the application
app.Run();

