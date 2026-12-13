using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RGMotors.Repositories;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador,Ventas")]
public class PedidosAdminController : Controller
{
    private readonly PedidosAdminRepository _repository;
    private readonly IWebHostEnvironment _environment;

    private readonly ILogger<PedidosAdminController> _logger;

    public PedidosAdminController(PedidosAdminRepository repository, IWebHostEnvironment environment,
        ILogger<PedidosAdminController> logger)
    {
        _repository = repository;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, string? estado, int pagina = 1)
    {
        return View(await _repository.ListarAsync(buscar, estado, pagina));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id, [FromServices] ConfiguradorOpcionesRepository opciones)
    {
        var pedido = await _repository.ObtenerAsync(id);
        if (pedido == null) return NotFound();
        ViewBag.Caracteristicas = await opciones.ListarHistoricasAsync(id);
        return View(pedido);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Comprobante(int id)
    {
        var ruta = await _repository.ObtenerComprobanteAsync(id);
        const string prefijo = "App_Data/Comprobantes/";
        if (string.IsNullOrWhiteSpace(ruta) || !ruta.StartsWith(prefijo, StringComparison.Ordinal))
            return NotFound();

        var nombre = ruta[prefijo.Length..];
        var extension = Path.GetExtension(nombre).ToLowerInvariant();
        if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(nombre), "N", out _)
            || nombre.Contains('/') || nombre.Contains('\\') || extension is not (".jpg" or ".png"))
            return NotFound();

        var fisica = Path.Combine(_environment.ContentRootPath, "App_Data", "Comprobantes", nombre);
        if (!System.IO.File.Exists(fisica)) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(fisica, extension == ".png" ? "image/png" : "image/jpeg");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Revisar(int id, bool? revisionTecnica,
        string? estadoPago, string? observaciones)
    {
        if (!ModelState.IsValid || revisionTecnica == null ||
            estadoPago is not ("PENDIENTE" or "VALIDADO" or "RECHAZADO") ||
            (observaciones?.Length ?? 0) > 1000)
        {
            TempData["ErrorPedido"] = "Selecciona los estados válidos y registra hasta 1000 caracteres de observaciones.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        return await EjecutarAsync(id,
            usuario => _repository.RevisarAsync(id, usuario, revisionTecnica.Value,
                estadoPago!, string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim()),
            "Revisión del pedido guardada correctamente.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(int id)
    {
        return await EjecutarAsync(id,
            usuario => _repository.ConfirmarAsync(id, usuario),
            "Pedido confirmado. Se descontaron las existencias correspondientes.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, string? nuevoEstado)
    {
        if (nuevoEstado is not ("PREPARACION" or "LISTO" or "ENTREGADO"))
        {
            TempData["ErrorPedido"] = "Estado de destino no permitido.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        return await EjecutarAsync(id,
            usuario => _repository.CambiarEstadoAsync(id, usuario, nuevoEstado!),
            "Estado del pedido actualizado correctamente.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rechazar(int id)
    {
        return await EjecutarAsync(id,
            usuario => _repository.RechazarAsync(id, usuario),
            "Pedido rechazado. No se descontaron existencias.");
    }

    private async Task<IActionResult> EjecutarAsync(int id, Func<int, Task> accion, string mensaje)
    {
        if (id <= 0) return BadRequest();
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuario) || usuario <= 0)
            return Forbid();

        try
        {
            await accion(usuario);
            TempData["MensajePedido"] = mensaje;
        }
        catch (SqlException ex) when (ex.Number >= 50000 && ex.Number <= 59999)
        {
            TempData["ErrorPedido"] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al gestionar pedido {IdPedido}", id);
            TempData["ErrorPedido"] = "No se pudo completar la operación. Verifica el estado actual antes de volver a intentarlo.";
        }
        return RedirectToAction(nameof(Detalle), new { id });
    }
}
