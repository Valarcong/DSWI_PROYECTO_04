using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class CompatibilidadesAdminRepository
{
    private readonly AppDbContext _context;
    public CompatibilidadesAdminRepository(AppDbContext context) => _context = context;

    public async Task<CompatibilidadesAdminViewModel> ConsultarAsync(int? idMotor)
    {
        var model = new CompatibilidadesAdminViewModel { IdMotor = idMotor };
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        await cn.OpenAsync();
        using (var cmd = new SqlCommand(@"SELECT p.IdProducto,p.Nombre,p.Codigo,f.Codigo,p.Activo
            FROM dbo.Motores m JOIN dbo.Productos p ON p.IdProducto=m.IdProducto
            JOIN dbo.Frames f ON f.IdFrame=m.IdFrame
            WHERE p.ModalidadVenta='CONFIGURABLE' AND p.MetodoConfiguracion='VARIANTES'
            ORDER BY m.Polos,m.HP,f.TamanoNominal,p.Nombre,p.IdProducto", cn))
        using (var r = await cmd.ExecuteReaderAsync())
        {
            while (await r.ReadAsync()) model.Motores.Add(new MotorCompatibilidadItem
            { Id=r.GetInt32(0), Nombre=r.GetString(1), Codigo=r.GetString(2), Frame=r.GetString(3), Activo=r.GetBoolean(4) });
        }
        if (model.Motor == null) return model;
        model.Edicion.IdMotor = idMotor!.Value;
        using (var cmd = new SqlCommand(@"SELECT p.IdProducto,p.Nombre,p.Codigo,fb.Codigo,b.TipoBrida,b.Rodamiento,p.Activo,
            CONVERT(bit,CASE WHEN fb.TamanoNominal=fm.TamanoNominal THEN 1 ELSE 0 END),
            CONVERT(bit,CASE WHEN c.IdBrida IS NULL THEN 0 ELSE 1 END),
            COALESCE(c.Activo,CONVERT(bit,0)),COALESCE(c.ReferenciaTecnica,N'')
            FROM dbo.Motores m JOIN dbo.Frames fm ON fm.IdFrame=m.IdFrame
            CROSS JOIN dbo.Bridas b JOIN dbo.Productos p ON p.IdProducto=b.IdProducto
            JOIN dbo.Frames fb ON fb.IdFrame=b.IdFrame
            LEFT JOIN dbo.Compatibilidades c ON c.IdMotor=m.IdProducto AND c.IdBrida=b.IdProducto
            WHERE m.IdProducto=@IdMotor AND p.ModalidadVenta='COMPONENTE'
            AND (c.IdBrida IS NOT NULL OR (fb.TamanoNominal=fm.TamanoNominal AND p.Activo=1))
            ORDER BY b.TipoBrida,p.Nombre,p.IdProducto", cn))
        {
            cmd.Parameters.Add("@IdMotor",SqlDbType.Int).Value=idMotor.Value;
            using var r=await cmd.ExecuteReaderAsync();
            while(await r.ReadAsync()) model.Bridas.Add(new BridaCompatibilidadItem
            { Id=r.GetInt32(0), Nombre=r.GetString(1), Codigo=r.GetString(2), Frame=r.GetString(3), Tipo=r.GetString(4), Rodamiento=r.GetString(5), Activo=r.GetBoolean(6), MismoFrame=r.GetBoolean(7), Asociada=r.GetBoolean(8), CompatibilidadActiva=r.GetBoolean(9), ReferenciaTecnica=r.GetString(10) });
        }
        return model;
    }

    public async Task GuardarAsync(CompatibilidadEditarViewModel model)
    {
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        await cn.OpenAsync();
        using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using var verificar = new SqlCommand(@"SELECT COUNT(*) FROM dbo.Motores m
                JOIN dbo.Productos pm ON pm.IdProducto=m.IdProducto
                JOIN dbo.Frames fm ON fm.IdFrame=m.IdFrame
                JOIN dbo.Bridas b ON b.IdProducto=@IdBrida
                JOIN dbo.Productos pb ON pb.IdProducto=b.IdProducto
                JOIN dbo.Frames fb ON fb.IdFrame=b.IdFrame
                WHERE m.IdProducto=@IdMotor AND pm.ModalidadVenta='CONFIGURABLE'
                AND pm.MetodoConfiguracion='VARIANTES' AND pb.ModalidadVenta='COMPONENTE'
                AND fm.TamanoNominal=fb.TamanoNominal
                AND (@Activo=0 OR (pm.Activo=1 AND pb.Activo=1))",cn,tx);
            verificar.Parameters.Add("@IdMotor",SqlDbType.Int).Value=model.IdMotor;
            verificar.Parameters.Add("@IdBrida",SqlDbType.Int).Value=model.IdBrida;
            verificar.Parameters.Add("@Activo",SqlDbType.Bit).Value=model.Activo;
            if(Convert.ToInt32(await verificar.ExecuteScalarAsync())!=1)
                throw new InvalidOperationException("El motor y la brida deben tener el mismo Frame nominal. Para activar la asociación ambos productos deben estar activos.");
            using var cmd=new SqlCommand("dbo.usp_Compatibilidad_Guardar",cn,tx){CommandType=CommandType.StoredProcedure};
            cmd.Parameters.Add("@IdMotor",SqlDbType.Int).Value=model.IdMotor;
            cmd.Parameters.Add("@IdBrida",SqlDbType.Int).Value=model.IdBrida;
            cmd.Parameters.Add("@ReferenciaTecnica",SqlDbType.NVarChar,500).Value=model.ReferenciaTecnica.Trim();
            cmd.Parameters.Add("@Activo",SqlDbType.Bit).Value=model.Activo;
            await cmd.ExecuteNonQueryAsync();
            tx.Commit();
        }
        catch
        {
            if(tx.Connection!=null) tx.Rollback();
            throw;
        }
    }
}
