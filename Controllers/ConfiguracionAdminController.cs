using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador")]
public class ConfiguracionAdminController : Controller
{
    private readonly ConfiguracionAdminRepository _repository;
    private readonly ILogger<ConfiguracionAdminController> _logger;
    public ConfiguracionAdminController(ConfiguracionAdminRepository repository, ILogger<ConfiguracionAdminController> logger)
    { _repository = repository; _logger = logger; }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _repository.ObtenerAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarParametros([Bind("TipoCambio,MargenComercial,IGV,DiasEstandar,DiasAdicionales")] ParametrosAdminViewModel m)
    {
        if (!DecimalComercial.TryParse(m.TipoCambio, out var tc) || tc <= 0 || tc > 99999.9999m || decimal.Round(tc, 4) != tc)
            ModelState.AddModelError(nameof(m.TipoCambio), "El tipo de cambio debe ser positivo y tener hasta cuatro decimales.");
        if (!DecimalComercial.TryParse(m.MargenComercial, out var margen) || margen < 0 || margen > 999.99m || decimal.Round(margen, 2) != margen)
            ModelState.AddModelError(nameof(m.MargenComercial), "El margen debe estar entre 0 y 999.99 %.");
        if (!DecimalComercial.TryParse(m.IGV, out var igv) || igv < 0 || igv > 100 || decimal.Round(igv, 2) != igv)
            ModelState.AddModelError(nameof(m.IGV), "El IGV debe estar entre 0 y 100 %.");
        if ((long)(m.DiasEstandar ?? 0) + (m.DiasAdicionales ?? 0) > int.MaxValue)
            ModelState.AddModelError(nameof(m.DiasAdicionales), "El plazo total supera el máximo permitido.");
        if (ModelState.IsValid)
        {
            try
            {
                await _repository.GuardarParametrosAsync(tc, margen, igv, m.DiasEstandar!.Value, m.DiasAdicionales!.Value);
                TempData["MensajeConfiguracion"] = "Parámetros comerciales actualizados.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            catch (SqlException ex) { _logger.LogError(ex, "Error al guardar parámetros."); ModelState.AddModelError("", "No se pudieron guardar los parámetros. Verifica los valores actuales."); }
        }
        var actual = await _repository.ObtenerAsync();
        m.FechaActualizacion = actual.FechaActualizacion;
        m.Tarifas = actual.Tarifas;
        return View("Index", m);
    }

    [HttpGet]
    public async Task<IActionResult> EditarTarifa(int id)
    {
        var m = (await _repository.ListarTarifasAsync(id)).SingleOrDefault();
        if (m == null) return NotFound();
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarTarifa([Bind("IdFrame,PermiteEnvio,TarifaPEN")] TarifaAdminViewModel m)
    {
        var actual = (await _repository.ListarTarifasAsync(m.IdFrame)).SingleOrDefault();
        if (actual == null) return NotFound();
        m.Codigo = actual.Codigo;
        m.TamanoNominal = actual.TamanoNominal;
        m.Configurada = actual.Configurada;
        decimal tarifa = 0;
        if (!m.PermiteEnvio)
        {
            m.TarifaPEN = "0.00";
            ModelState.Remove(nameof(m.TarifaPEN));
        }
        else if (!DecimalComercial.TryParse(m.TarifaPEN, out tarifa) || tarifa < 0 || tarifa > 9999999999999999.99m || decimal.Round(tarifa, 2) != tarifa)
            ModelState.AddModelError(nameof(m.TarifaPEN), "Ingresa una tarifa válida con hasta dos decimales.");
        if (!ModelState.IsValid) return View(m);
        try
        {
            await _repository.GuardarTarifaAsync(m.IdFrame, m.PermiteEnvio, tarifa);
            TempData["MensajeConfiguracion"] = "Tarifa de transporte actualizada.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
        catch (SqlException ex) { _logger.LogError(ex, "Error al guardar tarifa."); ModelState.AddModelError("", "No se pudo guardar la tarifa. Verifica los valores actuales."); }
        return View(m);
    }
}
