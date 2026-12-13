using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Codigo { get; set; } = null!;

    public string? CodigoMaterial { get; set; }

    public int IdCategoria { get; set; }

    public int IdMarca { get; set; }

    public string Tipo { get; set; } = null!;

    public string ModalidadVenta { get; set; } = null!;

    public string MetodoConfiguracion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? ImagenUrl { get; set; }

    public decimal PrecioBase { get; set; }

    public string MonedaBase { get; set; } = null!;

    public int Stock { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Brida? Brida { get; set; }

    public virtual ICollection<Cotizacione> Cotizaciones { get; set; } = new List<Cotizacione>();

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual Marca IdMarcaNavigation { get; set; } = null!;

    public virtual Motore? Motore { get; set; }

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();
}
