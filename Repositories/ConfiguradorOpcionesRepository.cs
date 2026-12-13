using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class ConfiguradorOpcionesRepository
{
    private readonly AppDbContext _context;
    public ConfiguradorOpcionesRepository(AppDbContext context) => _context = context;

    public async Task<ConfiguradorOpcionesViewModel?> ObtenerAsync(int id)
    {
        const string sql = """
            SELECT p.IdProducto,p.Nombre,c.Nombre,m.Nombre,p.Codigo,p.Descripcion,p.ImagenUrl,
                   p.PrecioBase,p.MonedaBase,p.Stock,pc.TipoCambio,pc.MargenComercial,pc.IGV,
                   ca.IdCaracteristica,ca.Nombre,ca.UnidadMedida,ca.TipoDato,ca.Obligatorio,
                   o.IdOpcion,o.Valor,o.PrecioAdicional,o.EsPredeterminado,
                   pc.DiasPreparacionEstandar,pc.DiasAdicionalesPersonalizacion
            FROM dbo.Productos p
            JOIN dbo.Categorias c ON c.IdCategoria=p.IdCategoria AND c.Activo=1
            JOIN dbo.Marcas m ON m.IdMarca=p.IdMarca AND m.Activo=1
            CROSS JOIN dbo.ParametrosComerciales pc
            LEFT JOIN dbo.ProductoCaracteristicas ca ON ca.IdProducto=p.IdProducto AND ca.Activo=1
            LEFT JOIN dbo.ProductoCaracteristicaOpciones o ON o.IdCaracteristica=ca.IdCaracteristica AND o.Activo=1
            WHERE p.IdProducto=@id AND p.Activo=1 AND p.ModalidadVenta='CONFIGURABLE'
              AND p.MetodoConfiguracion='ADICIONALES' AND pc.IdParametro=1
            ORDER BY ca.Orden,ca.IdCaracteristica,o.Orden,o.IdOpcion;
            """;
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        await cn.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        ConfiguradorOpcionesViewModel? modelo = null;
        var campos = new Dictionary<int, CampoConfiguradorViewModel>();
        while (await r.ReadAsync())
        {
            modelo ??= new ConfiguradorOpcionesViewModel
            {
                IdProducto = r.GetInt32(0), Nombre = r.GetString(1), Categoria = r.GetString(2),
                Marca = r.GetString(3), Codigo = r.GetString(4),
                Descripcion = r.IsDBNull(5) ? null : r.GetString(5),
                ImagenUrl = r.IsDBNull(6) ? null : r.GetString(6),
                PrecioBase = r.GetDecimal(7), MonedaBase = r.GetString(8).Trim(), Stock = r.GetInt32(9),
                TipoCambio = r.GetDecimal(10), Margen = r.GetDecimal(11), Igv = r.GetDecimal(12), DiasEstandar = r.GetInt32(22), DiasAdicionales = r.GetInt32(23)
            };
            if (r.IsDBNull(13)) continue;
            int idCampo = r.GetInt32(13);
            if (!campos.TryGetValue(idCampo, out var campo))
            {
                campo = new CampoConfiguradorViewModel
                {
                    IdCaracteristica = idCampo, Nombre = r.GetString(14),
                    UnidadMedida = r.IsDBNull(15) ? null : r.GetString(15),
                    TipoDato = r.GetString(16), Obligatorio = r.GetBoolean(17)
                };
                campos.Add(idCampo, campo);
                modelo.Campos.Add(campo);
            }
            if (!r.IsDBNull(18)) campo.Opciones.Add(new OpcionConfiguradorViewModel
            {
                IdOpcion = r.GetInt32(18), Valor = r.GetString(19),
                PrecioAdicional = r.GetDecimal(20), EsPredeterminado = r.GetBoolean(21)
            });
        }
        return modelo;
    }
    public async Task<List<CaracteristicaPedidoViewModel>> ListarHistoricasAsync(int idPedido)
    {
        const string sql = """
            SELECT c.IdDetalle,c.NombreCaracteristica,c.UnidadMedida,c.Valor,
                   c.PrecioAdicionalBase,c.MonedaBase
            FROM dbo.DetallePedidoCaracteristicas c
            JOIN dbo.DetallePedido d ON d.IdDetalle=c.IdDetalle
            WHERE d.IdPedido=@id ORDER BY d.Linea,c.IdCaracteristica;
            """;
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = idPedido;
        await cn.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        var resultado = new List<CaracteristicaPedidoViewModel>();
        while (await r.ReadAsync())
            resultado.Add(new CaracteristicaPedidoViewModel
            {
                IdDetalle = r.GetInt32(0), Nombre = r.GetString(1),
                Unidad = r.IsDBNull(2) ? null : r.GetString(2), Valor = r.GetString(3),
                Recargo = r.GetDecimal(4), Moneda = r.GetString(5).Trim()
            });
        return resultado;
    }
}
