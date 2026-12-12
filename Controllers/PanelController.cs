using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RGMotors.Repositories;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador,Ventas")]
public class PanelController : Controller
{
    private readonly PanelRepository _repository;

    public PanelController(PanelRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _repository.ObtenerResumenAsync();
        return View(model);
    }
}
