using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Motore
{
    public int IdProducto { get; set; }

    public string Linea { get; set; } = null!;

    public decimal Hp { get; set; }

    public int Polos { get; set; }

    public int IdFrame { get; set; }

    public virtual ICollection<Compatibilidade> Compatibilidades { get; set; } = new List<Compatibilidade>();

    public virtual Frame IdFrameNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
