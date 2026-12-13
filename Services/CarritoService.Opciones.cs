using RGMotors.Repositories;
using RGMotors.ViewModels;

namespace RGMotors.Services;

public partial class CarritoService
{
    public async Task AgregarOpcionesAsync(ISession session, int idProducto, int[] opciones,
        int cantidad, decimal precioMostrado, ConfiguradorOpcionesRepository repositorio)
    {
        if (cantidad < 1 || cantidad > 100000)
            throw new InvalidOperationException("Cantidad inválida.");
        var modelo = await repositorio.ObtenerAsync(idProducto)
            ?? throw new InvalidOperationException("Producto no disponible.");
        var seleccion = modelo.Seleccionar(opciones);
        var precio = modelo.EnSoles(modelo.PrecioBase + seleccion.Sum(o => o.Recargo));
        if (precio != precioMostrado)
            throw new InvalidOperationException("El precio cambió. Vuelve a configurar el producto.");
        var carrito = Obtener(session);
        if (carrito.Any(i => i.ModalidadEntrega != "RECOJO"))
            throw new InvalidOperationException("Todos los productos deben tener la misma modalidad de entrega.");
        var ids = seleccion.Select(o => o.IdOpcion).OrderBy(id => id).ToArray();
        var existente = carrito.FirstOrDefault(i => i.IdProducto == idProducto && !i.IdBrida.HasValue &&
            i.Opciones.Select(o => o.IdOpcion).OrderBy(id => id).SequenceEqual(ids));
        var necesarias = carrito.Where(i => i.IdProducto == idProducto).Sum(i => (long)i.Cantidad) + cantidad;
        if (necesarias > modelo.Stock)
            throw new InvalidOperationException("Stock insuficiente del equipo base considerando todas las configuraciones del carrito.");
        if (existente != null && (existente.PrecioUnitario != precio || seleccion.Any(o =>
            !existente.Opciones.Any(e => e.IdOpcion == o.IdOpcion && e.Nombre == o.Nombre &&
                e.Unidad == o.Unidad && e.Valor == o.Valor && e.Recargo == o.Recargo))))
            throw new InvalidOperationException("La configuración anterior cambió. Elimina esa línea y agrégala nuevamente.");
        var nuevo = new CarritoItemViewModel
        {
            IdItem = existente?.IdItem ?? Guid.NewGuid().ToString(), IdProducto = idProducto,
            Nombre = modelo.Nombre, CodigoMaterial = modelo.Codigo, ImagenUrl = modelo.ImagenUrl,
            Cantidad = cantidad + (existente?.Cantidad ?? 0), PrecioMotor = precio,
            PrecioBrida = 0m, ModalidadEntrega = "RECOJO", TarifaEnvio = 0m,
            DiasPreparacion = modelo.Preparacion(seleccion), Opciones = seleccion
        };
        if (existente != null) carrito.Remove(existente);
        carrito.Add(nuevo);
        Guardar(session, carrito);
    }
}
