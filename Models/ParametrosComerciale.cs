using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class ParametrosComerciale
{
    public int IdParametro { get; set; }

    public decimal TipoCambio { get; set; }

    public decimal MargenComercial { get; set; }

    public decimal Igv { get; set; }

    public int DiasPreparacionEstandar { get; set; }

    public int DiasAdicionalesPersonalizacion { get; set; }

    public DateTime FechaActualizacion { get; set; }
}
