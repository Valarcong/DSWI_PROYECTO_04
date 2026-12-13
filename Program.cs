
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.Repositories;
using RGMotors.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("cn")));

builder.Services.AddScoped<CatalogoRepository>();
builder.Services.AddScoped<CatalogoService>();

builder.Services.AddScoped<CarritoService>();

builder.Services.AddScoped<PedidoRepository>();
builder.Services.AddScoped<PedidoService>();

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddScoped<PanelRepository>();
builder.Services.AddScoped<PedidosAdminRepository>();
builder.Services.AddScoped<PagosAdminRepository>();
builder.Services.AddScoped<InventarioAdminRepository>();
builder.Services.AddScoped<ProductosAdminRepository>();
builder.Services.AddScoped<CaracteristicasProductoRepository>();
builder.Services.AddScoped<OpcionesAdminRepository>();
builder.Services.AddScoped<CatalogosAdminRepository>();
builder.Services.AddScoped<CompatibilidadesAdminRepository>();
builder.Services.AddScoped<ConfiguradorOpcionesRepository>();
builder.Services.AddScoped<CotizacionPublicaRepository>();
builder.Services.AddScoped<CotizacionesAdminRepository>();
builder.Services.AddScoped<UsuariosAdminRepository>();
builder.Services.AddScoped<ConfiguracionAdminRepository>();
builder.Services.AddScoped<ReportesAdminRepository>();


builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Acceso/Login";
        options.AccessDeniedPath = "/Acceso/Denegado";
        options.Cookie.Name = "RGMotors.Auth";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = UsuarioSesion.ValidarAsync;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
