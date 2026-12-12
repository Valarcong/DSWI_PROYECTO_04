using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class MovimientosInventario
{
    public int IdMovimiento { get; set; }

    public int IdProducto { get; set; }

    public int? IdPedido { get; set; }

    public int IdUsuario { get; set; }

    public string Tipo { get; set; } = null!;

    public int Cantidad { get; set; }

    public int StockAnterior { get; set; }

    public int StockNuevo { get; set; }

    public string Motivo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public virtual Pedido? IdPedidoNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
