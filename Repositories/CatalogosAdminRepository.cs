using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories;

public class CatalogosAdminRepository
{
    private readonly AppDbContext _context;
    public CatalogosAdminRepository(AppDbContext context) => _context = context;

    private IQueryable<CatalogoAdminItem> Consultar(string tipo)
    {
        if (tipo == "categorias")
            return _context.Categorias.AsNoTracking().Select(c => new CatalogoAdminItem
            {
                Id = c.IdCategoria, Nombre = c.Nombre, Activo = c.Activo,
                ProductosActivos = _context.Productos.Count(p => p.IdCategoria == c.IdCategoria && p.Activo)
            });
        if (tipo == "marcas")
            return _context.Marcas.AsNoTracking().Select(m => new CatalogoAdminItem
            {
                Id = m.IdMarca, Nombre = m.Nombre, Activo = m.Activo,
                ProductosActivos = _context.Productos.Count(p => p.IdMarca == m.IdMarca && p.Activo)
            });
        if (tipo == "frames")
            return _context.Frames.AsNoTracking().Select(f => new CatalogoAdminItem
            {
                Id = f.IdFrame, Nombre = f.Codigo, Activo = f.Activo, TamanoNominal = f.TamanoNominal,
                ProductosActivos = _context.Productos.Count(p => p.Activo &&
                    ((p.Motore != null && p.Motore.IdFrame == f.IdFrame) ||
                     (p.Brida != null && p.Brida.IdFrame == f.IdFrame)))
            });
        throw new ArgumentException("Tipo de catálogo inválido.");
    }

    public async Task<CatalogosAdminViewModel> ListarAsync(
    string tipo, string? buscar, string? estado, int pagina)
    {
        buscar = buscar?.Trim() ?? "";
        estado = estado is "ACTIVO" or "INACTIVO" ? estado : "";

        var consulta = Consultar(tipo);

        if (buscar.Length > 0)
            consulta = consulta.Where(c => c.Nombre.Contains(buscar));

        if (estado == "ACTIVO")
            consulta = consulta.Where(c => c.Activo);

        if (estado == "INACTIVO")
            consulta = consulta.Where(c => !c.Activo);

        var m = new CatalogosAdminViewModel
        {
            Tipo = tipo,
            Buscar = buscar,
            Estado = estado,
            TotalRegistros = await consulta.CountAsync()
        };

        m.Pagina = Math.Clamp(pagina, 1, m.TotalPaginas);

        if (tipo == "frames")
        {
            consulta = consulta
                .OrderBy(c => c.TamanoNominal)
                .ThenBy(c => c.Nombre)
                .ThenBy(c => c.Id);
        }
        else
        {
            consulta = consulta
                .OrderBy(c => c.Nombre)
                .ThenBy(c => c.Id);
        }

        m.Registros = await consulta
            .Skip((m.Pagina - 1) * CatalogosAdminViewModel.TamanoPagina)
            .Take(CatalogosAdminViewModel.TamanoPagina)
            .ToListAsync();

        return m;
    }

    public Task<CatalogoAdminItem?> ObtenerAsync(string tipo, int id)
        => Consultar(tipo).FirstOrDefaultAsync(c => c.Id == id);

    public async Task GuardarAsync(CatalogoAdminEditarViewModel m)
    {
        if (m.Tipo is not ("categorias" or "marcas" or "frames")) throw new ArgumentException("Tipo inválido.");
        bool categoria = m.Tipo == "categorias";
        bool frame = m.Tipo == "frames";
        using var cn = new SqlConnection(_context.Database.GetConnectionString());
        await cn.OpenAsync();
        using var tx = cn.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            if (frame && m.Id.HasValue)
            {
                using var verificar = new SqlCommand(@"SELECT f.Codigo, f.TamanoNominal,
                    (SELECT COUNT(*) FROM dbo.Motores WHERE IdFrame=f.IdFrame) +
                    (SELECT COUNT(*) FROM dbo.Bridas WHERE IdFrame=f.IdFrame),
                    (SELECT COUNT(*) FROM dbo.Productos p WHERE p.Activo=1 AND
                        (EXISTS(SELECT 1 FROM dbo.Motores m WHERE m.IdProducto=p.IdProducto AND m.IdFrame=f.IdFrame)
                        OR EXISTS(SELECT 1 FROM dbo.Bridas b WHERE b.IdProducto=p.IdProducto AND b.IdFrame=f.IdFrame))),
                    (SELECT COUNT(*) FROM dbo.TarifasEnvio WHERE IdFrame=f.IdFrame)
                    FROM dbo.Frames f WITH(UPDLOCK,HOLDLOCK) WHERE f.IdFrame=@Id", cn, tx);
                verificar.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id.Value;
                using var r = await verificar.ExecuteReaderAsync();
                if (!await r.ReadAsync()) throw new InvalidOperationException("Frame inexistente.");
                if ((r.GetInt32(2) > 0 || r.GetInt32(4) > 0) &&
                    (!string.Equals(r.GetString(0), m.Nombre.Trim(), StringComparison.Ordinal) || r.GetInt32(1) != m.TamanoNominal))
                    throw new InvalidOperationException("No se puede modificar el código ni el tamaño nominal de un Frame con productos o tarifas asociados. Registra un nuevo Frame.");
                if (!m.Activo && r.GetInt32(3) > 0)
                    throw new InvalidOperationException("Desactiva primero los productos activos asociados.");
            }
            if (!frame && m.Id.HasValue && !m.Activo)
            {
                string consulta = categoria
                    ? "SELECT COUNT(*) FROM dbo.Productos WHERE IdCategoria=@Id AND Activo=1"
                    : "SELECT COUNT(*) FROM dbo.Productos WHERE IdMarca=@Id AND Activo=1";
                using var verificar = new SqlCommand(consulta, cn, tx);
                verificar.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id.Value;
                if (Convert.ToInt32(await verificar.ExecuteScalarAsync()) > 0)
                    throw new InvalidOperationException("Desactiva primero los productos activos asociados.");
            }
            using var cmd = new SqlCommand(frame ? "dbo.usp_Frame_Guardar" : categoria ? "dbo.usp_Categoria_Guardar" : "dbo.usp_Marca_Guardar", cn, tx)
            { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add(frame ? "@Codigo" : "@Nombre", SqlDbType.NVarChar, frame ? 20 : 100).Value = m.Nombre.Trim();
            if (frame) cmd.Parameters.Add("@TamanoNominal", SqlDbType.Int).Value = m.TamanoNominal!.Value;
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = m.Activo;
            cmd.Parameters.Add(frame ? "@IdFrame" : categoria ? "@IdCategoria" : "@IdMarca", SqlDbType.Int).Value = (object?)m.Id ?? DBNull.Value;
            await cmd.ExecuteScalarAsync();
            tx.Commit();
        }
        catch
        {
            if (tx.Connection != null) tx.Rollback();
            throw;
        }
    }
}
