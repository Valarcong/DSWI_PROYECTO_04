using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Entrega
{
    public int IdPedido { get; set; }

    public string Modalidad { get; set; } = null!;

    public string? Direccion { get; set; }

    public decimal TarifaPen { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;
}
