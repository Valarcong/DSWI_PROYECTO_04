using RGMotors.Models;

namespace RGMotors.ViewModels;

public class PedidosAdminViewModel
{
    public List<Pedido> Pedidos { get; set; } = new();
    public string Buscar { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public int Pagina { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / 20.0));
}
