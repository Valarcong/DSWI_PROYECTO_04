using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RGMotors.Data;
using RGMotors.Models;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class UsuariosAdminRepository
{
    private readonly AppDbContext _context;
    public UsuariosAdminRepository(AppDbContext context) => _context = context;

    public Task<List<Role>> RolesAsync() => _context.Roles.AsNoTracking()
        .Where(r => r.Nombre == "Administrador" || r.Nombre == "Ventas")
        .OrderBy(r => r.Nombre).ToListAsync();

    public async Task<UsuariosAdminViewModel> ListarAsync(string? buscar, string? rol, string? estado, int pagina)
    {
        buscar = (buscar ?? "").Trim();
        rol = rol is "Administrador" or "Ventas" ? rol : "";
        estado = estado is "ACTIVO" or "INACTIVO" ? estado : "";
        var q = _context.Usuarios.AsNoTracking().AsQueryable();
        if (buscar.Length > 0) q = q.Where(u => u.Nombres.Contains(buscar) || u.Correo.Contains(buscar));
        if (rol.Length > 0) q = q.Where(u => u.IdRolNavigation.Nombre == rol);
        if (estado == "ACTIVO") q = q.Where(u => u.Activo);
        if (estado == "INACTIVO") q = q.Where(u => !u.Activo);
        var m = new UsuariosAdminViewModel { Buscar = buscar, Rol = rol, Estado = estado, TotalRegistros = await q.CountAsync() };
        m.Pagina = Math.Clamp(pagina, 1, m.TotalPaginas);
        m.Registros = await q.OrderBy(u => u.Nombres).ThenBy(u => u.IdUsuario)
            .Skip((m.Pagina - 1) * UsuariosAdminViewModel.TamanoPagina).Take(UsuariosAdminViewModel.TamanoPagina)
            .Select(u => new UsuarioAdminItem { IdUsuario = u.IdUsuario, Nombres = u.Nombres, Correo = u.Correo, Rol = u.IdRolNavigation.Nombre, Activo = u.Activo, FechaCreacion = u.FechaCreacion }).ToListAsync();
        return m;
    }

    public Task<UsuarioAdminEditarViewModel?> ObtenerAsync(int id) => _context.Usuarios.AsNoTracking()
        .Where(u => u.IdUsuario == id).Select(u => new UsuarioAdminEditarViewModel
        { IdUsuario = u.IdUsuario, Nombres = u.Nombres, Correo = u.Correo, IdRol = u.IdRol, Activo = u.Activo }).SingleOrDefaultAsync();

    public async Task GuardarAsync(UsuarioAdminEditarViewModel m, int actor)
    {
        string? hash = null;
        if (!string.IsNullOrEmpty(m.Password))
            hash = new PasswordHasher<Usuario>().HashPassword(new Usuario(), m.Password);
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        await cn.OpenAsync();
        using var tx = cn.BeginTransaction(IsolationLevel.Serializable);
        using var cmd = new SqlCommand("""
            SELECT r.Nombre FROM dbo.Usuarios u WITH (UPDLOCK,HOLDLOCK)
            JOIN dbo.Roles r ON r.IdRol=u.IdRol WHERE u.IdUsuario=@Actor AND u.Activo=1;
            """, cn, tx);
        cmd.Parameters.Add("@Actor", SqlDbType.Int).Value = actor;
        if (await cmd.ExecuteScalarAsync() as string != "Administrador")
            throw new InvalidOperationException("No tienes permisos para administrar usuarios.");
        cmd.Parameters.Clear();
        cmd.CommandText = "SELECT Nombre FROM dbo.Roles WHERE IdRol=@IdRol";
        cmd.Parameters.Add("@IdRol", SqlDbType.Int).Value = m.IdRol;
        var rol = await cmd.ExecuteScalarAsync() as string;
        if (rol is not ("Administrador" or "Ventas"))
            throw new InvalidOperationException("Selecciona un rol válido.");
        if (m.IdUsuario == actor && (!m.Activo || rol != "Administrador"))
            throw new InvalidOperationException("No puedes desactivar tu propia cuenta ni cambiar tu propio rol.");
        if (m.IdUsuario == 0 && hash == null)
            throw new InvalidOperationException("La contraseña es obligatoria para un usuario nuevo.");
        cmd.CommandText = "dbo.usp_Usuario_Guardar";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 150).Value = m.Nombres.Trim();
        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = m.Correo.Trim();
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = (object?)hash ?? DBNull.Value;
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = m.Activo;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = m.IdUsuario == 0 ? (object)DBNull.Value : m.IdUsuario;
        await cmd.ExecuteScalarAsync();
        tx.Commit();
    }
}
