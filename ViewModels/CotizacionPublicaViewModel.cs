using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using RGMotors.Models;

namespace RGMotors.ViewModels;

public class CotizacionPublicaViewModel
{
    public int IdProducto { get; set; }
    [Required(ErrorMessage = "Ingrese el nombre o razón social.")]
    [StringLength(150)] public string NombreComprador { get; set; } = "";
    [Required, EmailAddress, StringLength(254)] public string Correo { get; set; } = "";
    [Required, StringLength(30)] public string Telefono { get; set; } = "";
    [Range(1,100000)] public int Cantidad { get; set; } = 1;
    [StringLength(2000)] public string? Requerimiento { get; set; }
    public IFormFile? Adjunto { get; set; }
    public Dictionary<int,string?> Respuestas { get; set; } = new();
    [BindNever, ValidateNever] public VwCatalogo Producto { get; set; } = null!;
    [BindNever, ValidateNever] public List<CaracteristicaEditarViewModel> Campos { get; set; } = new();
}
