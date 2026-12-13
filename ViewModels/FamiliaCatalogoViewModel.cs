namespace RGMotors.ViewModels
{
    public class FamiliaCatalogoViewModel
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string Marca { get; set; } = "";
        public int? Polos { get; set; }
        public decimal? PrecioDesde { get; set; }
        public int CantidadVariantes { get; set; }
        public bool Disponible { get; set; }
        public string? ImagenUrl { get; set; }
        public string ModalidadVenta { get; set; } = "";
        public string MetodoConfiguracion { get; set; } = "";
        public bool EsMotorVariantes => ModalidadVenta == "CONFIGURABLE" && MetodoConfiguracion == "VARIANTES";
    }
}
