using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador,Ventas")]
public class CotizacionesAdminController : Controller
{
    private readonly CotizacionesAdminRepository _repository;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<CotizacionesAdminController> _logger;

    public CotizacionesAdminController(CotizacionesAdminRepository repository, IWebHostEnvironment environment, ILogger<CotizacionesAdminController> logger)
    {
        _repository = repository;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, string? estado, int pagina = 1)
        => View(await _repository.ListarAsync(buscar, estado, pagina));

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var modelo = await _repository.ObtenerAsync(id);
        return modelo == null ? NotFound() : View(modelo);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Adjunto(int id)
    {
        var ruta = await _repository.ObtenerAdjuntoAsync(id);
        const string prefijo = "App_Data/Cotizaciones/";
        if (ruta == null || !ruta.StartsWith(prefijo, StringComparison.Ordinal)) return NotFound();
        var nombre = ruta[prefijo.Length..];
        var extension = Path.GetExtension(nombre).ToLowerInvariant();
        if (nombre.Contains('/') || nombre.Contains('\\') || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(nombre), "N", out _) || extension is not (".jpg" or ".png" or ".pdf")) return NotFound();
        var fisica = Path.Combine(_environment.ContentRootPath, "App_Data", "Cotizaciones", nombre);
        if (!System.IO.File.Exists(fisica)) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        var mime = extension switch { ".pdf" => "application/pdf", ".png" => "image/png", _ => "image/jpeg" };
        return PhysicalFile(fisica, mime, $"Cotizacion-{id:D6}{extension}");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Atender(int id, string? estado, string? respuesta)
    {
        if (id <= 0) return BadRequest();
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int usuario) || usuario <= 0) return Forbid();
        if (!ModelState.IsValid || estado is not ("ATENDIDA" or "CERRADA") || string.IsNullOrWhiteSpace(respuesta) || respuesta.Length > 2000)
        {
            TempData["ErrorCotizacion"] = "Seleccione un estado válido y registre una respuesta de hasta 2000 caracteres.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        try
        {
            await _repository.AtenderAsync(id, usuario, estado, respuesta.Trim());
            TempData["MensajeCotizacion"] = "Atención registrada correctamente. No se ha enviado ningún correo automático.";
        }
        catch (SqlException ex) when (ex.Number is 50030 or 50038 or 50039)
        {
            TempData["ErrorCotizacion"] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al atender cotización {Id}", id);
            TempData["ErrorCotizacion"] = "No se pudo verificar la actualización. Revise el estado antes de volver a intentarlo.";
        }
        return RedirectToAction(nameof(Detalle), new { id });
    }
}
