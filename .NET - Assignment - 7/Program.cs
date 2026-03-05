using MvcRoutingDynamicInteraction_net10.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// demo data source (in-memory repository)
builder.Services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
