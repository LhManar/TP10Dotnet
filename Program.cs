using DashboardData.Components;
using DashboardData.Services;
using Microsoft.EntityFrameworkCore;
using DashboardData.Data;
using DashboardData.Models;
using Radzen;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<ISensorService, SensorService>();
builder.Services.AddScoped<UserCounterService>();
builder.Services.AddRadzenComponents();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Initialisation Base
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    if (!context.Locations.Any())
    {
        context.Locations.AddRange(
            new Location { Name = "Salon", Building = "Bâtiment A" },
            new Location { Name = "Serveur", Building = "Bâtiment B" }
                );
        context.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();