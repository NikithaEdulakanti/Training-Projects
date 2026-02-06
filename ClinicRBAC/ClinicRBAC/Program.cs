//using Microsoft.AspNetCore.Identity;                    // Gives access to Identity classes like UserManager, RoleManager
//using Microsoft.EntityFrameworkCore;                    // Gives access to EF Core for database operations
//using ClinicRBAC.Data;                                  // Imports our custom DbContext class (ApplicationDbContext)

//namespace ClinicRBAC;

//public class Program
//{
//    public static async Task Main(string[] args)
//    {
//        // Create the app builder - this is the starting point for configuring our web application
//        var builder = WebApplication.CreateBuilder(args);

//        // Enable Razor Pages so we can use .cshtml files for UI (like login, dashboards)
//        builder.Services.AddRazorPages();

//        // Read the connection string from appsettings.json (tells app where the database lives)
//        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

//        // Tell EF Core to use SQL Server (LocalDB) and connect using the connection string
//        builder.Services.AddDbContext<ApplicationDbContext>(options =>
//            options.UseSqlServer(connectionString));

//        // Add ASP.NET Core Identity services:
//        // - DefaultIdentity: provides login, register, forgot password UI & logic
//        // - RequireConfirmedAccount = false: skip email confirmation for demo (not safe in real apps)
//        // - Relaxed password rules: makes testing easier (not recommended for production)
//        builder.Services.AddDefaultIdentity<IdentityUser>(options =>
//        {
//            options.SignIn.RequireConfirmedAccount = false;
//            options.Password.RequireDigit = false;
//            options.Password.RequiredLength = 6;
//            options.Password.RequireNonAlphanumeric = false;
//            options.Password.RequireUppercase = false;
//        })
//            .AddRoles<IdentityRole>()                       // Enables role support (Doctor, LabTech)
//            .AddEntityFrameworkStores<ApplicationDbContext>() // Stores users/roles in our database
//            .AddDefaultTokenProviders();                    // Needed for password reset, email confirmation, etc.

//        // Build the actual web application from all the services we configured
//        var app = builder.Build();

//        // In production mode: show friendly error page and enforce HTTPS strict transport security
//        if (!app.Environment.IsDevelopment())
//        {
//            app.UseExceptionHandler("/Error");
//            app.UseHsts();
//        }

//        // Redirect HTTP → HTTPS (forces secure connection)
//        app.UseHttpsRedirection();

//        // Serve static files like CSS, JS, images from wwwroot folder
//        app.UseStaticFiles();

//        // Enable routing so URLs like /Appointments can be matched to pages
//        app.UseRouting();

//        // Enable authentication: checks who the user is (cookies/JWT/session)
//        app.UseAuthentication();

//        // Enable authorization: checks what the user is allowed to do (roles/policies)
//        app.UseAuthorization();

//        // Map Razor Pages to handle requests (e.g., /Identity/Account/Login)
//        app.MapRazorPages();

//        // This block runs once when the app starts:
//        // 1. Applies any pending migrations → creates tables if they don't exist
//        // 2. Seeds roles and test users so you can log in immediately
//        using (var scope = app.Services.CreateScope())
//        {
//            // Get our DbContext from the service provider
//            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//            db.Database.Migrate();  // Automatically creates/updates database schema (tables)

//            // Get managers for roles and users
//            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

//            // Array of role names we want to ensure exist
//            string[] roles = { "Doctor", "LabTech" };

//            // Create each role if it doesn't already exist
//            foreach (var roleName in roles)
//            {
//                if (!await roleManager.RoleExistsAsync(roleName))
//                {
//                    await roleManager.CreateAsync(new IdentityRole(roleName));
//                }
//            }

//            // Seed Doctor user if it doesn't exist
//            var doctorEmail = "doctor@clinic.com";
//            var doctor = await userManager.FindByEmailAsync(doctorEmail);
//            if (doctor == null)
//            {
//                doctor = new IdentityUser
//                {
//                    UserName = doctorEmail,
//                    Email = doctorEmail,
//                    EmailConfirmed = true  // Skip confirmation step for demo
//                };
//                var result = await userManager.CreateAsync(doctor, "Doctor@2026");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(doctor, "Doctor");
//                }
//            }

//            // Seed LabTech user if it doesn't exist
//            var labEmail = "labtech@clinic.com";
//            var lab = await userManager.FindByEmailAsync(labEmail);
//            if (lab == null)
//            {
//                lab = new IdentityUser
//                {
//                    UserName = labEmail,
//                    Email = labEmail,
//                    EmailConfirmed = true
//                };
//                var result = await userManager.CreateAsync(lab, "Lab@2026");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(lab, "LabTech");
//                }
//            }
//        }

//        // Start the web server and listen for incoming requests
//        app.Run();
//    }
//}
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ClinicRBAC.Data;

namespace ClinicRBAC;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorPages();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Identity with Lockout
        builder.Services.AddDefaultIdentity<IdentityUser>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;

            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;

            // LOCKOUT SETTINGS
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            options.Lockout.MaxFailedAccessAttempts = 2;
            options.Lockout.AllowedForNewUsers = true;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapRazorPages();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.Migrate();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Doctor", "LabTech" };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Doctor user
            var doctorEmail = "doctor@clinic.com";
            var doctor = await userManager.FindByEmailAsync(doctorEmail);
            if (doctor == null)
            {
                doctor = new IdentityUser
                {
                    UserName = doctorEmail,
                    Email = doctorEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(doctor, "Doctor@2026");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(doctor, "Doctor");
                }
            }

            // Seed LabTech user
            var labEmail = "labtech@clinic.com";
            var lab = await userManager.FindByEmailAsync(labEmail);
            if (lab == null)
            {
                lab = new IdentityUser
                {
                    UserName = labEmail,
                    Email = labEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(lab, "Lab@2026");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(lab, "LabTech");
                }
            }
        }

        app.Run();
    }
}
