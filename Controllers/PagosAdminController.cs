using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RGMotors.Repositories;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador,Ventas")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PagosAdminController : Controller
{
    private readonly PagosAdminRepository _repository;

    public PagosAdminController(PagosAdminRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, string? estado, string? medio, int pagina = 1)
    {
        return View(await _repository.ListarAsync(buscar, estado, medio, pagina));
    }
}
