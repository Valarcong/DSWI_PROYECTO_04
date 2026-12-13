using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class CaracteristicasProductoRepository
{
    private readonly AppDbContext _context;
    public CaracteristicasProductoRepository(AppDbContext context) => _context = context;

    public async Task<List<CaracteristicaEditarViewModel>> ListarAsync(int idProducto)
    {
        var lista = new List<CaracteristicaEditarViewModel>();
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        using var cmd = new SqlCommand("""
            SELECT IdCaracteristica, IdProducto, Nombre, TipoDato, UnidadMedida, Opciones, Obligatorio, Orden, Activo
            FROM dbo.ProductoCaracteristicas WHERE IdProducto = @IdProducto
            ORDER BY Orden, IdCaracteristica
            """, cn);
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;
        await cn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new CaracteristicaEditarViewModel
            {
                IdCaracteristica = reader.GetInt32(0), IdProducto = reader.GetInt32(1),
                Nombre = reader.GetString(2), TipoDato = reader.GetString(3),
                UnidadMedida = reader.IsDBNull(4) ? null : reader.GetString(4),
                Opciones = reader.IsDBNull(5) ? null : reader.GetString(5),
                Obligatorio = reader.GetBoolean(6), Orden = reader.GetInt32(7), Activo = reader.GetBoolean(8)
            });
        }
        return lista;
    }

    public Task<int> GuardarAsync(CaracteristicaEditarViewModel m, int idUsuario)
    {
        return _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_ProductoCaracteristica_Guardar @IdProducto, @Nombre, @TipoDato, @UnidadMedida, @Opciones, @Obligatorio, @Orden, @Activo, @IdCaracteristica, @IdUsuario",
            new SqlParameter("@IdProducto", SqlDbType.Int) { Value = m.IdProducto },
            new SqlParameter("@Nombre", SqlDbType.NVarChar, 120) { Value = m.Nombre.Trim() },
            new SqlParameter("@TipoDato", SqlDbType.VarChar, 10) { Value = m.TipoDato },
            new SqlParameter("@UnidadMedida", SqlDbType.NVarChar, 30) { Value = (object?)m.UnidadMedida?.Trim() ?? DBNull.Value },
            new SqlParameter("@Opciones", SqlDbType.NVarChar, 1000) { Value = m.TipoDato == "LISTA" ? (object?)m.Opciones?.Trim() ?? DBNull.Value : DBNull.Value },
            new SqlParameter("@Obligatorio", SqlDbType.Bit) { Value = m.Obligatorio },
            new SqlParameter("@Orden", SqlDbType.Int) { Value = m.Orden },
            new SqlParameter("@Activo", SqlDbType.Bit) { Value = m.Activo },
            new SqlParameter("@IdCaracteristica", SqlDbType.Int) { Value = (object?)m.IdCaracteristica ?? DBNull.Value },
            new SqlParameter("@IdUsuario", SqlDbType.Int) { Value = idUsuario });
    }
}
