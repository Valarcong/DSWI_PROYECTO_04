namespace RGMotors.ViewModels;

public class ReportesAdminViewModel
{
    public const int TamanoPagina = 20;
    public string Tipo { get; set; } = "pedidos";
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public string Estado { get; set; } = "";
    public int? IdCategoria { get; set; }
    public int? StockMaximo { get; set; }
    public string Busqueda { get; set; } = "";
    public int Pagina { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina));
    public decimal TotalVentas { get; set; }
    public List<ReportePedidoFila> Pedidos { get; set; } = new();
    public List<ReporteInventarioFila> Inventario { get; set; } = new();
    public List<ReporteCategoria> Categorias { get; set; } = new();
}

public record ReportePedidoFila(int Id, DateTime Fecha, string Comprador, string Estado,
    decimal Subtotal, decimal Envio, decimal Total);
public record ReporteInventarioFila(int Id, string Codigo, string Nombre, string Categoria,
    string Modalidad, int Stock, bool Activo);
public record ReporteCategoria(int Id, string Nombre);
