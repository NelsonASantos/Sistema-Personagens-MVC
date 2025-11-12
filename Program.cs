using Microsoft.EntityFrameworkCore;
using SistemaPersonagensMVC.Data;

var builder = WebApplication.CreateBuilder(args);

// Add MVC + EF Core
builder.Services.AddControllersWithViews();

// Configura o EF Core com SQLite (ou SQL Server se preferir)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=personagens.db"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Personagens}/{action=Index}/{id?}");

app.Run();
