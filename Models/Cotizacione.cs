using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class Cotizacione
{
    public int IdCotizacion { get; set; }

    public int? IdProducto { get; set; }

    public string NombreComprador { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Requerimiento { get; set; } = null!;

    public string? AdjuntoRuta { get; set; }

    public string Estado { get; set; } = null!;

    public string? Respuesta { get; set; }

    public int? IdUsuarioAtencion { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime? FechaAtencion { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Usuario? IdUsuarioAtencionNavigation { get; set; }
}
