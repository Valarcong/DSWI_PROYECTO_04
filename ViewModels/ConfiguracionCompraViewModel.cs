namespace RGMotors.ViewModels
{
    public class ConfiguracionCompraViewModel
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = "";
        public decimal? HP { get; set; }
        public int? Polos { get; set; }
        public string? Frame { get; set; }
        public int? IdBrida { get; set; }
        public string? NombreBrida { get; set; }
        public decimal PrecioMotorOValvulaPEN { get; set; }
        public decimal PrecioBridaPEN { get; set; }
        public decimal PrecioUnitarioPEN { get; set; }
        public decimal ImportePEN { get; set; }
        public int DiasPreparacionMax { get; set; }
        public bool StockSuficiente { get; set; }
        public bool? PermiteEnvio { get; set; }
        public decimal? TarifaEnvioPEN { get; set; }
    }
}