using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.Models;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class InventarioAdminRepository
{
    private readonly AppDbContext _context;

    public InventarioAdminRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventarioAdminViewModel> ListarAsync(string? buscar, string? tipo,
        string? estado, string? existencia, int pagina)
    {
        buscar = buscar?.Trim() ?? "";
        tipo = tipo?.Trim().ToUpperInvariant() ?? "";
        estado = estado?.Trim().ToUpperInvariant() ?? "ACTIVO";
        existencia = existencia?.Trim().ToUpperInvariant() ?? "";
        if (tipo is not ("MOTOR" or "BRIDA" or "VALVULA" or "GENERAL")) tipo = "";
        if (estado is not ("ACTIVO" or "INACTIVO" or "TODOS")) estado = "ACTIVO";
        if (existencia is not ("BAJO" or "AGOTADO" or "DISPONIBLE")) existencia = "";

        var baseConsulta = _context.Productos.AsNoTracking().Where(p => p.ModalidadVenta != "COTIZACION");
        var activos = baseConsulta.Where(p => p.Activo);
        var modelo = new InventarioAdminViewModel
        {
            Buscar = buscar, Tipo = tipo, Estado = estado, Existencia = existencia,
            Activos = await activos.CountAsync(),
            StockBajo = await activos.CountAsync(p => p.Stock <= InventarioAdminViewModel.UmbralStockBajo),
            SinStock = await activos.CountAsync(p => p.Stock == 0)
        };

        var consulta = baseConsulta;
        if (estado == "ACTIVO") consulta = consulta.Where(p => p.Activo);
        if (estado == "INACTIVO") consulta = consulta.Where(p => !p.Activo);
        if (tipo.Length > 0) consulta = consulta.Where(p => p.Tipo == tipo);
        if (existencia == "BAJO") consulta = consulta.Where(p => p.Stock <= InventarioAdminViewModel.UmbralStockBajo);
        if (existencia == "AGOTADO") consulta = consulta.Where(p => p.Stock == 0);
        if (existencia == "DISPONIBLE") consulta = consulta.Where(p => p.Stock > InventarioAdminViewModel.UmbralStockBajo);
        if (buscar.Length > 0)
            consulta = consulta.Where(p => p.Nombre.Contains(buscar) || p.Codigo.Contains(buscar)
                || (p.CodigoMaterial != null && p.CodigoMaterial.Contains(buscar)));

        modelo.TotalRegistros = await consulta.CountAsync();
        modelo.Pagina = Math.Clamp(pagina, 1, modelo.TotalPaginas);
        modelo.Productos = await consulta.Include(p => p.IdCategoriaNavigation)
            .OrderBy(p => p.Nombre).ThenBy(p => p.IdProducto)
            .Skip((modelo.Pagina - 1) * InventarioAdminViewModel.TamanoPagina)
            .Take(InventarioAdminViewModel.TamanoPagina).ToListAsync();
        return modelo;
    }

    public Task<Producto?> ObtenerAsync(int id) => _context.Productos.AsNoTracking()
        .FirstOrDefaultAsync(p => p.IdProducto == id && p.ModalidadVenta != "COTIZACION");

    public async Task<MovimientosAdminViewModel> MovimientosAsync(int? idProducto, string? buscar,
        string? tipo, int pagina)
    {
        buscar = buscar?.Trim() ?? "";
        tipo = tipo?.Trim().ToUpperInvariant() ?? "";
        if (tipo is not ("ENTRADA" or "SALIDA")) tipo = "";
        var consulta = _context.MovimientosInventarios.AsNoTracking();
        var modelo = new MovimientosAdminViewModel { IdProducto = idProducto, Buscar = buscar, Tipo = tipo };
        if (idProducto.HasValue)
        {
            modelo.NombreProducto = await _context.Productos.AsNoTracking()
                .Where(p => p.IdProducto == idProducto.Value).Select(p => p.Nombre).FirstOrDefaultAsync();
            consulta = consulta.Where(m => m.IdProducto == idProducto.Value);
        }
        if (tipo.Length > 0) consulta = consulta.Where(m => m.Tipo == tipo);
        if (buscar.Length > 0)
            consulta = consulta.Where(m => m.IdProductoNavigation.Nombre.Contains(buscar)
                || m.IdProductoNavigation.Codigo.Contains(buscar)
                || (m.IdProductoNavigation.CodigoMaterial != null && m.IdProductoNavigation.CodigoMaterial.Contains(buscar))
                || m.Motivo.Contains(buscar) || m.IdUsuarioNavigation.Nombres.Contains(buscar));
        modelo.TotalRegistros = await consulta.CountAsync();
        modelo.Pagina = Math.Clamp(pagina, 1, modelo.TotalPaginas);
        modelo.Movimientos = await consulta.Include(m => m.IdProductoNavigation)
            .Include(m => m.IdUsuarioNavigation)
            .OrderByDescending(m => m.Fecha).ThenByDescending(m => m.IdMovimiento)
            .Skip((modelo.Pagina - 1) * InventarioAdminViewModel.TamanoPagina)
            .Take(InventarioAdminViewModel.TamanoPagina).ToListAsync();
        return modelo;
    }

    public Task<int> AjustarAsync(int id, int delta, string motivo, int idUsuario)
    {
        return _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_Inventario_Ajustar @IdProducto, @CantidadDelta, @Motivo, @IdUsuario",
            new SqlParameter("@IdProducto", SqlDbType.Int) { Value = id },
            new SqlParameter("@CantidadDelta", SqlDbType.Int) { Value = delta },
            new SqlParameter("@Motivo", SqlDbType.NVarChar, 300) { Value = motivo },
            new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
    }
}
