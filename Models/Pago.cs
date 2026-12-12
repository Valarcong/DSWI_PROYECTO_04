using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public int IdPedido { get; set; }

    public string Medio { get; set; } = null!;

    public string ComprobanteRuta { get; set; } = null!;

    public string? NumeroOperacion { get; set; }

    public string Estado { get; set; } = null!;

    public int? IdUsuarioRevision { get; set; }

    public DateTime? FechaRevision { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioRevisionNavigation { get; set; }
}
