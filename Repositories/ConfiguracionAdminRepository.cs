using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class ConfiguracionAdminRepository
{
    private readonly AppDbContext _context;
    public ConfiguracionAdminRepository(AppDbContext context) => _context = context;

    private SqlConnection Conexion() => new(_context.Database.GetConnectionString());

    public async Task<ParametrosAdminViewModel> ObtenerAsync()
    {
        using var cn = Conexion();
        await cn.OpenAsync();
        using var cmd = new SqlCommand("""
            SELECT TipoCambio,MargenComercial,IGV,DiasPreparacionEstandar,
                   DiasAdicionalesPersonalizacion,FechaActualizacion
            FROM dbo.ParametrosComerciales WHERE IdParametro=1;
            """, cn);
        ParametrosAdminViewModel m;
        using (var r = await cmd.ExecuteReaderAsync())
        {
            if (!await r.ReadAsync()) throw new InvalidOperationException("No existen los parámetros comerciales iniciales.");
            m = new ParametrosAdminViewModel
            {
                TipoCambio = DecimalComercial.Formato(r.GetDecimal(0), 4),
                MargenComercial = DecimalComercial.Formato(r.GetDecimal(1), 2),
                IGV = DecimalComercial.Formato(r.GetDecimal(2), 2),
                DiasEstandar = r.GetInt32(3), DiasAdicionales = r.GetInt32(4),
                FechaActualizacion = r.GetDateTime(5)
            };
        }
        m.Tarifas = await ListarTarifasAsync();
        return m;
    }

    public async Task<List<TarifaAdminViewModel>> ListarTarifasAsync(int? idFrame = null)
    {
        using var cn = Conexion();
        using var cmd = new SqlCommand("""
            SELECT f.IdFrame,f.Codigo,f.TamanoNominal,t.IdFrame,t.PermiteEnvio,t.TarifaPEN
            FROM dbo.Frames f LEFT JOIN dbo.TarifasEnvio t ON t.IdFrame=f.IdFrame
            WHERE f.Activo=1 AND (@IdFrame IS NULL OR f.IdFrame=@IdFrame)
            ORDER BY f.TamanoNominal,f.Codigo;
            """, cn);
        cmd.Parameters.Add("@IdFrame", SqlDbType.Int).Value = (object?)idFrame ?? DBNull.Value;
        await cn.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        var lista = new List<TarifaAdminViewModel>();
        while (await r.ReadAsync())
        {
            lista.Add(new TarifaAdminViewModel
            {
                IdFrame = r.GetInt32(0), Codigo = r.GetString(1), TamanoNominal = r.GetInt32(2),
                Configurada = !r.IsDBNull(3), PermiteEnvio = !r.IsDBNull(4) && r.GetBoolean(4),
                TarifaPEN = DecimalComercial.Formato(r.IsDBNull(5) ? 0m : r.GetDecimal(5), 2)
            });
        }
        return lista;
    }

    public async Task GuardarParametrosAsync(decimal tipoCambio, decimal margen, decimal igv, int dias, int adicionales)
    {
        using var cn = Conexion();
        await cn.OpenAsync();
        using var tx = cn.BeginTransaction(IsolationLevel.Serializable);
        using var verificar = new SqlCommand("SELECT IdParametro FROM dbo.ParametrosComerciales WITH (UPDLOCK,HOLDLOCK) WHERE IdParametro=1;", cn, tx);
        if (await verificar.ExecuteScalarAsync() == null) throw new InvalidOperationException("No existen los parámetros iniciales.");
        using var cmd = new SqlCommand("dbo.usp_Parametros_Actualizar", cn, tx) { CommandType = CommandType.StoredProcedure };
        AgregarDecimal(cmd, "@TipoCambio", 9, 4, tipoCambio);
        AgregarDecimal(cmd, "@MargenComercial", 5, 2, margen);
        AgregarDecimal(cmd, "@IGV", 5, 2, igv);
        cmd.Parameters.Add("@DiasEstandar", SqlDbType.Int).Value = dias;
        cmd.Parameters.Add("@DiasAdicionales", SqlDbType.Int).Value = adicionales;
        await cmd.ExecuteNonQueryAsync();
        tx.Commit();
    }

    public async Task GuardarTarifaAsync(int idFrame, bool permiteEnvio, decimal tarifa)
    {
        using var cn = Conexion();
        await cn.OpenAsync();
        using var tx = cn.BeginTransaction(IsolationLevel.Serializable);
        using var verificar = new SqlCommand("SELECT IdFrame FROM dbo.Frames WITH (UPDLOCK,HOLDLOCK) WHERE IdFrame=@Id AND Activo=1;", cn, tx);
        verificar.Parameters.Add("@Id", SqlDbType.Int).Value = idFrame;
        if (await verificar.ExecuteScalarAsync() == null) throw new InvalidOperationException("El Frame no existe o está inactivo.");
        using var cmd = new SqlCommand("dbo.usp_Tarifa_Guardar", cn, tx) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@IdFrame", SqlDbType.Int).Value = idFrame;
        cmd.Parameters.Add("@PermiteEnvio", SqlDbType.Bit).Value = permiteEnvio;
        AgregarDecimal(cmd, "@TarifaPEN", 18, 2, permiteEnvio ? tarifa : 0m);
        await cmd.ExecuteNonQueryAsync();
        tx.Commit();
    }

    private static void AgregarDecimal(SqlCommand cmd, string nombre, byte precision, byte escala, decimal valor)
    {
        var p = cmd.Parameters.Add(nombre, SqlDbType.Decimal);
        p.Precision = precision;
        p.Scale = escala;
        p.Value = valor;
    }
}
