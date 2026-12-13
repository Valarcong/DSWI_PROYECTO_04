using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportesAdminController : Controller
{
    private readonly ReportesAdminRepository _repository;
    public ReportesAdminController(ReportesAdminRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<IActionResult> Index(string tipo = "pedidos", DateTime? desde = null,
        DateTime? hasta = null, string? estado = null, int? idCategoria = null,
        int? stockMaximo = null, string? busqueda = null, int pagina = 1)
    {
        tipo = tipo is "pedidos" or "ventas" or "inventario" ? tipo : "pedidos";
        var m = new ReportesAdminViewModel
        {
            Tipo = tipo, Desde = desde?.Date, Hasta = hasta?.Date,
            Estado = estado is "PENDIENTE" or "CONFIRMADO" or "PREPARACION" or "LISTO" or "ENTREGADO" or "RECHAZADO" ? estado : "",
            IdCategoria = idCategoria, StockMaximo = stockMaximo,
            Busqueda = busqueda?.Trim() ?? "", Pagina = Math.Max(1, pagina)
        };
        if (tipo != "inventario" && desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date)
            ModelState.AddModelError("", "La fecha inicial no puede ser posterior a la fecha final.");
        if (tipo == "inventario" && (stockMaximo < 0 || idCategoria <= 0 || m.Busqueda.Length > 150))
            ModelState.AddModelError("", "Revisa la categoria, el stock maximo y la longitud de la busqueda.");
        if (!ModelState.IsValid)
            return View(m);
        return View(await _repository.ListarAsync(m));
    }
}
