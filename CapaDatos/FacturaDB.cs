using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class FacturaDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(Factura factura)
        {
            string query = "insert into Factura(numero_factura, fecha_emision, cliente_id, orden_id, tipo_pago_id, organizacion_id, estado, total) values (@numero_factura, @fecha_emision, @cliente_id, @orden_id, @tipo_pago_id, @organizacion_id, @estado, @total)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@numero_factura", factura.NumeroFactura),
                new SqlParameter("@fecha_emision", factura.FechaEmision),
                new SqlParameter("@cliente_id",factura.ClienteID),
                new SqlParameter("@orden_id", factura.OrdenID),
                new SqlParameter("@tipo_pago_id", factura.TipoPagoID),
                new SqlParameter("@organizacion_id", factura.OrganizacionID),
                new SqlParameter("@estado",factura.Estado),
                new SqlParameter("@total",factura.Total)
            };
            bool existo = dbHelper.ExecuteInsert(query, parameters);
        }


        public void Delete(Factura factura)
        {
            string query = "delete from Factura where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id", factura.ID)
            };

            bool exito = dbHelper.ExecuteDelete(query, parameters);

        }


        public void Update(Factura factura)
        {
            string query = "update Factura set numero_factura = @numero_factura, fecha_emision = @fecha_emision, cliente_id = @cliente_id, orden_id = @orden_id, tipo_pago_id = @tipo_pago_id, organizacion_id = @organizacion_id, estado = @estado, total = @total where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@numero_factura", factura.NumeroFactura),
                new SqlParameter("@fecha_emision", factura.FechaEmision),
                new SqlParameter("@cliente_id",factura.ClienteID),
                new SqlParameter("@orden_id", factura.OrdenID),
                new SqlParameter("@tipo_pago_id", factura.TipoPagoID),
                new SqlParameter("@organizacion_id", factura.OrganizacionID),
                new SqlParameter("@estado",factura.Estado),
                new SqlParameter("@total",factura.Total),
                new SqlParameter("@id", factura.ID)
            };
            bool existo = dbHelper.ExecuteUpdate(query, parameters);
        }


        public List<Factura> GetAll()
        {
            List<Factura> facturas = new List<Factura>();
            string query = "SELECT * FROM Factura";

            using (var datatable = dbHelper.ExecuteQuery(query))
            {
                if (datatable != null)
                {
                    while (datatable.Read())
                    {
                        Factura factura = new Factura
                        {
                            ID = datatable.GetInt32(0),
                            NumeroFactura = datatable.GetString(1),
                            FechaEmision = datatable.GetDateTime(2),
                            ClienteID = datatable.GetInt32(3),
                            OrdenID = datatable.GetInt32(4),
                            TipoPagoID = datatable.GetInt32(5),
                            OrganizacionID = datatable.GetInt32(6),
                            Estado = datatable.GetString(7),
                            Total = datatable.GetDecimal(8)
                        };
                        facturas.Add(factura);
                    }
                }
            }

            return facturas;
        }



    }
}
