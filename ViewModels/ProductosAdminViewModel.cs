using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using RGMotors.Models;

namespace RGMotors.ViewModels;

public class ProductosAdminViewModel
{
    public string Buscar { get; set; } = "";
    public string Tipo { get; set; } = "";
    public string Estado { get; set; } = "";
    public string Modalidad { get; set; } = "";
    public int Pagina { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public const int TamanoPagina = 20;
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina));
    public List<Producto> Productos { get; set; } = new();
}

public class ProductoEditarViewModel : IValidatableObject
{
    public int? IdProducto { get; set; }
    [Required, StringLength(60)] public string Codigo { get; set; } = "";
    [StringLength(40)] public string? CodigoMaterial { get; set; }
    [Range(1, int.MaxValue)] public int IdCategoria { get; set; }
    [Range(1, int.MaxValue)] public int IdMarca { get; set; }
    [Required] public string Tipo { get; set; } = "MOTOR";
    [Required] public string ModalidadVenta { get; set; } = "CONFIGURABLE";
    [Required] public string MetodoConfiguracion { get; set; } = "VARIANTES";
    [Required, StringLength(200)] public string Nombre { get; set; } = "";
    [StringLength(1000)] public string? Descripcion { get; set; }
    [StringLength(500)] public string? ImagenUrl { get; set; }
    [Range(typeof(decimal), "0", "99999999999.99999999")]
    public decimal? PrecioBase { get; set; }
    [Required] public string MonedaBase { get; set; } = "USD";
    public bool Activo { get; set; } = true;
    public decimal? Hp { get; set; }
    public int? Polos { get; set; }
    public int? IdFrame { get; set; }
    public string? TipoBrida { get; set; }
    [StringLength(40)] public string? Rodamiento { get; set; }
    [BindNever, ValidateNever] public int Stock { get; set; }
    [BindNever, ValidateNever] public List<SelectListItem> Categorias { get; set; } = new();
    [BindNever, ValidateNever] public List<SelectListItem> Marcas { get; set; } = new();
    [BindNever, ValidateNever] public List<SelectListItem> Frames { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Tipo is not ("MOTOR" or "BRIDA" or "VALVULA" or "GENERAL"))
            yield return new ValidationResult("Selecciona un tipo válido.", new[] { nameof(Tipo) });
        bool modalidadValida = Tipo == "BRIDA" ? ModalidadVenta == "COMPONENTE" : ModalidadVenta is "DIRECTA" or "CONFIGURABLE" or "COTIZACION";
        bool metodoValido = ModalidadVenta == "CONFIGURABLE"
            ? MetodoConfiguracion == "ADICIONALES" || (Tipo == "MOTOR" && MetodoConfiguracion == "VARIANTES")
            : MetodoConfiguracion == "NINGUNO";
        if (!metodoValido)
            yield return new ValidationResult("Selecciona un método de configuración válido.", new[] { nameof(MetodoConfiguracion) });
        if (!modalidadValida)
            yield return new ValidationResult("Modalidad no válida para el tipo técnico.", new[] { nameof(ModalidadVenta) });
        if (ModalidadVenta != "COTIZACION" && !PrecioBase.HasValue)
            yield return new ValidationResult("Ingresa el precio base.", new[] { nameof(PrecioBase) });
        if (MonedaBase is not ("USD" or "PEN"))
            yield return new ValidationResult("Selecciona USD o PEN.", new[] { nameof(MonedaBase) });
        if (PrecioBase.HasValue && decimal.Round(PrecioBase.Value, 8) != PrecioBase.Value)
            yield return new ValidationResult("El precio admite hasta 8 decimales.", new[] { nameof(PrecioBase) });
        if (MetodoConfiguracion == "VARIANTES")
        {
            if (Hp is null or <= 0 or > 999999.999m || (Hp.HasValue && decimal.Round(Hp.Value, 3) != Hp.Value))
                yield return new ValidationResult("Ingresa una potencia válida (hasta 3 decimales).", new[] { nameof(Hp) });
            if (Polos is not (2 or 4))
                yield return new ValidationResult("Selecciona 2 o 4 polos.", new[] { nameof(Polos) });
        }
        if ((MetodoConfiguracion == "VARIANTES" || Tipo == "BRIDA") && (IdFrame is null or <= 0))
            yield return new ValidationResult("Selecciona el Frame.", new[] { nameof(IdFrame) });
        if (Tipo == "BRIDA")
        {
            if (TipoBrida is not ("FF" or "C"))
                yield return new ValidationResult("Selecciona FF o C.", new[] { nameof(TipoBrida) });
            if (string.IsNullOrWhiteSpace(Rodamiento))
                yield return new ValidationResult("Ingresa el rodamiento.", new[] { nameof(Rodamiento) });
        }
        if (!string.IsNullOrWhiteSpace(ImagenUrl) &&
            !(ImagenUrl.StartsWith("~/images/", StringComparison.Ordinal) || ImagenUrl.StartsWith("/images/", StringComparison.Ordinal)) )
            yield return new ValidationResult("Usa una ruta local de wwwroot/images.", new[] { nameof(ImagenUrl) });
    }
}
