using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador,Ventas")]
public class InventarioAdminController : Controller
{
    private readonly InventarioAdminRepository _repository;
    private readonly ILogger<InventarioAdminController> _logger;

    public InventarioAdminController(InventarioAdminRepository repository, ILogger<InventarioAdminController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, string? tipo, string? estado, string? existencia, int pagina = 1)
    {
        return View(await _repository.ListarAsync(buscar, tipo, estado, existencia, pagina));
    }

    [HttpGet]
    public async Task<IActionResult> Movimientos(int? idProducto, string? buscar, string? tipo, int pagina = 1)
    {
        var modelo = await _repository.MovimientosAsync(idProducto, buscar, tipo, pagina);
        if (idProducto.HasValue && modelo.NombreProducto == null) return NotFound();
        return View(modelo);
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Ajustar(int id)
    {
        var producto = await _repository.ObtenerAsync(id);
        if (producto == null) return NotFound();
        return View(producto);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajustar(int id, string? tipo, int cantidad, string? motivo)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario) || idUsuario <= 0)
            return Forbid();
        if (await _repository.ObtenerAsync(id) == null) return NotFound();
        tipo = tipo?.Trim().ToUpperInvariant();
        motivo = motivo?.Trim();
        if (!ModelState.IsValid || tipo is not ("ENTRADA" or "SALIDA") || cantidad <= 0
            || string.IsNullOrWhiteSpace(motivo) || motivo.Length > 300)
        {
            TempData["Error"] = "Selecciona el tipo, ingresa una cantidad positiva y un motivo de hasta 300 caracteres.";
            return RedirectToAction(nameof(Ajustar), new { id });
        }
        try
        {
            int delta = tipo == "ENTRADA" ? cantidad : -cantidad;
            await _repository.AjustarAsync(id, delta, motivo, idUsuario);
            TempData["Mensaje"] = "Movimiento registrado correctamente.";
            return RedirectToAction(nameof(Movimientos), new { idProducto = id });
        }
        catch (SqlException ex) when (ex.Number is 50015 or 50016 or 50017)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ajustar inventario del producto {IdProducto}", id);
            TempData["Error"] = "No se pudo confirmar la operación. Verifica el historial antes de volver a intentarlo.";
        }
        return RedirectToAction(nameof(Ajustar), new { id });
    }
}
