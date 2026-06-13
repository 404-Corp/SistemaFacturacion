using CapaEntidad;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace CapaDatos
{
    public class DetalleOrdenVentaDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(DetalleOrdenVenta detalleOrdenVenta) 
        {
            string query = "insert into Detalle_Orden (orden_id, producto_id, cantidad, precio_unitario, subtotal) values (@orden_id, @producto_id, @cantidad, @precio_unitario, @subtotal)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@orden_id",detalleOrdenVenta.OrdenVentaID),
                new SqlParameter("@producto_id", detalleOrdenVenta.ProductoID),
                new SqlParameter("@cantidad", detalleOrdenVenta.Cantidad),
                new SqlParameter("@precio_unitario", detalleOrdenVenta.PrecioUnitario),
                new SqlParameter("@subtotal", detalleOrdenVenta.SubTotal)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }


        public void Delete(DetalleOrdenVenta detalleOrdenVenta)
        {
            string query = "delete from Detalle_Orden where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", detalleOrdenVenta.ID)
            };

            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }

        
        public void Update(DetalleOrdenVenta detalleOrdenVenta)
        {
            string query = "update Detalle_Orden set orden_id = @orden_id, producto_id = @producto_id, cantidad = @cantidad, precio_unitario = @precio_unitario, subtotal = @subtotal where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@orden_id", detalleOrdenVenta.OrdenVentaID),
                new SqlParameter("@producto_id", detalleOrdenVenta.ProductoID),
                new SqlParameter("@cantidad", detalleOrdenVenta.Cantidad),
                new SqlParameter("@precio_unitario", detalleOrdenVenta.PrecioUnitario),
                new SqlParameter("@subtotal", detalleOrdenVenta.SubTotal),
                new SqlParameter("@id", detalleOrdenVenta.ID)
            };

            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        
        }


        public List<DetalleOrdenVenta> Read()
        {
            List<DetalleOrdenVenta> detalleOrdenVentas = new List<DetalleOrdenVenta>();
            string query = "select * from Detalle_Orden";
            var datatable = dbHelper.ExecuteQuery(query);

            if (datatable != null)
            {
                while (datatable.Read())
                {
                    DetalleOrdenVenta detalleOrdenVenta = new DetalleOrdenVenta
                    {
                        ID = Convert.ToInt32(datatable["id"]),
                        OrdenVentaID = Convert.ToInt32(datatable["orden_id"]),
                        ProductoID = Convert.ToInt32(datatable["producto_id"]),
                        Cantidad = Convert.ToInt32(datatable["cantidad"]),
                        PrecioUnitario = Convert.ToDouble(datatable["precio_unitario"]),
                        SubTotal = Convert.ToDouble(datatable["subtotal"])
                    };
                    detalleOrdenVentas.Add(detalleOrdenVenta);
                }
            }
            return detalleOrdenVentas;
        }

        public int getIdOrdenVenta(string numero_orden)
        {
            string query = "select id from Orden_Venta where numero_orden = @numero_orden";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@numero_orden", numero_orden)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameter))
            {
                if (reader != null && reader.Read())
                {
                    //return reader.GetString(0);
                    return reader.GetInt32(0);
                }
            }

            return 0;
        }


    }
}
