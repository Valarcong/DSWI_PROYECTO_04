using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Controllers;

[Authorize(Roles = "Administrador,Ventas")]
public class OpcionesAdminController : Controller
{
    private readonly OpcionesAdminRepository _opciones;
    private readonly ProductosAdminRepository _productos;
    private readonly CaracteristicasProductoRepository _caracteristicas;
    private readonly ILogger<OpcionesAdminController> _logger;
    public OpcionesAdminController(OpcionesAdminRepository opciones, ProductosAdminRepository productos, CaracteristicasProductoRepository caracteristicas, ILogger<OpcionesAdminController> logger)
    { _opciones=opciones; _productos=productos; _caracteristicas=caracteristicas; _logger=logger; }

    private bool Usuario(out int id) => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out id) && id>0;
    private static bool PrecioValido(decimal precio) => precio >= 0 && precio <= 99999999999.99m && decimal.Round(precio,2)==precio;
    [HttpGet]
    public async Task<IActionResult> Index(int? id, int? campo, int? opcion)
    {
        var m = new OpcionesAdminViewModel { Productos=await _opciones.ProductosAsync(), IdProducto=id, IdCaracteristica=campo };
        if (!id.HasValue) { m.IdCaracteristica=null; return View(m); }
        var p=await _productos.ObtenerAsync(id.Value);
        if(p==null || p.MetodoConfiguracion!="ADICIONALES") return NotFound();
        m.NombreProducto=p.Nombre; m.Moneda=p.MonedaBase; m.PrecioBase=p.PrecioBase;
        m.Caracteristicas=await _caracteristicas.ListarAsync(id.Value);
        if(!campo.HasValue) return View(m);
        var c=m.Caracteristicas.FirstOrDefault(x=>x.IdCaracteristica==campo.Value);
        if(c==null) return NotFound();
        m.CampoActivo=c.Activo;
        m.Opciones=await _opciones.ListarAsync(campo.Value);
        if(opcion.HasValue)
        {
            var o=m.Opciones.FirstOrDefault(x=>x.IdOpcion==opcion.Value);
            if(o==null) return NotFound();
            if(!User.IsInRole("Administrador") && (!c.Activo || !o.Activo || o.EsPredeterminado)) return Forbid();
            m.Edicion=o;
        }
        else m.Edicion=new OpcionEditarViewModel { IdCaracteristica=campo.Value, Orden=m.Opciones.Count==0?1:(int)Math.Min(int.MaxValue,(long)m.Opciones.Max(x=>x.Orden)+1), EsPredeterminado=!m.Opciones.Any(x=>x.EsPredeterminado) };
        return View(m);
    }
    [HttpPost, Authorize(Roles="Administrador"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(int id, OpcionEditarViewModel m)
    {
        if(!Usuario(out var usuario)) return Forbid();
        var p=await _productos.ObtenerAsync(id);
        if(p==null || p.MetodoConfiguracion!="ADICIONALES" || !(await _caracteristicas.ListarAsync(id)).Any(c=>c.IdCaracteristica==m.IdCaracteristica)) return NotFound();
        if(!PrecioValido(m.PrecioAdicional))
            TempData["Error"]="El precio adicional debe ser positivo o cero y tener como máximo dos decimales.";
        else if(!ModelState.IsValid || (m.EsPredeterminado && (!m.Activo || m.PrecioAdicional!=0)))
            TempData["Error"]="Revisa los datos: la opción base debe estar activa y tener recargo cero.";
        else try { await _opciones.GuardarAsync(m,usuario); TempData["Mensaje"]="Opción guardada."; }
        catch(SqlException ex) when(ex.Number is 2601 or 2627) { TempData["Error"]="Ya existe una opción activa con ese valor."; }
        catch(SqlException ex) when(ex.Number is 50120 or 50136 or 50137 or 50138) { TempData["Error"]=ex.Message; }
        catch(Exception ex) { _logger.LogError(ex,"Error al guardar opción"); TempData["Error"]="No se pudo guardar la opción."; }
        return RedirectToAction(nameof(Index),new {id,campo=m.IdCaracteristica,opcion=TempData.ContainsKey("Error")?m.IdOpcion:null});
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Precio(int id,int campo,int opcion,decimal? precio)
    {
        if(!Usuario(out var usuario)) return Forbid();
        var p=await _productos.ObtenerAsync(id);
        if(p==null || p.MetodoConfiguracion!="ADICIONALES" || !(await _caracteristicas.ListarAsync(id)).Any(c=>c.IdCaracteristica==campo && c.Activo) || !(await _opciones.ListarAsync(campo)).Any(o=>o.IdOpcion==opcion && o.Activo && !o.EsPredeterminado)) return NotFound();
        if(!ModelState.IsValid || !precio.HasValue || !PrecioValido(precio.Value)) TempData["Error"]="El precio adicional debe ser positivo o cero y tener como máximo dos decimales.";
        else try { await _opciones.ActualizarPrecioAsync(opcion,precio.Value,usuario); TempData["Mensaje"]="Precio actualizado."; }
        catch(SqlException ex) when(ex.Number is 50120 or 50136 or 50138) { TempData["Error"]=ex.Message; }
        catch(Exception ex) { _logger.LogError(ex,"Error al actualizar precio"); TempData["Error"]="No se pudo actualizar el precio."; }
        return RedirectToAction(nameof(Index),new {id,campo,opcion=TempData.ContainsKey("Error")?(int?)opcion:null});
    }
}
