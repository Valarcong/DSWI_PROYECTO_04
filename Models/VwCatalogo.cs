using System;
using System.Collections.Generic;

namespace RGMotors.Models;

public partial class VwCatalogo
{
    public int IdProducto { get; set; }

    public string Codigo { get; set; } = null!;

    public string? CodigoMaterial { get; set; }

    public string Tipo { get; set; } = null!;

    public string ModalidadVenta { get; set; } = null!;

    public string MetodoConfiguracion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? ImagenUrl { get; set; }

    public int IdCategoria { get; set; }

    public string Categoria { get; set; } = null!;

    public int IdMarca { get; set; }

    public string Marca { get; set; } = null!;

    public decimal PrecioBase { get; set; }

    public string MonedaBase { get; set; } = null!;

    public int Stock { get; set; }

    public bool Activo { get; set; }

    public decimal? PrecioVentaPen { get; set; }

    public decimal? Hp { get; set; }

    public int? Polos { get; set; }

    public string? Frame { get; set; }

    public string? TipoBrida { get; set; }

    public string? Rodamiento { get; set; }

    public int DiasPreparacionEstandar { get; set; }

    public int DiasAdicionalesPersonalizacion { get; set; }

    public bool? PermiteEnvio { get; set; }

    public decimal? TarifaEnvioPen { get; set; }
}
