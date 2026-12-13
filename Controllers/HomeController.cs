using Microsoft.AspNetCore.Mvc;
using RGMotors.Services;
using RGMotors.Repositories;
using System.Globalization;

namespace RGMotors.Controllers
{
    public class HomeController : Controller
    {
        private readonly CatalogoService _service;
        public HomeController(CatalogoService service) => _service = service;

        public async Task<IActionResult> Index() => View(await _service.ListarFamiliasAsync());

        public async Task<IActionResult> Catalogo(string? buscar, string? categoria, int? polos, string? ordenar)
        {
            ViewBag.Categorias = await _service.ListarCategoriasAsync();
            ViewBag.Buscar = buscar;
            ViewBag.Categoria = categoria;
            ViewBag.Polos = polos;
            ViewBag.Ordenar = ordenar;
            var productos = await _service.ListarFamiliasAsync(buscar, categoria);
            ViewBag.MostrarPolos = string.IsNullOrWhiteSpace(categoria) || productos.Any(p => p.EsMotorVariantes) || polos.HasValue;
            if (polos.HasValue) productos = productos.Where(p => p.EsMotorVariantes && p.Polos == polos).ToList();
            productos = ordenar switch
            {
                "precio_asc" => productos.OrderBy(p => p.PrecioDesde == null).ThenBy(p => p.PrecioDesde).ToList(),
                "precio_desc" => productos.OrderBy(p => p.PrecioDesde == null).ThenByDescending(p => p.PrecioDesde).ToList(),
                "nombre_asc" => productos.OrderBy(p => p.Nombre).ToList(),
                "nombre_desc" => productos.OrderByDescending(p => p.Nombre).ToList(),
                _ => productos
            };
            return View(productos);
        }

        public async Task<IActionResult> Producto(int id)
        {
            var producto = await _service.ObtenerProductoAsync(id);
            if (producto == null) return NotFound();
            if (producto.MetodoConfiguracion == "VARIANTES" && producto.ModalidadVenta == "CONFIGURABLE")
                return RedirectToAction(nameof(Configurar), new { id });
            if (producto.ModalidadVenta == "CONFIGURABLE" && producto.MetodoConfiguracion == "ADICIONALES")
                return RedirectToAction(nameof(ConfigurarOpciones), new { id });
            return View(producto);
        }

        [HttpGet]
        public async Task<IActionResult> ConfigurarOpciones(int id,
            [FromServices] ConfiguradorOpcionesRepository repositorio)
        {
            var modelo = await repositorio.ObtenerAsync(id);
            return modelo == null ? NotFound() : View(modelo);
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> CalcularOpciones(int id, int[]? opciones, int cantidad,
            [FromServices] ConfiguradorOpcionesRepository repositorio)
        {
            if (!ModelState.IsValid || cantidad < 1 || cantidad > 100000 || opciones == null)
                return BadRequest(new { mensaje = "Cantidad o configuración inválida." });

            var modelo = await repositorio.ObtenerAsync(id);
            if (modelo == null) return NotFound(new { mensaje = "Producto no disponible." });
            List<RGMotors.ViewModels.SeleccionOpcionViewModel> seleccion;
            try { seleccion = modelo.Seleccionar(opciones); }
            catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
            var unitario = modelo.EnSoles(modelo.PrecioBase + seleccion.Sum(o => o.Recargo));
            var cultura = CultureInfo.GetCultureInfo("es-PE");
            string Formato(decimal importe) => importe.ToString("N2", cultura);
            return Json(new
            {
                precioBase = Formato(modelo.EnSoles(modelo.PrecioBase)),
                adicionales = Formato(unitario - modelo.EnSoles(modelo.PrecioBase)),
                precioUnitario = Formato(unitario),
                precioUnitarioValor = unitario.ToString("0.00", CultureInfo.InvariantCulture),
                diasPreparacion = modelo.Preparacion(seleccion),
                total = Formato(unitario * cantidad),
                stock = modelo.Stock,
                stockSuficiente = modelo.Stock >= cantidad
            });
        }

        public async Task<IActionResult> Configurar(int id)
        {
            var variantes = await _service.ObtenerVariantesAsync(id);
            if (variantes.Count == 0) return NotFound();
            return View(variantes);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerBridas(int idMotor)
        {
            var bridas = await _service.ListarBridasAsync(idMotor);
            return Json(bridas.Select(b => new
            {
                id = b.IdProducto, nombre = b.Nombre, tipo = b.TipoBrida, frame = b.Frame,
                rodamiento = b.Rodamiento, precio = b.PrecioVentaPen, stock = b.Stock
            }));
        }
    }
}
