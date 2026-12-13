using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class ReportesAdminRepository
{
    private readonly AppDbContext _context;
    public ReportesAdminRepository(AppDbContext context) => _context = context;

    public async Task<ReportesAdminViewModel> ListarAsync(ReportesAdminViewModel m)
    {
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        await cn.OpenAsync();
        if (m.Tipo == "inventario")
        {
            using var categorias = new SqlCommand("SELECT IdCategoria,Nombre FROM dbo.Categorias ORDER BY Nombre,IdCategoria;", cn);
            using var r = await categorias.ExecuteReaderAsync();
            while (await r.ReadAsync())
                m.Categorias.Add(new ReporteCategoria(r.GetInt32(0), r.GetString(1)));
        }
        await LeerPaginaAsync(cn, m);
        // COUNT OVER no devuelve una fila si se solicita una pagina inexistente.
        // Se vuelve a la primera pagina para recuperar el conteo real.
        if (m.Pagina > 1 && m.TotalRegistros == 0)
        {
            m.Pagina = 1;
            await LeerPaginaAsync(cn, m);
        }
        return m;
    }

    private static async Task LeerPaginaAsync(SqlConnection cn, ReportesAdminViewModel m)
    {
        var procedimiento = m.Tipo switch
        {
            "ventas" => "dbo.usp_Reporte_Ventas",
            "inventario" => "dbo.usp_Reporte_Inventario",
            _ => "dbo.usp_Reporte_Pedidos"
        };
        using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = m.Pagina;
        cmd.Parameters.Add("@Tamano", SqlDbType.Int).Value = ReportesAdminViewModel.TamanoPagina;
        if (m.Tipo == "inventario")
        {
            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = (object?)m.IdCategoria ?? DBNull.Value;
            cmd.Parameters.Add("@StockMaximo", SqlDbType.Int).Value = (object?)m.StockMaximo ?? DBNull.Value;
            cmd.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 150).Value = string.IsNullOrEmpty(m.Busqueda) ? DBNull.Value : (object)m.Busqueda;
        }
        else
        {
            cmd.Parameters.Add("@Desde", SqlDbType.Date).Value = (object?)m.Desde?.Date ?? DBNull.Value;
            cmd.Parameters.Add("@Hasta", SqlDbType.Date).Value = (object?)m.Hasta?.Date ?? DBNull.Value;
            if (m.Tipo == "pedidos")
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 15).Value = string.IsNullOrEmpty(m.Estado) ? DBNull.Value : (object)m.Estado;
        }
        m.Pedidos.Clear();
        m.Inventario.Clear();
        m.TotalRegistros = 0;
        m.TotalVentas = 0;
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            m.TotalRegistros = r.GetInt32(r.GetOrdinal("TotalRegistros"));
            if (m.Tipo == "inventario")
            {
                m.Inventario.Add(new ReporteInventarioFila(
                    r.GetInt32(r.GetOrdinal("IdProducto")), r.GetString(r.GetOrdinal("Codigo")),
                    r.GetString(r.GetOrdinal("Nombre")), r.GetString(r.GetOrdinal("Categoria")),
                    r.GetString(r.GetOrdinal("ModalidadVenta")), r.GetInt32(r.GetOrdinal("Stock")),
                    r.GetBoolean(r.GetOrdinal("Activo"))));
            }
            else
            {
                m.Pedidos.Add(new ReportePedidoFila(
                    r.GetInt32(r.GetOrdinal("IdPedido")),
                    r.GetDateTime(r.GetOrdinal(m.Tipo == "ventas" ? "FechaConfirmacion" : "FechaRegistro")),
                    r.GetString(r.GetOrdinal("NombreComprador")), r.GetString(r.GetOrdinal("Estado")),
                    r.GetDecimal(r.GetOrdinal("SubtotalPEN")), r.GetDecimal(r.GetOrdinal("EnvioPEN")),
                    r.GetDecimal(r.GetOrdinal("TotalPEN"))));
                if (m.Tipo == "ventas") m.TotalVentas = r.GetDecimal(r.GetOrdinal("TotalVentasPEN"));
            }
        }
    }
}
