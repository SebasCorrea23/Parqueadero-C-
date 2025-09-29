using Microsoft.EntityFrameworkCore;
using ParqueaderoApp.Data;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// Registrar ApplicationDbContext con MySQL
// -----------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 39)) // Cambia versión a la de tu MySQL
    )
);

// MVC y vistas
builder.Services.AddControllersWithViews();

// Sesión
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// -----------------------------
// Middleware
// -----------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();  // ?? importante antes de MVC
app.UseAuthorization();

// -----------------------------
// Rutas
// -----------------------------

// ?? Ruta por defecto (va a Login, pero mantiene soporte para todos los controladores)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// También puedes definir una ruta más general si lo deseas
app.MapControllerRoute(
    name: "mvc",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
