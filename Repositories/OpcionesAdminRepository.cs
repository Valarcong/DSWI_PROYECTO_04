using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class OpcionesAdminRepository
{
    private readonly AppDbContext _context;
    public OpcionesAdminRepository(AppDbContext context) => _context = context;

    public async Task<List<SelectListItem>> ProductosAsync()
    {
        var lista = await _context.Productos.AsNoTracking().Where(p => p.MetodoConfiguracion == "ADICIONALES")
            .OrderBy(p => p.Nombre).Select(p => new { p.IdProducto, p.Nombre, p.Codigo }).ToListAsync();
        return lista.Select(p => new SelectListItem(p.Nombre + " · " + p.Codigo, p.IdProducto.ToString())).ToList();
    }
    public async Task<List<OpcionEditarViewModel>> ListarAsync(int campo)
    {
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        using var cmd = new SqlCommand("SELECT IdOpcion, IdCaracteristica, Valor, PrecioAdicional, EsPredeterminado, Orden, Activo FROM dbo.ProductoCaracteristicaOpciones WHERE IdCaracteristica=@campo ORDER BY Orden, IdOpcion", cn);
        cmd.Parameters.Add("@campo", SqlDbType.Int).Value = campo;
        await cn.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        var lista = new List<OpcionEditarViewModel>();
        while (await r.ReadAsync()) lista.Add(new OpcionEditarViewModel { IdOpcion=r.GetInt32(0), IdCaracteristica=r.GetInt32(1), Valor=r.GetString(2), PrecioAdicional=r.GetDecimal(3), EsPredeterminado=r.GetBoolean(4), Orden=r.GetInt32(5), Activo=r.GetBoolean(6) });
        return lista;
    }
    private static SqlParameter Precio(decimal valor) => new SqlParameter("@PrecioAdicional", SqlDbType.Decimal) { Precision=19, Scale=8, Value=valor };
    public Task<int> GuardarAsync(OpcionEditarViewModel m, int usuario) => _context.Database.ExecuteSqlRawAsync(
        "EXEC dbo.usp_ProductoOpcion_Guardar @IdCaracteristica,@Valor,@PrecioAdicional,@EsPredeterminado,@Orden,@Activo,@IdOpcion,@IdUsuario",
        new SqlParameter("@IdCaracteristica",SqlDbType.Int){Value=m.IdCaracteristica},
        new SqlParameter("@Valor",SqlDbType.NVarChar,120){Value=m.Valor.Trim()}, Precio(m.PrecioAdicional),
        new SqlParameter("@EsPredeterminado",SqlDbType.Bit){Value=m.EsPredeterminado},
        new SqlParameter("@Orden",SqlDbType.Int){Value=m.Orden}, new SqlParameter("@Activo",SqlDbType.Bit){Value=m.Activo},
        new SqlParameter("@IdOpcion",SqlDbType.Int){Value=(object?)m.IdOpcion??DBNull.Value}, new SqlParameter("@IdUsuario",SqlDbType.Int){Value=usuario});
    public Task<int> ActualizarPrecioAsync(int opcion, decimal precio, int usuario) => _context.Database.ExecuteSqlRawAsync(
        "EXEC dbo.usp_ProductoOpcion_ActualizarPrecio @IdOpcion,@PrecioAdicional,@IdUsuario",
        new SqlParameter("@IdOpcion",SqlDbType.Int){Value=opcion}, Precio(precio), new SqlParameter("@IdUsuario",SqlDbType.Int){Value=usuario});
}
