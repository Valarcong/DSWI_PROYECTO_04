using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class CotizacionesAdminRepository
{
    private readonly AppDbContext _context;
    public CotizacionesAdminRepository(AppDbContext context) => _context = context;
    private SqlConnection Conexion() => new(_context.Database.GetConnectionString());
    private static string? Texto(SqlDataReader r, int i) => r.IsDBNull(i) ? null : r.GetString(i);

    public async Task<CotizacionesAdminViewModel> ListarAsync(string? buscar, string? estado, int pagina)
    {
        buscar = (buscar ?? "").Trim();
        if (buscar.Length > 150) buscar = buscar[..150];
        estado = estado is "PENDIENTE" or "ATENDIDA" or "CERRADA" ? estado : "";
        var m = new CotizacionesAdminViewModel { Buscar = buscar, Estado = estado };
        using var cn = Conexion();
        await cn.OpenAsync();
        using var cmd = new SqlCommand("SELECT Estado, COUNT(*) FROM dbo.Cotizaciones GROUP BY Estado;", cn);
        using (var r = await cmd.ExecuteReaderAsync())
        {
            while (await r.ReadAsync())
            {
                switch (r.GetString(0))
                {
                    case "PENDIENTE": m.Pendientes = r.GetInt32(1); break;
                    case "ATENDIDA": m.Atendidas = r.GetInt32(1); break;
                    case "CERRADA": m.Cerradas = r.GetInt32(1); break;
                }
            }
        }
        const string filtro = """
            FROM dbo.Cotizaciones c LEFT JOIN dbo.Productos p ON p.IdProducto=c.IdProducto
            WHERE (@Estado='' OR c.Estado=@Estado)
              AND (@Buscar='' OR CHARINDEX(@Buscar,c.NombreComprador)>0 OR CHARINDEX(@Buscar,c.Correo)>0
                   OR CHARINDEX(@Buscar,p.Nombre)>0 OR CHARINDEX(@Buscar,p.Codigo)>0 OR c.IdCotizacion=@IdBusqueda)
            """;
        cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 12).Value = estado;
        cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 150).Value = buscar;
        cmd.Parameters.Add("@IdBusqueda", SqlDbType.Int).Value = int.TryParse(buscar.TrimStart('#'), out int id) ? id : -1;
        cmd.CommandText = "SELECT COUNT(*) " + filtro;
        m.TotalRegistros = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        m.Pagina = Math.Clamp(pagina, 1, m.TotalPaginas);
        cmd.Parameters.Add("@Desde", SqlDbType.Int).Value = (m.Pagina - 1) * CotizacionesAdminViewModel.TamanoPagina;
        cmd.Parameters.Add("@Tamano", SqlDbType.Int).Value = CotizacionesAdminViewModel.TamanoPagina;
        cmd.CommandText = "SELECT c.IdCotizacion, COALESCE(p.Nombre,N'Sin producto asociado'), c.NombreComprador, c.Correo, c.Cantidad, c.Estado, c.FechaRegistro " + filtro + " ORDER BY c.FechaRegistro DESC,c.IdCotizacion DESC OFFSET @Desde ROWS FETCH NEXT @Tamano ROWS ONLY;";
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            m.Registros.Add(new CotizacionAdminItem { Id = reader.GetInt32(0), Producto = reader.GetString(1), Comprador = reader.GetString(2), Correo = reader.GetString(3), Cantidad = reader.GetInt32(4), Estado = reader.GetString(5), FechaRegistro = reader.GetDateTime(6) });
        return m;
    }

    public async Task<CotizacionAdminDetalle?> ObtenerAsync(int id)
    {
        using var cn = Conexion();
        await cn.OpenAsync();
        using var cmd = new SqlCommand("""
            SELECT c.IdCotizacion,COALESCE(p.Nombre,N'Sin producto asociado'),c.NombreComprador,c.Correo,c.Cantidad,c.Estado,c.FechaRegistro,
                   c.Telefono,c.Requerimiento,c.AdjuntoRuta,c.Respuesta,u.Nombres,c.FechaAtencion
            FROM dbo.Cotizaciones c LEFT JOIN dbo.Productos p ON p.IdProducto=c.IdProducto
            LEFT JOIN dbo.Usuarios u ON u.IdUsuario=c.IdUsuarioAtencion WHERE c.IdCotizacion=@Id;
            SELECT NombreCaracteristica,UnidadMedida,ValorSolicitado FROM dbo.CotizacionCaracteristicas
            WHERE IdCotizacion=@Id ORDER BY Orden,IdDetalle;
            """, cn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        var m = new CotizacionAdminDetalle
        {
            Id = r.GetInt32(0), Producto = r.GetString(1), Comprador = r.GetString(2), Correo = r.GetString(3),
            Cantidad = r.GetInt32(4), Estado = r.GetString(5), FechaRegistro = r.GetDateTime(6), Telefono = r.GetString(7),
            Requerimiento = r.GetString(8), AdjuntoRuta = Texto(r,9), Respuesta = Texto(r,10), UsuarioAtencion = Texto(r,11),
            FechaAtencion = r.IsDBNull(12) ? null : r.GetDateTime(12)
        };
        if (await r.NextResultAsync())
            while (await r.ReadAsync()) m.Campos.Add(new CotizacionAdminCampo { Nombre = r.GetString(0), Unidad = Texto(r,1), Valor = Texto(r,2) });
        return m;
    }

    public async Task<string?> ObtenerAdjuntoAsync(int id)
    {
        using var cn = Conexion();
        await cn.OpenAsync();
        using var cmd = new SqlCommand("SELECT AdjuntoRuta FROM dbo.Cotizaciones WHERE IdCotizacion=@Id", cn);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        return await cmd.ExecuteScalarAsync() as string;
    }

    public async Task AtenderAsync(int id, int usuario, string estado, string respuesta)
    {
        using var cn = Conexion();
        await cn.OpenAsync();
        using var cmd = new SqlCommand("dbo.usp_Cotizacion_Atender", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@IdCotizacion", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = usuario;
        cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 12).Value = estado;
        cmd.Parameters.Add("@Respuesta", SqlDbType.NVarChar, 2000).Value = respuesta;
        await cmd.ExecuteNonQueryAsync();
    }
}
