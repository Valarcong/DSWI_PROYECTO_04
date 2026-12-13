
using System.Text.Json;
using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Services
{
    public partial class CarritoService
    {
        private readonly CatalogoRepository _repository;
        private const string Clave = "Carrito";

        public CarritoService(CatalogoRepository repository)
        {
            _repository = repository;
        }

        public List<CarritoItemViewModel> Obtener(ISession session)
        {
            var datos = session.GetString(Clave);

            return datos == null
                ? new List<CarritoItemViewModel>()
                : JsonSerializer.Deserialize<List<CarritoItemViewModel>>(datos)
                    ?? new List<CarritoItemViewModel>();
        }

        private void Guardar(
            ISession session,
            List<CarritoItemViewModel> carrito)
        {
            session.SetString(
                Clave,
                JsonSerializer.Serialize(carrito));
        }

        public async Task AgregarAsync(
            ISession session,
            int idProducto,
            int? idBrida,
            int cantidad,
            string modalidad)
        {
            if (cantidad < 1)
                throw new InvalidOperationException("Cantidad inválida.");

            if (modalidad != "RECOJO" && modalidad != "ENVIO")
                throw new InvalidOperationException("Modalidad inválida.");

            if (idBrida == 0)
                idBrida = null;

            var carrito = Obtener(session);

            if (carrito.Any(p => p.ModalidadEntrega != modalidad))
                throw new InvalidOperationException(
                    "Todos los productos del carrito deben tener la misma modalidad de entrega.");

            var existente = carrito.FirstOrDefault(p =>
                p.IdProducto == idProducto &&
                p.IdBrida == idBrida &&
                p.ModalidadEntrega == modalidad);

            long cantidadTotal = (long)cantidad +
                (existente?.Cantidad ?? 0);

            if (cantidadTotal > int.MaxValue)
                throw new InvalidOperationException("Cantidad inválida.");

            var calculo = await _repository.CalcularAsync(
                idProducto,
                idBrida,
                (int)cantidadTotal);

            if (calculo == null)
                throw new InvalidOperationException(
                    "No se encontró la configuración.");

            if (!calculo.StockSuficiente)
                throw new InvalidOperationException(
                    "Stock insuficiente para esta configuración.");

            if (modalidad == "ENVIO" &&
                (calculo.PermiteEnvio != true ||
                 calculo.TarifaEnvioPEN == null ||
                 calculo.HP >= 100))
            {
                throw new InvalidOperationException(
                    "Este producto solo permite recojo en almacén.");
            }

            var necesarios = new Dictionary<int, long>();

            void Acumular(int id, int unidades)
            {
                necesarios[id] =
                    necesarios.GetValueOrDefault(id) + unidades;
            }

            foreach (var item in carrito)
            {
                Acumular(item.IdProducto, item.Cantidad);

                if (item.IdBrida.HasValue)
                    Acumular(item.IdBrida.Value, item.Cantidad);
            }

            Acumular(idProducto, cantidad);

            if (idBrida.HasValue)
                Acumular(idBrida.Value, cantidad);

            var productos = await _repository.ObtenerPorIdsAsync(
                necesarios.Keys.ToList());

            foreach (var necesario in necesarios)
            {
                var producto = productos.FirstOrDefault(p =>
                    p.IdProducto == necesario.Key);

                if (producto == null ||
                    producto.Stock < necesario.Value)
                {
                    throw new InvalidOperationException(
                        "Stock insuficiente considerando los productos del carrito.");
                }
            }

            var motor = productos.First(p =>
                p.IdProducto == idProducto);

            var brida = productos.FirstOrDefault(p =>
                p.IdProducto == idBrida);

            var nuevo = new CarritoItemViewModel
            {
                IdItem = existente?.IdItem ?? Guid.NewGuid().ToString(),
                IdProducto = idProducto,
                IdBrida = idBrida,
                Nombre = calculo.Nombre,
                ImagenUrl = motor.ImagenUrl,
                CodigoMaterial = motor.CodigoMaterial,
                Hp = calculo.HP,
                Polos = calculo.Polos,
                Frame = calculo.Frame,
                TipoBrida = brida?.TipoBrida,
                Rodamiento = brida?.Rodamiento,
                Cantidad = (int)cantidadTotal,
                PrecioMotor = calculo.PrecioMotorOValvulaPEN,
                PrecioBrida = calculo.PrecioBridaPEN,
                ModalidadEntrega = modalidad,
                TarifaEnvio = calculo.TarifaEnvioPEN ?? 0,
                DiasPreparacion = calculo.DiasPreparacionMax
            };

            if (existente != null)
                carrito.Remove(existente);

            carrito.Add(nuevo);

            Guardar(session, carrito);
        }

        public void Eliminar(ISession session, string idItem)
        {
            var carrito = Obtener(session);

            carrito.RemoveAll(p => p.IdItem == idItem);

            Guardar(session, carrito);
        }

        public void Vaciar(ISession session)
        {
            session.Remove(Clave);
        }
    }
}
