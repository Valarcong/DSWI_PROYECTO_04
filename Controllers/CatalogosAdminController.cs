using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador")]
public class CatalogosAdminController : Controller
{
    private readonly CatalogosAdminRepository _repository;
    private readonly ILogger<CatalogosAdminController> _logger;
    public CatalogosAdminController(CatalogosAdminRepository repository, ILogger<CatalogosAdminController> logger)
    { _repository = repository; _logger = logger; }

    [HttpGet]
    public async Task<IActionResult> Index(string tipo = "categorias", string? buscar = null, string? estado = null, int pagina = 1)
    {
        if (tipo is not ("categorias" or "marcas" or "frames")) return BadRequest();
        return View(await _repository.ListarAsync(tipo, buscar, estado, pagina));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string tipo = "categorias", int? id = null)
    {
        if (tipo is not ("categorias" or "marcas" or "frames")) return BadRequest();
        var m = new CatalogoAdminEditarViewModel { Tipo = tipo };
        if (id.HasValue)
        {
            var item = await _repository.ObtenerAsync(tipo, id.Value);
            if (item == null) return NotFound();
            m.Id = item.Id; m.Nombre = item.Nombre; m.Activo = item.Activo; m.ProductosActivos = item.ProductosActivos; m.TamanoNominal = item.TamanoNominal;
        }
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(CatalogoAdminEditarViewModel m)
    {
        if (m.Tipo is not ("categorias" or "marcas" or "frames")) return BadRequest();
        if (m.Id.HasValue)
        {
            var item = await _repository.ObtenerAsync(m.Tipo, m.Id.Value);
            if (item == null) return NotFound();
            m.ProductosActivos = item.ProductosActivos;
        }
        if (string.IsNullOrWhiteSpace(m.Nombre)) ModelState.AddModelError(nameof(m.Nombre), "Ingresa un nombre válido.");
        if (m.Tipo == "frames")
        {
            if (m.Nombre?.Trim().Length > 20) ModelState.AddModelError(nameof(m.Nombre), "El código del Frame admite máximo 20 caracteres.");
            if (!m.TamanoNominal.HasValue || m.TamanoNominal.Value <= 0)
                ModelState.AddModelError(nameof(m.TamanoNominal), "Ingresa un tamaño nominal mayor que cero.");
        }
        if (!m.Activo && m.ProductosActivos > 0) ModelState.AddModelError(nameof(m.Activo), "Desactiva primero los productos activos asociados.");
        if (ModelState.IsValid)
        {
            try
            {
                await _repository.GuardarAsync(m);
                TempData["Mensaje"] = "Registro guardado correctamente.";
                return RedirectToAction(nameof(Index), new { tipo = m.Tipo });
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            { ModelState.AddModelError(nameof(m.Nombre), "Ya existe un registro con ese nombre."); }
            catch (InvalidOperationException ex)
            { ModelState.AddModelError("", ex.Message); }
            catch (Exception ex)
            { _logger.LogError(ex, "Error al guardar catálogo"); ModelState.AddModelError("", "No se pudo guardar el registro."); }
        }
        return View(m);
    }
}
