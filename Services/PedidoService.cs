using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Services
{
    public class PedidoService
    {
        private readonly PedidoRepository _repository;

        public PedidoService(PedidoRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> RegistrarAsync(
            FinalizarCompraViewModel modelo,
            string rutaComprobante)
        {
            if (modelo.Items.Count == 0)
                throw new InvalidOperationException(
                    "El carrito está vacío.");

            if (modelo.Items.Any(p =>
                p.ModalidadEntrega != modelo.Modalidad))
                throw new InvalidOperationException(
                    "Las modalidades de entrega no coinciden.");

            return await _repository.RegistrarAsync(
                modelo,
                rutaComprobante);
        }
    }
}