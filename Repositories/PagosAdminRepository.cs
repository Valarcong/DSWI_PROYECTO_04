using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class PagosAdminRepository
{
    private readonly AppDbContext _context;

    public PagosAdminRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagosAdminViewModel> ListarAsync(string? buscar, string? estado, string? medio, int pagina)
    {
        buscar = buscar?.Trim() ?? "";
        estado = estado?.Trim().ToUpperInvariant() ?? "";
        medio = medio?.Trim().ToUpperInvariant() ?? "";
        if (estado is not ("PENDIENTE" or "VALIDADO" or "RECHAZADO")) estado = "";
        if (medio is not ("TRANSFERENCIA" or "YAPE")) medio = "";

        var baseConsulta = _context.Pagos.AsNoTracking();
        var modelo = new PagosAdminViewModel
        {
            Buscar = buscar,
            Estado = estado,
            Medio = medio,
            Pendientes = await baseConsulta.CountAsync(p => p.Estado == "PENDIENTE"),
            Validados = await baseConsulta.CountAsync(p => p.Estado == "VALIDADO"),
            Rechazados = await baseConsulta.CountAsync(p => p.Estado == "RECHAZADO")
        };

        var consulta = baseConsulta;
        if (estado.Length > 0) consulta = consulta.Where(p => p.Estado == estado);
        if (medio.Length > 0) consulta = consulta.Where(p => p.Medio == medio);
        if (buscar.Length > 0)
        {
            var esNumero = int.TryParse(buscar.TrimStart('#'), out var id);
            consulta = consulta.Where(p => (esNumero && p.IdPedido == id)
                || p.IdPedidoNavigation.NombreComprador.Contains(buscar)
                || p.IdPedidoNavigation.Correo.Contains(buscar)
                || (p.NumeroOperacion != null && p.NumeroOperacion.Contains(buscar)));
        }

        modelo.TotalRegistros = await consulta.CountAsync();
        modelo.Pagina = Math.Clamp(pagina, 1, modelo.TotalPaginas);
        modelo.Pagos = await consulta.Include(p => p.IdPedidoNavigation)
            .Include(p => p.IdUsuarioRevisionNavigation)
            .OrderByDescending(p => p.IdPedidoNavigation.FechaRegistro)
            .ThenByDescending(p => p.IdPago)
            .Skip((modelo.Pagina - 1) * 20).Take(20).ToListAsync();
        return modelo;
    }
}
