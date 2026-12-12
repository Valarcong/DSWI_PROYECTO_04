using RGMotors.Models;

namespace RGMotors.ViewModels;

public class InventarioAdminViewModel
{
    public const int TamanoPagina = 20;
    public const int UmbralStockBajo = 3;
    public string Buscar { get; set; } = "";
    public string Tipo { get; set; } = "";
    public string Estado { get; set; } = "ACTIVO";
    public string Existencia { get; set; } = "";
    public int Activos { get; set; }
    public int StockBajo { get; set; }
    public int SinStock { get; set; }
    public int TotalRegistros { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina));
    public List<Producto> Productos { get; set; } = new();
}

public class MovimientosAdminViewModel
{
    public int? IdProducto { get; set; }
    public string? NombreProducto { get; set; }
    public string Buscar { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int TotalRegistros { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)InventarioAdminViewModel.TamanoPagina));
    public List<MovimientosInventario> Movimientos { get; set; } = new();
}
