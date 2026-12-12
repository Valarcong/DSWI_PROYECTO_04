using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.Models;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class PedidosAdminRepository
{
    private readonly AppDbContext _context;

    public PedidosAdminRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PedidosAdminViewModel> ListarAsync(string? buscar, string? estado, int pagina)
    {
        buscar = buscar?.Trim() ?? "";
        estado = estado?.Trim().ToUpperInvariant() ?? "";
        string[] estados = ["PENDIENTE", "CONFIRMADO", "PREPARACION", "LISTO", "ENTREGADO", "RECHAZADO"];
        if (!estados.Contains(estado)) estado = "";

        var consulta = _context.Pedidos.AsNoTracking().AsQueryable();

        if (estado.Length > 0)
            consulta = consulta.Where(p => p.Estado == estado);

        if (buscar.Length > 0)
        {
            var esNumero = int.TryParse(buscar.TrimStart('#'), out var id);
            consulta = consulta.Where(p => (esNumero && p.IdPedido == id)
                || p.NombreComprador.Contains(buscar) || p.Correo.Contains(buscar)
                || (p.Documento != null && p.Documento.Contains(buscar)));
        }

        var modelo = new PedidosAdminViewModel
        {
            Buscar = buscar,
            Estado = estado,
            TotalRegistros = await consulta.CountAsync()
        };
        modelo.Pagina = Math.Clamp(pagina, 1, modelo.TotalPaginas);
        modelo.Pedidos = await consulta.Include(p => p.Pago).Include(p => p.Entrega)
            .OrderByDescending(p => p.FechaRegistro).ThenByDescending(p => p.IdPedido)
            .Skip((modelo.Pagina - 1) * 20).Take(20).ToListAsync();
        return modelo;
    }

    public Task<Pedido?> ObtenerAsync(int id)
    {
        return _context.Pedidos.AsNoTracking()
            .Include(p => p.Pago).Include(p => p.Entrega)
            .Include(p => p.DetallePedidos).ThenInclude(d => d.DetallePedidoComponente)
            .AsSplitQuery().FirstOrDefaultAsync(p => p.IdPedido == id);
    }

    public Task<string?> ObtenerComprobanteAsync(int id)
    {
        return _context.Pagos.AsNoTracking().Where(p => p.IdPedido == id)
            .Select(p => p.ComprobanteRuta).FirstOrDefaultAsync();
    }
    public Task<int> RevisarAsync(int id, int idUsuario, bool revisionTecnica,
        string estadoPago, string? observaciones)
    {
        return _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_Pedido_Revisar @IdPedido, @IdUsuario, @RevisionTecnica, @EstadoPago, @Observaciones",
            new SqlParameter("@IdPedido", SqlDbType.Int) { Value = id },
            new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario },
            new SqlParameter("@RevisionTecnica", SqlDbType.Bit) { Value = revisionTecnica },
            new SqlParameter("@EstadoPago", SqlDbType.VarChar, 12) { Value = estadoPago },
            new SqlParameter("@Observaciones", SqlDbType.NVarChar, 1000) { Value = (object?)observaciones ?? DBNull.Value });
    }

    public Task<int> ConfirmarAsync(int id, int idUsuario)
    {
        return _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_Pedido_Confirmar @IdPedido, @IdUsuario",
            new SqlParameter("@IdPedido", SqlDbType.Int) { Value = id },
            new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
    }

    public Task<int> CambiarEstadoAsync(int id, int idUsuario, string nuevoEstado)
    {
        return _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_Pedido_CambiarEstado @IdPedido, @NuevoEstado, @IdUsuario",
            new SqlParameter("@IdPedido", SqlDbType.Int) { Value = id },
            new SqlParameter("@NuevoEstado", SqlDbType.VarChar, 15) { Value = nuevoEstado },
            new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
    }

    public Task<int> RechazarAsync(int id, int idUsuario)
    {
        return _context.Database.ExecuteSqlRawAsync(
            """
            SET XACT_ABORT ON;
            BEGIN TRY
                BEGIN TRAN;
                IF NOT EXISTS (SELECT 1 FROM dbo.Pedidos WITH (UPDLOCK, HOLDLOCK)
                               WHERE IdPedido = @IdPedido AND Estado = 'PENDIENTE')
                    THROW 50031, 'Pedido no pendiente o inexistente.', 1;
                IF NOT EXISTS (SELECT 1 FROM dbo.Pagos WITH (UPDLOCK, HOLDLOCK)
                               WHERE IdPedido = @IdPedido AND Estado = 'RECHAZADO')
                    THROW 50101, 'Solo se puede rechazar un pedido pendiente con pago rechazado.', 1;
                EXEC dbo.usp_Pedido_CambiarEstado @IdPedido, 'RECHAZADO', @IdUsuario;
                COMMIT;
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK;
                THROW;
            END CATCH;
            """,
            new SqlParameter("@IdPedido", SqlDbType.Int) { Value = id },
            new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
    }
}
