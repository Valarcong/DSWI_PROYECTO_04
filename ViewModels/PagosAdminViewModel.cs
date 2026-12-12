using RGMotors.Models;

namespace RGMotors.ViewModels;

public class PagosAdminViewModel
{
    public string Buscar { get; set; } = "";
    public string Estado { get; set; } = "";
    public string Medio { get; set; } = "";
    public int Pagina { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public int TotalPaginas => Math.Max(1, (int)Math.Ceiling(TotalRegistros / 20m));
    public int Pendientes { get; set; }
    public int Validados { get; set; }
    public int Rechazados { get; set; }
    public List<Pago> Pagos { get; set; } = new();
}
