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

        public async Task<IActionResult> Index(
            string? buscar,
            string? categoria)
        {
            ViewBag.Categorias =
                await _service.ListarCategoriasAsync();

            ViewBag.Buscar = buscar;
            ViewBag.Categoria = categoria;

            var productos =
                await _service.ListarFamiliasAsync(buscar, categoria);

            return View(productos);
        }

        public async Task<IActionResult> Configurar(int id)
        {
            var variantes = await _service.ObtenerVariantesAsync(id);

            if (variantes.Count == 0)
            {
                return NotFound();
            }

            return View(variantes);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerBridas(int idMotor)
        {
            var bridas = await _service.ListarBridasAsync(idMotor);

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