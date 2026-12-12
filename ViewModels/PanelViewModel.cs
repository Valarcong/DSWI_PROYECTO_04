namespace RGMotors.ViewModels;

public class PanelViewModel
{
    public int PedidosPendientes { get; set; }
    public int PagosPendientes { get; set; }
    public int PedidosConfirmados { get; set; }
    public int ProductosStockBajo { get; set; }
    public List<PedidoResumenViewModel> UltimosPedidos { get; set; } = new();
}

public class PedidoResumenViewModel
{
    public int IdPedido { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string NombreComprador { get; set; } = string.Empty;
    public decimal? TotalPen { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? EstadoPago { get; set; }
}
