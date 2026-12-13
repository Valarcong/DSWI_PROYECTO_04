namespace RGMotors.ViewModels;

public class CotizacionAdminItem
{
    public int Id { get; set; }
    public string Producto { get; set; } = "";
    public string Comprador { get; set; } = "";
    public string Correo { get; set; } = "";
    public int Cantidad { get; set; }
    public string Estado { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
}

public class CotizacionesAdminViewModel
{
    public string Buscar { get; set; } = "";
    public string Estado { get; set; } = "";
    public int Pendientes { get; set; }
    public int Atendidas { get; set; }
    public int Cerradas { get; set; }
    public int TotalRegistros { get; set; }
    public int Pagina { get; set; } = 1;
    public const int TamanoPagina = 20;
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina));
    public List<CotizacionAdminItem> Registros { get; set; } = new();
}

public class CotizacionAdminDetalle : CotizacionAdminItem
{
    public string Telefono { get; set; } = "";
    public string Requerimiento { get; set; } = "";
    public string? AdjuntoRuta { get; set; }
    public string? Respuesta { get; set; }
    public string? UsuarioAtencion { get; set; }
    public DateTime? FechaAtencion { get; set; }
    public List<CotizacionAdminCampo> Campos { get; set; } = new();
}

public class CotizacionAdminCampo
{
    public string Nombre { get; set; } = "";
    public string? Unidad { get; set; }
    public string? Valor { get; set; }
}
