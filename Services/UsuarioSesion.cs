using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;

namespace RGMotors.Services;

public static class UsuarioSesion
{
    public const string ClaimVersion = "rg:version";
    public static string Version(string hash) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hash)));

    public static async Task ValidarAsync(CookieValidatePrincipalContext context)
    {
        var p = context.Principal;
        if (p != null && int.TryParse(p.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var u = await db.Usuarios.AsNoTracking().Where(u => u.IdUsuario == id && u.Activo)
                .Select(u => new { u.Nombres, u.Correo, Rol = u.IdRolNavigation.Nombre, u.PasswordHash })
                .SingleOrDefaultAsync(context.HttpContext.RequestAborted);
            if (u != null && (u.Rol is "Administrador" or "Ventas") &&
                u.Rol == p.FindFirstValue(ClaimTypes.Role) && u.Nombres == p.FindFirstValue(ClaimTypes.Name) &&
                u.Correo == p.FindFirstValue(ClaimTypes.Email) && Version(u.PasswordHash) == p.FindFirstValue(ClaimVersion)) return;
        }
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
