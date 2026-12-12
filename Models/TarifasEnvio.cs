using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class TarifasEnvio
{
    public int IdFrame { get; set; }

    public bool PermiteEnvio { get; set; }

    public decimal TarifaPen { get; set; }

    public virtual Frame IdFrameNavigation { get; set; } = null!;
}
