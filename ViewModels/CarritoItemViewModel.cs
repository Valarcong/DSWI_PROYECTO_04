namespace RGMotors.ViewModels
{
    public class CarritoItemViewModel
    {
        public string IdItem { get; set; } = "";

        public int IdProducto { get; set; }

        public int? IdBrida { get; set; }

        public string Nombre { get; set; } = "";

        public string? ImagenUrl { get; set; }

        public string? CodigoMaterial { get; set; }

        public decimal? Hp { get; set; }

        public int? Polos { get; set; }

        public string? Frame { get; set; }

        public string? TipoBrida { get; set; }

        public string? Rodamiento { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioMotor { get; set; }

        public decimal PrecioBrida { get; set; }

        public string ModalidadEntrega { get; set; } = "RECOJO";

        public decimal TarifaEnvio { get; set; }

        public int DiasPreparacion { get; set; }

        public decimal PrecioUnitario =>
            PrecioMotor + PrecioBrida;

        public decimal Subtotal =>
            PrecioUnitario * Cantidad;

        public decimal CostoEnvio =>
            ModalidadEntrega == "ENVIO"
                ? TarifaEnvio * Cantidad
                : 0;

        public decimal Total =>
            Subtotal + CostoEnvio;
    }
}