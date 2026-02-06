using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Hubs;
using FluentValidation.AspNetCore;
using FluentValidation;
using HospitalBedManagement.Validators;
using HospitalBedManagement.Services;
using System.Reflection;

using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer("Server=.;Database=HospitalBedManagement;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"));

builder.Services.AddScoped<ResilientHospitalService>();
builder.Services.AddScoped<SmartAllocationService>();
builder.Services.AddScoped<AnalyticsService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<PatientLogService>();

builder.Services.AddSignalR();


var app = builder.Build();

// ... (Pipeline) ...

// Ensure database is created and seeded
try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
        Console.WriteLine("--- STARTING DB INITIALIZATION ---");
        DbInitializer.Initialize(db); 
        Console.WriteLine("--- DB INITIALIZATION COMPLETE ---");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Database initialization warning: {ex.Message}");
    Console.WriteLine("Application will continue without database initialization.");
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Portal}/{action=Index}/{id?}");
app.MapHub<BedHub>("/bedHub");

app.Run();
