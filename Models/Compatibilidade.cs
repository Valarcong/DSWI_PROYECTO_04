using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Compatibilidade
{
    public int IdMotor { get; set; }

    public int IdBrida { get; set; }

    public bool Activo { get; set; }

    public string ReferenciaTecnica { get; set; } = null!;

    public virtual Brida IdBridaNavigation { get; set; } = null!;

    public virtual Motore IdMotorNavigation { get; set; } = null!;
}
