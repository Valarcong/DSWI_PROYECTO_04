using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using RGMotors.Data;
using RGMotors.Models;
using RGMotors.ViewModels;

namespace RGMotors.Repositories
{
    public class CatalogoRepository
    {
        private readonly AppDbContext _context;

        public CatalogoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<VwCatalogo>> ListarAsync(
            string? buscar = null,
            string? categoria = null)
        {
            var consulta = _context.VwCatalogos
                .AsNoTracking()
                .Where(p => p.Activo && (p.ModalidadVenta == "DIRECTA" || p.ModalidadVenta == "CONFIGURABLE" || p.ModalidadVenta == "COTIZACION")
                    && _context.Categorias.Any(c => c.IdCategoria == p.IdCategoria && c.Activo)
                    && _context.Marcas.Any(m => m.IdMarca == p.IdMarca && m.Activo));

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(p =>
                    p.Nombre.Contains(buscar) ||
                    p.Codigo.Contains(buscar));
            }

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                consulta = consulta.Where(p =>
                    p.Categoria == categoria);
            }

            return await consulta
                .OrderBy(p => p.Categoria)
                .ThenBy(p => p.Hp)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<string>> ListarCategoriasAsync()
        {
            return await _context.VwCatalogos
                .AsNoTracking()
                .Where(p => p.Activo && (p.ModalidadVenta == "DIRECTA" || p.ModalidadVenta == "CONFIGURABLE" || p.ModalidadVenta == "COTIZACION")
                    && _context.Categorias.Any(c => c.IdCategoria == p.IdCategoria && c.Activo)
                    && _context.Marcas.Any(m => m.IdMarca == p.IdMarca && m.Activo))
                .Select(p => p.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<List<VwCatalogo>> ListarBridasAsync(int idMotor)
        {
            return await _context.VwCatalogos
                .FromSqlInterpolated(
                    $"EXEC dbo.usp_Bridas_Compatibles @IdMotor={idMotor}")
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ConfiguracionCompraViewModel?> CalcularAsync(
            int idProducto,
            int? idBrida,
            int cantidad)
        {
            var parametros = new[]
            {
                new SqlParameter("@IdProducto", idProducto),
                new SqlParameter("@IdBrida", SqlDbType.Int)
                {
                    Value = (object?)idBrida ?? DBNull.Value
                },
                new SqlParameter("@Cantidad", cantidad)
            };

            var resultado = await _context.Database
                .SqlQueryRaw<ConfiguracionCompraViewModel>(
                    "EXEC dbo.usp_Configuracion_Calcular " +
                    "@IdProducto, @IdBrida, @Cantidad",
                    parametros)
                .ToListAsync();

            return resultado.FirstOrDefault();
        }

        public async Task<List<VwCatalogo>> ObtenerPorIdsAsync(List<int> ids)
        {
            return await _context.VwCatalogos
                .AsNoTracking()
                .Where(p => ids.Contains(p.IdProducto) && p.Activo)
                .ToListAsync();
        }
    }
}
