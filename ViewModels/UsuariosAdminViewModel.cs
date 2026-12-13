using System.ComponentModel.DataAnnotations;

namespace RGMotors.ViewModels;

public class UsuarioAdminItem
{
    public int IdUsuario { get; set; }
    public string Nombres { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public class UsuariosAdminViewModel
{
    public const int TamanoPagina = 20;
    public string Buscar { get; set; } = "";
    public string Rol { get; set; } = "";
    public string Estado { get; set; } = "";
    public int Pagina { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling((double)TotalRegistros / TamanoPagina));
    public List<UsuarioAdminItem> Registros { get; set; } = new();
}

public class UsuarioAdminEditarViewModel
{
    public int IdUsuario { get; set; }
    [Required(ErrorMessage = "Ingresa los nombres.")]
    [StringLength(150)]
    public string Nombres { get; set; } = "";
    [Required(ErrorMessage = "Ingresa el correo.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
    [StringLength(254)]
    public string Correo { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un rol.")]
    public int IdRol { get; set; }
    public bool Activo { get; set; } = true;
    [StringLength(128, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres.")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password)]
    public string? ConfirmarPassword { get; set; }
}
