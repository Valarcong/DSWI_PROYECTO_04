using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class DetallePedidoComponente
{
    public int IdDetalle { get; set; }

    public int IdBrida { get; set; }

    public string CodigoBrida { get; set; } = null!;

    public string TipoBrida { get; set; } = null!;

    public string Rodamiento { get; set; } = null!;

    public decimal PrecioBase { get; set; }

    public string MonedaBase { get; set; } = null!;

    public decimal PrecioUnitarioPen { get; set; }

    public virtual Brida IdBridaNavigation { get; set; } = null!;

    public virtual DetallePedido IdDetalleNavigation { get; set; } = null!;
}
