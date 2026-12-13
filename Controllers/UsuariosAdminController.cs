using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosAdminController : Controller
{
    private readonly UsuariosAdminRepository _repository;
    public UsuariosAdminController(UsuariosAdminRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, string? rol, string? estado, int pagina = 1)
        => View(await _repository.ListarAsync(buscar, rol, estado, pagina));

    private async Task CargarRolesAsync()
    {
        ViewBag.Roles = new SelectList(await _repository.RolesAsync(), "IdRol", "Nombre");
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id = 0)
    {
        if (id < 0) return BadRequest();
        var m = id == 0 ? new UsuarioAdminEditarViewModel() : await _repository.ObtenerAsync(id);
        if (m == null) return NotFound();
        await CargarRolesAsync();
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(UsuarioAdminEditarViewModel m)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actor) || actor <= 0) return Forbid();
        if (m.IdUsuario < 0) return BadRequest();
        if (m.IdUsuario == 0 && string.IsNullOrWhiteSpace(m.Password))
            ModelState.AddModelError(nameof(m.Password), "Ingresa una contraseña para el usuario nuevo.");
        if (!string.IsNullOrEmpty(m.Password) && string.IsNullOrWhiteSpace(m.Password))
            ModelState.AddModelError(nameof(m.Password), "La contraseña no puede contener únicamente espacios.");
        if (ModelState.IsValid)
        {
            try
            {
                await _repository.GuardarAsync(m, actor);
                TempData["Mensaje"] = "Usuario guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            { ModelState.AddModelError(nameof(m.Correo), "El correo ya está registrado."); }
            catch (SqlException ex) when (ex.Number is 50013 or 50014)
            { ModelState.AddModelError("", ex.Message); }
            catch (SqlException ex) when (ex.Number == 1205)
            { ModelState.AddModelError("", "Otra operación está modificando usuarios. Intenta nuevamente."); }
        }
        m.Password = null;
        m.ConfirmarPassword = null;
        // Preserve validation messages but never return a password as an input value.
        await CargarRolesAsync();
        return View(m);
    }
}
