using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.Models;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class ProductosAdminRepository
{
    private readonly AppDbContext _context;
    public ProductosAdminRepository(AppDbContext context) => _context = context;

    public async Task<ProductosAdminViewModel> ListarAsync(string? buscar, string? tipo, string? estado, string? modalidad, int pagina)
    {
        buscar = buscar?.Trim() ?? "";
        tipo = tipo is "MOTOR" or "BRIDA" or "VALVULA" or "GENERAL" ? tipo : "";
        estado = estado is "ACTIVO" or "INACTIVO" ? estado : "";
        modalidad = modalidad is "DIRECTA" or "CONFIGURABLE" or "COTIZACION" or "COMPONENTE" ? modalidad : "";
        var consulta = _context.Productos.AsNoTracking();
        if (buscar.Length > 0)
            consulta = consulta.Where(p => p.Nombre.Contains(buscar) || p.Codigo.Contains(buscar) || (p.CodigoMaterial != null && p.CodigoMaterial.Contains(buscar)));
        if (tipo.Length > 0) consulta = consulta.Where(p => p.Tipo == tipo);
        if (modalidad.Length > 0) consulta = consulta.Where(p => p.ModalidadVenta == modalidad);
        if (estado == "ACTIVO") consulta = consulta.Where(p => p.Activo);
        if (estado == "INACTIVO") consulta = consulta.Where(p => !p.Activo);
        var modelo = new ProductosAdminViewModel { Buscar = buscar, Tipo = tipo, Estado = estado, Modalidad = modalidad, TotalRegistros = await consulta.CountAsync() };
        modelo.Pagina = Math.Clamp(pagina, 1, modelo.TotalPaginas);
        modelo.Productos = await consulta.Include(p => p.IdCategoriaNavigation).Include(p => p.IdMarcaNavigation)
            .OrderBy(p => p.Nombre).ThenBy(p => p.IdProducto).Skip((modelo.Pagina - 1) * ProductosAdminViewModel.TamanoPagina)
            .Take(ProductosAdminViewModel.TamanoPagina).ToListAsync();
        return modelo;
    }

    public Task<Producto?> ObtenerAsync(int id) => _context.Productos.AsNoTracking()
        .Include(p => p.Motore).Include(p => p.Brida).FirstOrDefaultAsync(p => p.IdProducto == id);

    public async Task CargarOpcionesAsync(ProductoEditarViewModel m)
    {
        var categorias = await _context.Categorias.AsNoTracking().Where(c => c.Activo || c.IdCategoria == m.IdCategoria).OrderBy(c => c.Nombre).ToListAsync();
        var marcas = await _context.Marcas.AsNoTracking().Where(c => c.Activo || c.IdMarca == m.IdMarca).OrderBy(c => c.Nombre).ToListAsync();
        var frames = await _context.Frames.AsNoTracking().Where(c => c.Activo || c.IdFrame == m.IdFrame).OrderBy(c => c.TamanoNominal).ThenBy(c => c.Codigo).ToListAsync();
        m.Categorias = categorias.Select(c => new SelectListItem(c.Nombre + (c.Activo ? "" : " (Inactivo)"), c.IdCategoria.ToString())).ToList();
        m.Marcas = marcas.Select(c => new SelectListItem(c.Nombre + (c.Activo ? "" : " (Inactivo)"), c.IdMarca.ToString())).ToList();
        m.Frames = frames.Select(c => new SelectListItem(c.Codigo + (c.Activo ? "" : " (Inactivo)"), c.IdFrame.ToString())).ToList();
    }

    public async Task<bool> ReferenciasValidasAsync(ProductoEditarViewModel m, Producto? anterior)
    {
        if (!await _context.Categorias.AnyAsync(c => c.IdCategoria == m.IdCategoria && (c.Activo || (!m.Activo && anterior != null && c.IdCategoria == anterior.IdCategoria)))) return false;
        if (!await _context.Marcas.AnyAsync(c => c.IdMarca == m.IdMarca && (c.Activo || (!m.Activo && anterior != null && c.IdMarca == anterior.IdMarca)))) return false;
        if (m.MetodoConfiguracion == "VARIANTES" || m.Tipo == "BRIDA")
        {
            int? frameAnterior = anterior?.Motore?.IdFrame ?? anterior?.Brida?.IdFrame;
            if (!await _context.Frames.AnyAsync(f => f.IdFrame == m.IdFrame && (f.Activo || (!m.Activo && f.IdFrame == frameAnterior)))) return false;
        }
        return true;
    }

    public async Task<int> GuardarAsync(ProductoEditarViewModel m)
    {
        SqlParameter P(string nombre, SqlDbType tipo, object? valor, int longitud = 0)
        {
            var p = new SqlParameter(nombre, tipo) { Value = valor ?? DBNull.Value };
            if (longitud > 0) p.Size = longitud;
            return p;
        }
        var precio = P("@PrecioBase", SqlDbType.Decimal, m.ModalidadVenta == "COTIZACION" ? 0m : m.PrecioBase);
        precio.Precision = 19; precio.Scale = 8;
        var hp = P("@HP", SqlDbType.Decimal, m.MetodoConfiguracion == "VARIANTES" ? m.Hp : null);
        hp.Precision = 9; hp.Scale = 3;
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        using var cmd = new SqlCommand("dbo.usp_Producto_Guardar", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(new SqlParameter[] {
            P("@Codigo", SqlDbType.NVarChar, m.Codigo.Trim(), 60),
            P("@IdCategoria", SqlDbType.Int, m.IdCategoria), P("@IdMarca", SqlDbType.Int, m.IdMarca),
            P("@Tipo", SqlDbType.VarChar, m.Tipo, 10), P("@Nombre", SqlDbType.NVarChar, m.Nombre.Trim(), 200), precio,
            P("@MonedaBase", SqlDbType.Char, m.MonedaBase, 3), P("@CodigoMaterial", SqlDbType.NVarChar, m.CodigoMaterial?.Trim(), 40),
            P("@Descripcion", SqlDbType.NVarChar, m.Descripcion?.Trim(), 1000), P("@ImagenUrl", SqlDbType.NVarChar, m.ImagenUrl?.Trim(), 500),
            P("@Activo", SqlDbType.Bit, m.Activo), P("@IdProducto", SqlDbType.Int, m.IdProducto), hp,
            P("@Polos", SqlDbType.Int, m.MetodoConfiguracion == "VARIANTES" ? m.Polos : null), P("@IdFrame", SqlDbType.Int, (m.MetodoConfiguracion == "VARIANTES" || m.Tipo == "BRIDA") ? m.IdFrame : null),
            P("@TipoBrida", SqlDbType.VarChar, m.Tipo == "BRIDA" ? m.TipoBrida : null, 2), P("@Rodamiento", SqlDbType.NVarChar, m.Tipo == "BRIDA" ? m.Rodamiento?.Trim() : null, 40),
            P("@Linea", SqlDbType.NVarChar, "W22-IE2", 40),
            P("@ModalidadVenta", SqlDbType.VarChar, m.ModalidadVenta, 15),
            P("@MetodoConfiguracion", SqlDbType.VarChar, m.MetodoConfiguracion, 15) });
        await cn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado is int id ? id : throw new InvalidOperationException("No se recibió el identificador del producto.");
    }
}
