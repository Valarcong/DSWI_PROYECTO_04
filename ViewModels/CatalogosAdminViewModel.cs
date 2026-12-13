using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RGMotors.ViewModels;

public class CatalogoAdminItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; }
    public int ProductosActivos { get; set; }
    public int? TamanoNominal { get; set; }
}

public class CatalogosAdminViewModel
{
    public string Tipo { get; set; } = "categorias";
    public string Buscar { get; set; } = "";
    public string Estado { get; set; } = "";
    public int Pagina { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public const int TamanoPagina = 20;
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina));
    public List<CatalogoAdminItem> Registros { get; set; } = new();
}

public class CatalogoAdminEditarViewModel
{
    [Required] public string Tipo { get; set; } = "categorias";
    public int? Id { get; set; }
    [Required(ErrorMessage = "Ingresa un nombre."), StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Nombre { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "El tamaño nominal debe ser mayor que cero.")]
    public int? TamanoNominal { get; set; }
    public bool Activo { get; set; } = true;
    [BindNever, ValidateNever] public int ProductosActivos { get; set; }
}
