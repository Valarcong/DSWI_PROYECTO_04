using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RGMotors.ViewModels
{
    public class FinalizarCompraViewModel
    {
        [Required]
        [StringLength(150)]
        public string NombreComprador { get; set; } = "";

        [StringLength(20)]
        public string? Documento { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Correo { get; set; } = "";

        [Required]
        [StringLength(30)]
        public string Telefono { get; set; } = "";

        [StringLength(500)]
        public string? Direccion { get; set; }

        [Required]
        [RegularExpression("TRANSFERENCIA|YAPE")]
        public string MedioPago { get; set; } = "TRANSFERENCIA";

        [StringLength(100)]
        public string? NumeroOperacion { get; set; }

        [Required]
        public IFormFile? Comprobante { get; set; }

        [BindNever]
        [ValidateNever]
        public List<CarritoItemViewModel> Items { get; set; } = new();

        public string Modalidad =>
            Items.FirstOrDefault()?.ModalidadEntrega ?? "RECOJO";

        public decimal Subtotal => Items.Sum(p => p.Subtotal);

        public decimal Envio => Items.Sum(p => p.CostoEnvio);

        public decimal Total => Items.Sum(p => p.Total);
    }
}