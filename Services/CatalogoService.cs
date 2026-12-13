using RGMotors.Models;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Services
{
    public class CatalogoService
    {
        private readonly CatalogoRepository _repository;
        public CatalogoService(CatalogoRepository repository) => _repository = repository;

        private static bool EsMotorVariantes(VwCatalogo p) =>
            p.Tipo == "MOTOR" && p.ModalidadVenta == "CONFIGURABLE" &&
            p.MetodoConfiguracion == "VARIANTES" && p.Polos.HasValue;

        public Task<List<VwCatalogo>> ListarAsync(string? buscar = null, string? categoria = null) =>
            _repository.ListarAsync(buscar, categoria);

        public Task<List<string>> ListarCategoriasAsync() => _repository.ListarCategoriasAsync();

        public async Task<List<FamiliaCatalogoViewModel>> ListarFamiliasAsync(string? buscar = null, string? categoria = null)
        {
            var productos = await _repository.ListarAsync();
            return productos.GroupBy(p => EsMotorVariantes(p)
                ? $"M-{p.IdMarca}-{p.IdCategoria}-{p.Polos}" : $"P-{p.IdProducto}")
                .Where(g => g.Any(p =>
                    (string.IsNullOrWhiteSpace(buscar) || p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                     p.Codigo.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                     (p.CodigoMaterial?.Contains(buscar, StringComparison.OrdinalIgnoreCase) ?? false)) &&
                    (string.IsNullOrWhiteSpace(categoria) || p.Categoria == categoria)))
                .Select(g =>
                {
                    var primero = g.First();
                    var motor = EsMotorVariantes(primero);
                    return new FamiliaCatalogoViewModel
                    {
                        IdProducto = primero.IdProducto, IdCategoria = primero.IdCategoria,
                        Nombre = motor ? $"Motor {primero.Marca} W22 IE2 - {primero.Polos} polos" : primero.Nombre,
                        Categoria = primero.Categoria, Marca = primero.Marca,
                        Polos = motor ? primero.Polos : null,
                        PrecioDesde = primero.ModalidadVenta == "COTIZACION" ? null : g.Min(p => p.PrecioVentaPen),
                        CantidadVariantes = g.Count(), Disponible = g.Any(p => p.Stock > 0),
                        ImagenUrl = g.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.ImagenUrl))?.ImagenUrl,
                        ModalidadVenta = primero.ModalidadVenta, MetodoConfiguracion = primero.MetodoConfiguracion
                    };
                }).OrderBy(p => p.Categoria).ThenBy(p => p.Nombre).ToList();
        }

        public async Task<VwCatalogo?> ObtenerProductoAsync(int id)
        {
            var productos = await _repository.ListarAsync();
            return productos.FirstOrDefault(p => p.IdProducto == id);
        }

        public async Task<List<VwCatalogo>> ObtenerVariantesAsync(int id)
        {
            var productos = await _repository.ListarAsync();
            var referencia = productos.FirstOrDefault(p => p.IdProducto == id && EsMotorVariantes(p));
            if (referencia == null) return new List<VwCatalogo>();
            return productos.Where(p => EsMotorVariantes(p) && p.IdMarca == referencia.IdMarca &&
                    p.IdCategoria == referencia.IdCategoria && p.Polos == referencia.Polos &&
                    p.Hp.HasValue && !string.IsNullOrWhiteSpace(p.Frame))
                .OrderBy(p => p.Hp).ThenBy(p => p.Frame).ToList();
        }

        public async Task<List<VwCatalogo>> ListarBridasAsync(int idMotor)
        {
            var motor = await ObtenerProductoAsync(idMotor);
            if (motor == null || !EsMotorVariantes(motor)) return new List<VwCatalogo>();
            return await _repository.ListarBridasAsync(idMotor);
        }
    }
}
