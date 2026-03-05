using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectTrackerPro.Data;
using ProjectTrackerPro.Models;
using ProjectTrackerPro.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
// using ProjectTrackerPro.Services;
var builder = WebApplication.CreateBuilder(args);

// =======================
// DATABASE (SQLite ONLY)
// =======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=ProjectTrackerPro.db"));

builder.Services.AddTransient<IEmailSender, EmailSender>();builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<IProjectService, ProjectService>();
// =======================
// IDENTITY
// =======================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// =======================
// MVC + RAZOR PAGES
// =======================
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// =======================
// ROLE + ADMIN SEEDING
// =======================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleSeeder.SeedRolesAsync(services);
    await UserSeeder.SeedAdminAsync(services);
}

// =======================
// MIDDLEWARE
// =======================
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

// =======================
// ROUTES
// =======================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();