// FoundationWeb/Program.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using AAPRPOEPART2.Models;
using AAPRPOEPART2;

var builder = WebApplication.CreateBuilder(args);

// Add MVC Controllers with Views
builder.Services.AddControllersWithViews();

// Configure Entity Framework Core with SQL Server
builder.Services.AddDbContext<FoundationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Cookie-based Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";           // Redirect unauthenticated users
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect unauthorized access
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // Cookie expiration
    });

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // Production exception page
    app.UseHsts();                          // Enforce HTTPS
}

app.UseHttpsRedirection(); // Redirect HTTP -> HTTPS
app.UseStaticFiles();      // Serve static files

app.UseRouting();

app.UseAuthentication();   // Enable authentication
app.UseAuthorization();    // Enable authorization

// Default route: HomeController / Index action
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Optional: Add a simple health check endpoint for load testing
app.MapGet("/health", () => Results.Ok("Healthy"));

// Run the application
app.Run();
