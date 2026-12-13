using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador")]
public class CompatibilidadesAdminController : Controller
{
    private readonly CompatibilidadesAdminRepository _repository;
    private readonly ILogger<CompatibilidadesAdminController> _logger;
    public CompatibilidadesAdminController(CompatibilidadesAdminRepository repository, ILogger<CompatibilidadesAdminController> logger)
    { _repository=repository; _logger=logger; }

    [HttpGet]
    public async Task<IActionResult> Index(int? idMotor, int? idBrida)
    {
        var model=await _repository.ConsultarAsync(idMotor);
        if(idMotor.HasValue && model.Motor==null) return NotFound();
        if(idBrida.HasValue)
        {
            var b=model.Bridas.FirstOrDefault(x=>x.Id==idBrida && x.MismoFrame);
            if(b==null) return NotFound();
            model.Edicion.IdBrida=b.Id;
            model.Edicion.ReferenciaTecnica=b.ReferenciaTecnica;
            model.Edicion.Activo=b.CompatibilidadActiva;
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(CompatibilidadEditarViewModel edicion)
    {
        var model=await _repository.ConsultarAsync(edicion.IdMotor);
        if(model.Motor==null) return NotFound();
        if(!model.Bridas.Any(b=>b.Id==edicion.IdBrida && b.MismoFrame))
            ModelState.AddModelError(nameof(edicion.IdBrida),"Selecciona una brida del mismo Frame nominal.");
        if(string.IsNullOrWhiteSpace(edicion.ReferenciaTecnica))
            ModelState.AddModelError(nameof(edicion.ReferenciaTecnica),"Ingresa la referencia técnica.");
        if(ModelState.IsValid)
        {
            try
            {
                await _repository.GuardarAsync(edicion);
                TempData["Mensaje"]="Compatibilidad guardada correctamente.";
                return RedirectToAction(nameof(Index),new { idMotor=edicion.IdMotor });
            }
            catch(InvalidOperationException ex) { ModelState.AddModelError("",ex.Message); }
            catch(SqlException ex) when(ex.Number==50012) { ModelState.AddModelError("","Frame nominal diferente o componente inexistente."); }
            catch(Exception ex) { _logger.LogError(ex,"Error al guardar compatibilidad"); ModelState.AddModelError("","No se pudo guardar la compatibilidad."); }
        }
        model.Edicion=edicion;
        return View("Index",model);
    }
}
