
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Services;

namespace RGMotors.Controllers
{
    public class CarritoController : Controller
    {
        private readonly CarritoService _service;

        public CarritoController(CarritoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var carrito = _service.Obtener(HttpContext.Session);

            return View(carrito);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(
            int idProducto,
            int? idBrida,
            int cantidad,
            string modalidad)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Configuración inválida.";

                return RedirectToAction("Index");
            }

            try
            {
                await _service.AgregarAsync(
                    HttpContext.Session,
                    idProducto,
                    idBrida,
                    cantidad,
                    modalidad);

                TempData["Mensaje"] =
                    "Producto agregado correctamente.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (SqlException ex)
                when (ex.Number == 50002 ||
                      ex.Number == 50003 ||
                      ex.Number == 50004)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(string idItem)
        {
            _service.Eliminar(HttpContext.Session, idItem);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vaciar()
        {
            _service.Vaciar(HttpContext.Session);

            return RedirectToAction("Index");
        }
    }
}
