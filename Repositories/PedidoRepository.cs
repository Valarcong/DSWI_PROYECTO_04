
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RGMotors.Data;
using RGMotors.ViewModels;

namespace RGMotors.Repositories
{
    public class PedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> RegistrarAsync(
            FinalizarCompraViewModel modelo,
            string rutaComprobante)
        {
            var detalle = new DataTable();

            detalle.Columns.Add("Linea", typeof(int));
            detalle.Columns.Add("IdProducto", typeof(int));
            detalle.Columns.Add("IdBrida", typeof(int));
            detalle.Columns.Add("Cantidad", typeof(int));

            int linea = 1;

            foreach (var item in modelo.Items)
            {
                detalle.Rows.Add(
                    linea++,
                    item.IdProducto,
                    (object?)item.IdBrida ?? DBNull.Value,
                    item.Cantidad);
            }

            using var cn = new SqlConnection(
                _context.Database.GetConnectionString());

            await cn.OpenAsync();

            using var transaccion = cn.BeginTransaction(
                IsolationLevel.Serializable);

            using var cmd = new SqlCommand(
                "dbo.usp_Pedido_Registrar",
                cn,
                transaccion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@NombreComprador", SqlDbType.NVarChar, 150)
                .Value = modelo.NombreComprador;

            cmd.Parameters.Add(
                "@Documento", SqlDbType.NVarChar, 20)
                .Value = (object?)modelo.Documento ?? DBNull.Value;

            cmd.Parameters.Add(
                "@Correo", SqlDbType.NVarChar, 254)
                .Value = modelo.Correo;

            cmd.Parameters.Add(
                "@Telefono", SqlDbType.NVarChar, 30)
                .Value = modelo.Telefono;

            cmd.Parameters.Add(
                "@Modalidad", SqlDbType.VarChar, 10)
                .Value = modelo.Modalidad;

            cmd.Parameters.Add(
                "@Direccion", SqlDbType.NVarChar, 500)
                .Value = (object?)modelo.Direccion ?? DBNull.Value;

            cmd.Parameters.Add(
                "@MedioPago", SqlDbType.VarChar, 15)
                .Value = modelo.MedioPago;

            cmd.Parameters.Add(
                "@ComprobanteRuta", SqlDbType.NVarChar, 500)
                .Value = rutaComprobante;

            cmd.Parameters.Add(
                "@NumeroOperacion", SqlDbType.NVarChar, 100)
                .Value = (object?)modelo.NumeroOperacion ?? DBNull.Value;

            var parametroDetalle = cmd.Parameters.Add(
                "@Detalle", SqlDbType.Structured);

            parametroDetalle.TypeName = "dbo.TipoDetallePedido";
            parametroDetalle.Value = detalle;

            int idPedido;
            decimal subtotal;
            decimal envio;

            using (var reader = await cmd.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException(
                        "No se pudo registrar el pedido.");

                idPedido = reader.GetInt32(
                    reader.GetOrdinal("IdPedido"));

                subtotal = reader.GetDecimal(
                    reader.GetOrdinal("SubtotalPEN"));

                envio = reader.GetDecimal(
                    reader.GetOrdinal("EnvioPEN"));
            }

            if (subtotal != modelo.Subtotal ||
                envio != modelo.Envio)
            {
                transaccion.Rollback();

                throw new InvalidOperationException(
                    "Los precios han cambiado. Vuelve a agregar los productos al carrito.");
            }

            transaccion.Commit();

            return idPedido;
        }
    }
}
