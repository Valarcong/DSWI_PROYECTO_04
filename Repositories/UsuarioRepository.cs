using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.Models;

namespace RGMotors.Repositories;

public class UsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u =>
                u.Correo == correo && u.Activo);
    }
}