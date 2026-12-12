using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string NombreComprador { get; set; } = null!;

    public string? Documento { get; set; }

    public string Correo { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public decimal TipoCambio { get; set; }

    public decimal MargenComercial { get; set; }

    public decimal Igv { get; set; }

    public decimal SubtotalPen { get; set; }

    public decimal EnvioPen { get; set; }

    public decimal? TotalPen { get; set; }

    public int DiasPreparacion { get; set; }

    public bool RevisionTecnica { get; set; }

    public string? Observaciones { get; set; }

    public int? IdUsuarioConfirmacion { get; set; }

    public DateTime? FechaConfirmacion { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Entrega? Entrega { get; set; }

    public virtual Usuario? IdUsuarioConfirmacionNavigation { get; set; }

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual Pago? Pago { get; set; }
}
