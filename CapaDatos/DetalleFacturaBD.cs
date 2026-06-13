using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class DetalleFacturaBD
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(DetalleFactura detalleFactura)
        {
            string query = "insert into Detalle_Factura (factura_id, detalle_orden_id, porcentaje_impuesto, monto_impuesto, total) values (@factura_id, @detalle_orden_id, @porcentaje_impuesto, @monto_impuesto, @total)";

            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@factura_id", detalleFactura.FacturaID),
                new SqlParameter("@detalle_orden_id",detalleFactura.DetalleOrdenID),
                new SqlParameter("@porcentaje_impuesto",detalleFactura.PorcentajeImpuesto),
                new SqlParameter("@monto_impuesto",detalleFactura.MontoImpuesto),
                new SqlParameter("@total",detalleFactura.Total)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameter);
        }


        public void Delete(DetalleFactura detalleFactura)
        {
            string query = "delete from Detalle_Factura where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", detalleFactura.ID)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }


        public void Update(DetalleFactura detalleFactura)
        {
            string query = "update Detalle_Factura set factura_id = @factura_id, detalle_orden_id = @detalle_orden_id, porcentaje_impuesto = @porcentaje_impuesto, monto_impuesto = @monto_impuesto, total = @total where id = @id";

            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@factura_id", detalleFactura.FacturaID),
                new SqlParameter("@detalle_orden_id",detalleFactura.DetalleOrdenID),
                new SqlParameter("@porcentaje_impuesto",detalleFactura.PorcentajeImpuesto),
                new SqlParameter("@monto_impuesto",detalleFactura.MontoImpuesto),
                new SqlParameter("@total",detalleFactura.Total),
                new SqlParameter("@id", detalleFactura.ID)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameter);
        }


        public List<DetalleFactura> GetAll()
        {
            List<DetalleFactura> detalleFacturas = new List<DetalleFactura>();
            string query = "select * from Detalle_Factura";

            using (var datatable = dbHelper.ExecuteQuery(query))
            {
                if(datatable != null)
                {
                    while (datatable.Read())
                    {
                        DetalleFactura detalleFactura = new DetalleFactura
                        {
                            ID = datatable.GetInt32(0),
                            FacturaID = datatable.GetInt32(1),
                            DetalleOrdenID = datatable.GetInt32(2),
                            PorcentajeImpuesto = datatable.GetDecimal(3),
                            MontoImpuesto = datatable.GetDecimal(4),
                            Total = datatable.GetDecimal(5)
                        };
                        detalleFacturas.Add(detalleFactura);
                    }
                }
            }
            return detalleFacturas;
        }
    }
}
