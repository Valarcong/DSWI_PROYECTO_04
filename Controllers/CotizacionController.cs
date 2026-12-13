using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.Services;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

public class CotizacionController : Controller
{
    private readonly CatalogoService _catalogo;
    private readonly CaracteristicasProductoRepository _caracteristicas;
    private readonly CotizacionPublicaRepository _repository;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<CotizacionController> _logger;

    public CotizacionController(CatalogoService catalogo, CaracteristicasProductoRepository caracteristicas,
        CotizacionPublicaRepository repository, IWebHostEnvironment environment, ILogger<CotizacionController> logger)
    {
        _catalogo = catalogo;
        _caracteristicas = caracteristicas;
        _repository = repository;
        _environment = environment;
        _logger = logger;
    }

    private async Task<bool> CargarAsync(CotizacionPublicaViewModel m)
    {
        var producto = await _catalogo.ObtenerProductoAsync(m.IdProducto);
        if (producto == null || producto.ModalidadVenta != "COTIZACION") return false;
        m.Producto = producto;
        m.Campos = (await _caracteristicas.ListarAsync(m.IdProducto)).Where(c => c.Activo).ToList();
        return true;
    }

    [HttpGet]
    public async Task<IActionResult> Solicitar(int id)
    {
        var m = new CotizacionPublicaViewModel { IdProducto = id };
        return await CargarAsync(m) ? View(m) : NotFound();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Solicitar(CotizacionPublicaViewModel m)
    {
        if (!await CargarAsync(m)) return NotFound();
        if (m.Campos.Count == 0) ModelState.AddModelError("", "La ficha técnica todavía no está disponible.");
        foreach (var c in m.Campos)
        {
            var id = c.IdCaracteristica!.Value;
            if (!m.Respuestas.TryGetValue(id, out var valor))
            {
                ModelState.AddModelError("", "La ficha técnica cambió. Revise los campos nuevamente.");
                continue;
            }
            if (c.Obligatorio && string.IsNullOrWhiteSpace(valor))
                ModelState.AddModelError("", $"Complete {c.Nombre}.");
            if (valor?.Length > 1000) ModelState.AddModelError("", $"{c.Nombre}: máximo 1000 caracteres.");
        }
        if (m.Respuestas.Keys.Any(id => !m.Campos.Any(c => c.IdCaracteristica == id)))
            ModelState.AddModelError("", "La ficha técnica cambió. Revise los campos nuevamente.");
        if (!ModelState.IsValid) return View(m);

        string? ruta = null, fisica = null;
        if (m.Adjunto != null)
        {
            if (m.Adjunto.Length <= 0 || m.Adjunto.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("", "El adjunto debe pesar entre 1 byte y 5 MB.");
                return View(m);
            }
            using var memoria = new MemoryStream();
            await m.Adjunto.CopyToAsync(memoria);
            var bytes = memoria.ToArray();
            string? extension = bytes.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10}) ? ".png"
                : bytes.AsSpan().StartsWith(new byte[] {255,216,255}) ? ".jpg"
                : bytes.AsSpan().StartsWith(new byte[] {37,80,68,70,45}) ? ".pdf" : null;
            if (extension == null)
            {
                ModelState.AddModelError("", "Solo se admiten archivos JPG, PNG o PDF.");
                return View(m);
            }
            var nombre = Guid.NewGuid().ToString("N") + extension;
            var carpeta = Path.Combine(_environment.ContentRootPath, "App_Data", "Cotizaciones");
            fisica = Path.Combine(carpeta, nombre);
            ruta = "App_Data/Cotizaciones/" + nombre;
            try
            {
                Directory.CreateDirectory(carpeta);
                await System.IO.File.WriteAllBytesAsync(fisica, bytes);
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "Error al guardar adjunto de cotización.");
                Eliminar(fisica);
                ModelState.AddModelError("", "No se pudo guardar el adjunto.");
                return View(m);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Error de acceso al guardar adjunto.");
                Eliminar(fisica);
                ModelState.AddModelError("", "No se pudo guardar el adjunto.");
                return View(m);
            }
        }
        try
        {
            TempData["IdCotizacion"] = await _repository.RegistrarAsync(m, ruta);
            return RedirectToAction(nameof(Confirmacion));
        }
        catch (SqlException ex) when (ex.Number >= 50200 && ex.Number <= 50208)
        {
            Eliminar(fisica);
            ModelState.AddModelError("", ex.Message);
            return View(m);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar cotización.");
            ModelState.AddModelError("", "No se pudo verificar el registro. Consulte con Ventas antes de volver a enviarlo.");
            return View(m);
        }
    }

    [HttpGet]
    public IActionResult Confirmacion()
    {
        return TempData["IdCotizacion"] is int id ? View(id) : RedirectToAction("Catalogo", "Home");
    }

    private void Eliminar(string? ruta)
    {
        if (ruta == null) return;
        try { System.IO.File.Delete(ruta); }
        catch (IOException ex) { _logger.LogWarning(ex, "No se pudo eliminar adjunto."); }
        catch (UnauthorizedAccessException ex) { _logger.LogWarning(ex, "No se pudo eliminar adjunto."); }
    }
}
