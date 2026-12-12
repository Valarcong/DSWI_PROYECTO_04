using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class DetallePedido
{
    public int IdDetalle { get; set; }

    public int IdPedido { get; set; }

    public int Linea { get; set; }

    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string CodigoProducto { get; set; } = null!;

    public decimal? Hp { get; set; }

    public int? Polos { get; set; }

    public string? Frame { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioBase { get; set; }

    public string MonedaBase { get; set; } = null!;

    public decimal PrecioUnitarioPen { get; set; }

    public decimal? ImportePen { get; set; }

    public virtual DetallePedidoComponente? DetallePedidoComponente { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
