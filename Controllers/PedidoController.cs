
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Services;
using RGMotors.ViewModels;

namespace RGMotors.Controllers
{
    public class PedidoController : Controller
    {
        private readonly PedidoService _pedidoService;
        private readonly CarritoService _carritoService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<PedidoController> _logger;

        public PedidoController(
            PedidoService pedidoService,
            CarritoService carritoService,
            IWebHostEnvironment environment,
            ILogger<PedidoController> logger)
        {
            _pedidoService = pedidoService;
            _carritoService = carritoService;
            _environment = environment;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Finalizar()
        {
            var carrito = _carritoService.Obtener(
                HttpContext.Session);

            if (carrito.Count == 0)
                return RedirectToAction("Index", "Carrito");

            var modelo = new FinalizarCompraViewModel
            {
                Items = carrito
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Finalizar(
            FinalizarCompraViewModel modelo)
        {
            modelo.Items = _carritoService.Obtener(
                HttpContext.Session);

            if (modelo.Items.Count == 0)
                return RedirectToAction("Index", "Carrito");

            if (modelo.Modalidad == "ENVIO" &&
                string.IsNullOrWhiteSpace(modelo.Direccion))
            {
                ModelState.AddModelError(
                    "Direccion",
                    "Ingrese la dirección de entrega.");
            }

            if (modelo.Modalidad == "RECOJO")
                modelo.Direccion = null;

            if (modelo.Comprobante == null ||
                modelo.Comprobante.Length == 0)
            {
                ModelState.AddModelError(
                    "Comprobante",
                    "Debe adjuntar el comprobante de pago.");
            }
            else if (modelo.Comprobante.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "Comprobante",
                    "El archivo no debe superar los 5 MB.");
            }

            if (!ModelState.IsValid)
                return View(modelo);

            using var memoria = new MemoryStream();

            await modelo.Comprobante!.CopyToAsync(memoria);

            var contenido = memoria.ToArray();

            bool esPng = contenido.Length >= 8 &&
                contenido.Take(8).SequenceEqual(
                    new byte[]
                    {
                        137, 80, 78, 71, 13, 10, 26, 10
                    });

            bool esJpg = contenido.Length >= 3 &&
                contenido[0] == 255 &&
                contenido[1] == 216 &&
                contenido[2] == 255;

            if (!esPng && !esJpg)
            {
                ModelState.AddModelError(
                    "Comprobante",
                    "Solo se permiten imágenes JPG y PNG.");

                return View(modelo);
            }

            string extension = esPng ? ".png" : ".jpg";

            string nombreArchivo =
                Guid.NewGuid().ToString("N") + extension;

            string carpeta = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "Comprobantes");

            string rutaFisica = Path.Combine(
                carpeta,
                nombreArchivo);

            string rutaComprobante =
                "App_Data/Comprobantes/" + nombreArchivo;

            int idPedido;

            try
            {
                Directory.CreateDirectory(carpeta);

                await System.IO.File.WriteAllBytesAsync(
                    rutaFisica,
                    contenido);

                idPedido = await _pedidoService.RegistrarAsync(
                    modelo,
                    rutaComprobante);
            }
            catch (InvalidOperationException ex)
            {
                EliminarComprobante(rutaFisica);

                ModelState.AddModelError("", ex.Message);

                return View(modelo);
            }
            catch (SqlException ex)
                when (ex.Number >= 50000 && ex.Number <= 59999)
            {
                EliminarComprobante(rutaFisica);

                ModelState.AddModelError("", ex.Message);

                return View(modelo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al registrar el pedido.");

                ModelState.AddModelError("",
                    "No se pudo confirmar el registro. " +
                    "Verifique el pedido antes de volver a intentarlo.");

                return View(modelo);
            }

            _carritoService.Vaciar(HttpContext.Session);

            TempData["IdPedido"] = idPedido;

            return RedirectToAction("Confirmacion");
        }

        [HttpGet]
        public IActionResult Confirmacion()
        {
            if (TempData["IdPedido"] is not int idPedido)
                return RedirectToAction("Index", "Home");

            return View(idPedido);
        }

        private void EliminarComprobante(string ruta)
        {
            try
            {
                if (System.IO.File.Exists(ruta))
                    System.IO.File.Delete(ruta);
            }
            catch (IOException ex)
            {
                _logger.LogWarning(ex,
                    "No se pudo eliminar el comprobante.");
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex,
                    "No se pudo eliminar el comprobante.");
            }
        }
    }
}
