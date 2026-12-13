using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace RGMotors.ViewModels;

public class ParametrosAdminViewModel
{
    [Required, RegularExpression(@"^\d{1,5}([.,]\d{1,4})?$", ErrorMessage = "Ingresa un tipo de cambio con hasta cuatro decimales.")]
    public string TipoCambio { get; set; } = "";
    [Required, RegularExpression(@"^\d{1,3}([.,]\d{1,2})?$", ErrorMessage = "Ingresa un margen con hasta dos decimales.")]
    public string MargenComercial { get; set; } = "";
    [Required, RegularExpression(@"^\d{1,3}([.,]\d{1,2})?$", ErrorMessage = "Ingresa el IGV con hasta dos decimales.")]
    public string IGV { get; set; } = "";
    [Required, Range(0, int.MaxValue)]
    public int? DiasEstandar { get; set; }
    [Required, Range(0, int.MaxValue)]
    public int? DiasAdicionales { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public List<TarifaAdminViewModel> Tarifas { get; set; } = new();
}

public class TarifaAdminViewModel
{
    public int IdFrame { get; set; }
    public string Codigo { get; set; } = "";
    public int TamanoNominal { get; set; }
    public bool Configurada { get; set; }
    public bool PermiteEnvio { get; set; }
    [Required, RegularExpression(@"^\d{1,16}([.,]\d{1,2})?$", ErrorMessage = "Ingresa una tarifa con hasta dos decimales.")]
    public string TarifaPEN { get; set; } = "0.00";
}

public static class DecimalComercial
{
    public static bool TryParse(string? valor, out decimal numero) =>
        decimal.TryParse(valor?.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out numero);
    public static string Formato(decimal numero, int decimales) =>
        numero.ToString("F" + decimales, CultureInfo.InvariantCulture);
}
