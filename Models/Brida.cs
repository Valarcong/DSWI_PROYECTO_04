using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Brida
{
    public int IdProducto { get; set; }

    public string TipoBrida { get; set; } = null!;

    public int IdFrame { get; set; }

    public string Rodamiento { get; set; } = null!;

    public virtual ICollection<Compatibilidade> Compatibilidades { get; set; } = new List<Compatibilidade>();

    public virtual ICollection<DetallePedidoComponente> DetallePedidoComponentes { get; set; } = new List<DetallePedidoComponente>();

    public virtual Frame IdFrameNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
