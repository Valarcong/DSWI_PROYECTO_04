using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Frame
{
    public int IdFrame { get; set; }

    public string Codigo { get; set; } = null!;

    public int TamanoNominal { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Brida> Brida { get; set; } = new List<Brida>();

    public virtual ICollection<Motore> Motores { get; set; } = new List<Motore>();

    public virtual TarifasEnvio? TarifasEnvio { get; set; }
}
