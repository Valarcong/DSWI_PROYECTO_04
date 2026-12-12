using RGMotors.Models;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Services
{
    public class CatalogoService
    {
        private readonly CatalogoRepository _repository;

        public CatalogoService(CatalogoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<VwCatalogo>> ListarAsync(
            string? buscar = null,
            string? categoria = null)
        {
            return await _repository.ListarAsync(buscar, categoria);
        }

        public async Task<List<string>> ListarCategoriasAsync()
        {
            return await _repository.ListarCategoriasAsync();
        }

        public async Task<List<FamiliaCatalogoViewModel>> ListarFamiliasAsync(
            string? buscar = null,
            string? categoria = null)
        {
            var productos = await _repository.ListarAsync();

            var familias = productos.GroupBy(p =>
                p.Polos.HasValue
                    ? $"M-{p.IdMarca}-{p.IdCategoria}-{p.Polos}"
                    : $"P-{p.IdProducto}");

            return familias
                .Where(g => g.Any(p =>
                    (string.IsNullOrWhiteSpace(buscar) ||
                     p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                     p.Codigo.Contains(buscar, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(categoria) ||
                     p.Categoria == categoria)))
                .Select(g =>
                {
                    var primero = g.First();

                    return new FamiliaCatalogoViewModel
                    {
                        IdProducto = primero.IdProducto,
                        IdCategoria = primero.IdCategoria,
                        Nombre = primero.Polos.HasValue
                            ? $"Motor WEG W22 IE2 - {primero.Polos} polos"
                            : primero.Nombre,
                        Categoria = primero.Categoria,
                        Marca = primero.Marca,
                        Polos = primero.Polos,
                        PrecioDesde = g.Min(p => p.PrecioVentaPen),
                        CantidadVariantes = g.Count(),
                        Disponible = g.Any(p => p.Stock > 0),
                        ImagenUrl = primero.ImagenUrl
                    };
                })
                .OrderBy(p => p.Categoria)
                .ThenBy(p => p.Nombre)
                .ToList();
        }

        public async Task<List<VwCatalogo>> ObtenerVariantesAsync(int id)
        {
            var productos = await _repository.ListarAsync();

            var referencia = productos.FirstOrDefault(p =>
                p.IdProducto == id && p.Polos.HasValue);

            if (referencia == null)
            {
                return new List<VwCatalogo>();
            }

            return productos
                .Where(p =>
                    p.IdMarca == referencia.IdMarca &&
                    p.IdCategoria == referencia.IdCategoria &&
                    p.Polos == referencia.Polos &&
                    p.Hp.HasValue &&
                    !string.IsNullOrWhiteSpace(p.Frame))
                .OrderBy(p => p.Hp)
                .ThenBy(p => p.Frame)
                .ToList();
        }

        public async Task<List<VwCatalogo>> ListarBridasAsync(int idMotor)
        {
            return await _repository.ListarBridasAsync(idMotor);
        }
    }


}

