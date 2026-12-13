using Microsoft.AspNetCore.Mvc;
using RGMotors.Repositories;
using RGMotors.Services;
using System.Globalization;

namespace RGMotors.Controllers;

public class CompraOpcionesController : Controller
{
    private readonly CarritoService _carrito;
    private readonly ConfiguradorOpcionesRepository _repositorio;
    public CompraOpcionesController(CarritoService carrito, ConfiguradorOpcionesRepository repositorio)
    {
        _carrito = carrito;
        _repositorio = repositorio;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Agregar(int idProducto, int[]? opciones, int cantidad, string? precioMostrado)
    {
        try
        {
            if (!ModelState.IsValid || opciones == null ||
                !decimal.TryParse(precioMostrado, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var precio))
                throw new InvalidOperationException("Configuración inválida. Vuelve a calcular el precio.");
            await _carrito.AgregarOpcionesAsync(HttpContext.Session, idProducto, opciones, cantidad, precio, _repositorio);
            TempData["Mensaje"] = "Producto configurado agregado correctamente.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Index", "Carrito");
    }
}
