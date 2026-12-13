using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RGMotors.ViewModels;

public class OpcionEditarViewModel
{
    [Range(1, int.MaxValue)] public int IdCaracteristica { get; set; }
    [Range(1, int.MaxValue)] public int? IdOpcion { get; set; }
    [Required, StringLength(120)] public string Valor { get; set; } = "";
    [BindRequired, Range(typeof(decimal), "0", "99999999999.99")] public decimal PrecioAdicional { get; set; }
    public bool EsPredeterminado { get; set; }
    [Range(1, int.MaxValue)] public int Orden { get; set; } = 1;
    public bool Activo { get; set; } = true;
}
public class OpcionesAdminViewModel
{
    public int? IdProducto { get; set; }
    public int? IdCaracteristica { get; set; }
    public string NombreProducto { get; set; } = "";
    public string Moneda { get; set; } = "";
    public decimal PrecioBase { get; set; }
    public bool CampoActivo { get; set; }
    public List<SelectListItem> Productos { get; set; } = new();
    public List<CaracteristicaEditarViewModel> Caracteristicas { get; set; } = new();
    public List<OpcionEditarViewModel> Opciones { get; set; } = new();
    public OpcionEditarViewModel Edicion { get; set; } = new();
}
