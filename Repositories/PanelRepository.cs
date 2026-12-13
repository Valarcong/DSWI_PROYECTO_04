using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class PanelRepository
{
    private readonly AppDbContext _context;

    public PanelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PanelViewModel> ObtenerResumenAsync()
    {
        var model = new PanelViewModel();

        model.PedidosPendientes = await _context.Pedidos
            .CountAsync(p => p.Estado == "PENDIENTE");

        model.PagosPendientes = await _context.Pagos
            .CountAsync(p => p.Estado == "PENDIENTE" &&
                p.IdPedidoNavigation.Estado == "PENDIENTE");

        model.PedidosConfirmados = await _context.Pedidos
            .CountAsync(p => p.FechaConfirmacion != null &&
                (p.Estado == "CONFIRMADO" || p.Estado == "PREPARACION" ||
                 p.Estado == "LISTO" || p.Estado == "ENTREGADO"));

        model.ProductosStockBajo = await _context.Productos
            .CountAsync(p => p.Activo && p.ModalidadVenta != "COTIZACION" && p.Stock <= 3);

        model.UltimosPedidos = await _context.Pedidos
            .AsNoTracking()
            .OrderByDescending(p => p.FechaRegistro)
            .ThenByDescending(p => p.IdPedido)
            .Take(5)
            .Select(p => new PedidoResumenViewModel
            {
                IdPedido = p.IdPedido,
                FechaRegistro = p.FechaRegistro,
                NombreComprador = p.NombreComprador,
                TotalPen = p.TotalPen,
                Estado = p.Estado,
                EstadoPago = p.Pago == null ? null : p.Pago.Estado
            })
            .ToListAsync();

        return model;
    }
}
