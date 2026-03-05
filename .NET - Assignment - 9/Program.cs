using Microsoft.EntityFrameworkCore;
using ProjectTracker.Data;
using ProjectTracker.Services;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// Add MVC services
// --------------------
builder.Services.AddControllersWithViews();

// --------------------
// Register DbContext
// Scoped lifetime:
// One DbContext instance per HTTP request
// Ideal for database operations
// --------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=projecttracker.db")
);

// --------------------
// Register Project Service
// Scoped lifetime:
// New instance per request
// Best for services that use DbContext
// --------------------
builder.Services.AddScoped<IProjectService, ProjectService>();

// --------------------
// Build app
// --------------------
var app = builder.Build();

// --------------------
// Configure middleware
// --------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// --------------------
// Default MVC routing
// --------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Projects}/{action=Index}/{id?}"
);

app.Run();