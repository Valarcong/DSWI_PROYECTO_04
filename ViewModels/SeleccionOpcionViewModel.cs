namespace RGMotors.ViewModels;

public class SeleccionOpcionViewModel
{
    public int IdOpcion { get; set; }
    public string Nombre { get; set; } = "";
    public string? Unidad { get; set; }
    public string Valor { get; set; } = "";
    public decimal Recargo { get; set; }
    public bool EsBase { get; set; }
}

public class CaracteristicaPedidoViewModel
{
    public int IdDetalle { get; set; }
    public string Nombre { get; set; } = "";
    public string? Unidad { get; set; }
    public string Valor { get; set; } = "";
    public decimal Recargo { get; set; }
    public string Moneda { get; set; } = "";
}
