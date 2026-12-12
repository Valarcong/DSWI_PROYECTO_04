
using Microsoft.AspNetCore.Mvc;
using RGMotors.Services;

namespace RGMotors.Controllers
{
    public class HomeController : Controller
    {
        private readonly CatalogoService _service;

        public HomeController(CatalogoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Catalogo(
            string? buscar,
            string? categoria,
            int? polos,
            string? ordenar)
        {
            ViewBag.Categorias =
                await _service.ListarCategoriasAsync();

            ViewBag.Buscar = buscar;
            ViewBag.Categoria = categoria;
            ViewBag.Polos = polos;
            ViewBag.Ordenar = ordenar;

            var productos =
                await _service.ListarFamiliasAsync(buscar, categoria);

            if (polos.HasValue)
            {
                productos = productos
                    .Where(p => p.Polos == polos)
                    .ToList();
            }

            productos = ordenar switch
            {
                "precio_asc" => productos
                    .OrderBy(p => p.PrecioDesde == null)
                    .ThenBy(p => p.PrecioDesde)
                    .ToList(),

                "precio_desc" => productos
                    .OrderBy(p => p.PrecioDesde == null)
                    .ThenByDescending(p => p.PrecioDesde)
                    .ToList(),

                "nombre_asc" => productos
                    .OrderBy(p => p.Nombre)
                    .ToList(),

                "nombre_desc" => productos
                    .OrderByDescending(p => p.Nombre)
                    .ToList(),

                _ => productos
            };

            return View(productos);
        }

        public async Task<IActionResult> Configurar(int id)
        {
            var variantes =
                await _service.ObtenerVariantesAsync(id);

            if (variantes.Count == 0)
            {
                return NotFound();
            }

            return View(variantes);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerBridas(int idMotor)
        {
            var bridas =
                await _service.ListarBridasAsync(idMotor);

            return Json(bridas.Select(b => new
            {
                id = b.IdProducto,
                nombre = b.Nombre,
                tipo = b.TipoBrida,
                frame = b.Frame,
                rodamiento = b.Rodamiento,
                precio = b.PrecioVentaPen,
                stock = b.Stock
            }));
        }
    }
}
