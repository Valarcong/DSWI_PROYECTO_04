using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador")]
public class ProductosAdminController : Controller
{
    private readonly ProductosAdminRepository _repository;
    private readonly ILogger<ProductosAdminController> _logger;
    private readonly CaracteristicasProductoRepository _caracteristicas;
    public ProductosAdminController(ProductosAdminRepository repository, ILogger<ProductosAdminController> logger, CaracteristicasProductoRepository caracteristicas)
    { _repository = repository; _logger = logger; _caracteristicas = caracteristicas; }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, string? tipo, string? estado, string? modalidad, int pagina = 1)
        => View(await _repository.ListarAsync(buscar, tipo, estado, modalidad, pagina));

    [HttpGet]
    public async Task<IActionResult> Editar(int? id)
    {
        var m = new ProductoEditarViewModel();
        if (id.HasValue)
        {
            var p = await _repository.ObtenerAsync(id.Value);
            if (p == null) return NotFound();
            m = new ProductoEditarViewModel
            {
                IdProducto = p.IdProducto, Codigo = p.Codigo, CodigoMaterial = p.CodigoMaterial,
                IdCategoria = p.IdCategoria, IdMarca = p.IdMarca, Tipo = p.Tipo, ModalidadVenta = p.ModalidadVenta, MetodoConfiguracion = p.MetodoConfiguracion, Nombre = p.Nombre,
                Descripcion = p.Descripcion, ImagenUrl = p.ImagenUrl, PrecioBase = p.PrecioBase,
                MonedaBase = p.MonedaBase, Activo = p.Activo, Stock = p.Stock,
                Hp = p.Motore?.Hp, Polos = p.Motore?.Polos, IdFrame = p.Motore?.IdFrame ?? p.Brida?.IdFrame,
                TipoBrida = p.Brida?.TipoBrida, Rodamiento = p.Brida?.Rodamiento
            };
        }
        await _repository.CargarOpcionesAsync(m);
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProductoEditarViewModel m)
    {
        var anterior = m.IdProducto.HasValue ? await _repository.ObtenerAsync(m.IdProducto.Value) : null;
        if (m.IdProducto.HasValue && anterior == null) return NotFound();
        if (anterior != null)
        {
            m.Stock = anterior.Stock;
            if (anterior.Tipo != m.Tipo) ModelState.AddModelError(nameof(m.Tipo), "No se puede cambiar el tipo de un producto existente.");
            if (anterior.MetodoConfiguracion != m.MetodoConfiguracion) ModelState.AddModelError(nameof(m.MetodoConfiguracion), "No se puede cambiar el método de un producto existente.");
            if (anterior.ModalidadVenta != m.ModalidadVenta) ModelState.AddModelError(nameof(m.ModalidadVenta), "No se puede cambiar la modalidad de un producto existente.");
        }
        if (ModelState.IsValid && !await _repository.ReferenciasValidasAsync(m, anterior))
            ModelState.AddModelError("", "Selecciona una categoría, marca y Frame válidos y activos para el producto.");
        if (ModelState.IsValid)
        {
            try
            {
                int idGuardado = await _repository.GuardarAsync(m);
                TempData["Mensaje"] = "Producto guardado correctamente.";
                if (m.ModalidadVenta == "COTIZACION" || m.MetodoConfiguracion == "ADICIONALES")
                    return RedirectToAction(nameof(Ficha), new { id = idGuardado });
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            { ModelState.AddModelError(nameof(m.Codigo), "El código ya existe."); }
            catch (SqlException ex) when (ex.Number is >= 50008 and <= 50011 or 50110 or 50111 or 50130 or 50131)
            { ModelState.AddModelError("", ex.Message); }
            catch (Exception ex)
            { _logger.LogError(ex, "Error al guardar producto"); ModelState.AddModelError("", "No se pudo guardar el producto. Verifica los datos."); }
        }
        await _repository.CargarOpcionesAsync(m);
        return View(m);
    }
    [HttpGet]
    public async Task<IActionResult> Ficha(int id, int? campo)
    {
        var producto = await _repository.ObtenerAsync(id);
        if (producto == null || (producto.ModalidadVenta != "COTIZACION" && producto.MetodoConfiguracion != "ADICIONALES")) return NotFound();
        var lista = await _caracteristicas.ListarAsync(id);
        var m = campo.HasValue ? lista.FirstOrDefault(c => c.IdCaracteristica == campo.Value) : new CaracteristicaEditarViewModel { IdProducto = id };
        if (m == null) return NotFound();
        m.NombreProducto = producto.Nombre;
        if (campo.HasValue)
        {
            m = new CaracteristicaEditarViewModel
            {
                IdProducto = m.IdProducto, IdCaracteristica = m.IdCaracteristica, Nombre = m.Nombre,
                TipoDato = m.TipoDato, UnidadMedida = m.UnidadMedida, Opciones = m.Opciones,
                Obligatorio = m.Obligatorio, Orden = m.Orden, Activo = m.Activo, NombreProducto = producto.Nombre
            };
        }
        else if (lista.Count > 0)
        {
            var maxOrden = lista.Max(c => c.Orden);
            m.Orden = maxOrden < int.MaxValue ? maxOrden + 1 : maxOrden;
        }
        m.EsConfigurable = producto.MetodoConfiguracion == "ADICIONALES";
        if (m.EsConfigurable) { m.TipoDato = "LISTA"; m.Obligatorio = true; }
        m.Caracteristicas = lista;
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarCaracteristica(CaracteristicaEditarViewModel m)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario) || idUsuario <= 0)
            return Forbid();
        var producto = await _repository.ObtenerAsync(m.IdProducto);
        if (producto == null || (producto.ModalidadVenta != "COTIZACION" && producto.MetodoConfiguracion != "ADICIONALES")) return NotFound();
        m.EsConfigurable = producto.MetodoConfiguracion == "ADICIONALES";
        if (m.EsConfigurable)
        {
            m.TipoDato = "LISTA"; m.Obligatorio = true; m.Opciones = null;
            ModelState.Remove(nameof(m.TipoDato)); ModelState.Remove(nameof(m.Obligatorio)); ModelState.Remove(nameof(m.Opciones));
        }
        else if (m.TipoDato == "LISTA")
        {
            var valores = (m.Opciones ?? "").Split(',').Select(v => v.Trim()).ToArray();
            if (valores.Any(string.IsNullOrWhiteSpace) || valores.Distinct(StringComparer.OrdinalIgnoreCase).Count() != valores.Length)
                ModelState.AddModelError(nameof(m.Opciones), "Ingresa opciones no vacías ni repetidas, separadas por comas.");
        }
        if (ModelState.IsValid)
        {
            try
            {
                await _caracteristicas.GuardarAsync(m, idUsuario);
                TempData["Mensaje"] = "Característica guardada correctamente.";
                return RedirectToAction(nameof(Ficha), new { id = m.IdProducto });
            }
            catch (SqlException ex) when (ex.Number is >= 50120 and <= 50125 or 50132)
            { ModelState.AddModelError("", ex.Message); }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            { ModelState.AddModelError(nameof(m.Nombre), "Ya existe una característica activa con ese nombre."); }
            catch (Exception ex)
            { _logger.LogError(ex, "Error al guardar característica de producto {IdProducto}", m.IdProducto); ModelState.AddModelError("", "No se pudo guardar la característica."); }
        }
        m.NombreProducto = producto.Nombre;
        m.Caracteristicas = await _caracteristicas.ListarAsync(m.IdProducto);
        return View("Ficha", m);
    }
}
