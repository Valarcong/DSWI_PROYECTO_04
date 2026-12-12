namespace RGMotors.ViewModels;

public static class EstadosPedido
{
    public static string Pedido(string? estado) => estado switch
    {
        "PENDIENTE" => "Pendiente",
        "CONFIRMADO" => "Confirmado",
        "PREPARACION" => "En preparación",
        "LISTO" => "Pendiente de entrega",
        "ENTREGADO" => "Entregado",
        "RECHAZADO" => "Rechazado",
        _ => estado ?? "—"
    };

    public static string Pago(string? estado) => estado switch
    {
        "PENDIENTE" => "Pendiente",
        "VALIDADO" => "Pagado",
        "RECHAZADO" => "Rechazado",
        _ => estado ?? "Sin pago"
    };
}
