using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class CotizacionPublicaRepository
{
    private readonly AppDbContext _context;
    public CotizacionPublicaRepository(AppDbContext context) => _context = context;

    public async Task<int> RegistrarAsync(CotizacionPublicaViewModel modelo, string? ruta)
    {
        var respuestas = new DataTable();
        respuestas.Columns.Add("IdCaracteristica", typeof(int));
        respuestas.Columns.Add("Valor", typeof(string));
        foreach (var r in modelo.Respuestas)
            respuestas.Rows.Add(r.Key, (object?)r.Value ?? DBNull.Value);
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        using var cmd = new SqlCommand("dbo.usp_Cotizacion_RegistrarDinamica", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = modelo.IdProducto;
        cmd.Parameters.Add("@NombreComprador", SqlDbType.NVarChar, 150).Value = modelo.NombreComprador.Trim();
        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 254).Value = modelo.Correo.Trim();
        cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 30).Value = modelo.Telefono.Trim();
        cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = modelo.Cantidad;
        cmd.Parameters.Add("@Requerimiento", SqlDbType.NVarChar, 2000).Value = (object?)modelo.Requerimiento?.Trim() ?? DBNull.Value;
        cmd.Parameters.Add("@AdjuntoRuta", SqlDbType.NVarChar, 500).Value = (object?)ruta ?? DBNull.Value;
        var p = cmd.Parameters.Add("@Respuestas", SqlDbType.Structured);
        p.TypeName = "dbo.TipoRespuestaCotizacion";
        p.Value = respuestas;
        await cn.OpenAsync();
        var id = await cmd.ExecuteScalarAsync();
        return id is int valor ? valor : throw new InvalidOperationException("No se obtuvo el número de solicitud.");
    }
}
