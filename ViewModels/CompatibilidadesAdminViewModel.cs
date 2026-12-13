using System.ComponentModel.DataAnnotations;

namespace RGMotors.ViewModels;

public class MotorCompatibilidadItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Codigo { get; set; } = "";
    public string Frame { get; set; } = "";
    public bool Activo { get; set; }
}

public class BridaCompatibilidadItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Codigo { get; set; } = "";
    public string Frame { get; set; } = "";
    public string Tipo { get; set; } = "";
    public string Rodamiento { get; set; } = "";
    public bool Activo { get; set; }
    public bool MismoFrame { get; set; }
    public bool Asociada { get; set; }
    public bool CompatibilidadActiva { get; set; }
    public string ReferenciaTecnica { get; set; } = "";
}

public class CompatibilidadesAdminViewModel
{
    public List<MotorCompatibilidadItem> Motores { get; set; } = new();
    public List<BridaCompatibilidadItem> Bridas { get; set; } = new();
    public int? IdMotor { get; set; }
    public MotorCompatibilidadItem? Motor => Motores.FirstOrDefault(m => m.Id == IdMotor);
    public CompatibilidadEditarViewModel Edicion { get; set; } = new();
}

public class CompatibilidadEditarViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un motor.")]
    public int IdMotor { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una brida.")]
    public int IdBrida { get; set; }
    [Required(ErrorMessage = "Ingresa la referencia técnica.")]
    [StringLength(500)]
    public string ReferenciaTecnica { get; set; } = "";
    public bool Activo { get; set; }
}
