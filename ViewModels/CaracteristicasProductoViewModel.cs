using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RGMotors.ViewModels;

public class CaracteristicaEditarViewModel : IValidatableObject
{
    [Range(1, int.MaxValue)] public int IdProducto { get; set; }
    [Range(1, int.MaxValue)] public int? IdCaracteristica { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    [Required] public string TipoDato { get; set; } = "TEXTO";
    [StringLength(30)] public string? UnidadMedida { get; set; }
    [StringLength(1000)] public string? Opciones { get; set; }
    public bool Obligatorio { get; set; }
    [Range(1, int.MaxValue)] public int Orden { get; set; } = 1;
    public bool Activo { get; set; } = true;
    [BindNever, ValidateNever] public bool EsConfigurable { get; set; }
    [BindNever, ValidateNever] public string NombreProducto { get; set; } = "";
    [BindNever, ValidateNever] public List<CaracteristicaEditarViewModel> Caracteristicas { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoDato is not ("TEXTO" or "NUMERO" or "LISTA"))
            yield return new ValidationResult("Selecciona un tipo de dato válido.", new[] { nameof(TipoDato) });
    }
}
