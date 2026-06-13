using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class OrdenVentaDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(OrdenVenta ordenVenta) 
        {
            string query = "insert into Orden_Venta(numero_orden, fecha_creacion, cliente_id, estado) values (@numero_orden, @fecha_creacion, @cliente_id, @estado)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@numero_orden", ordenVenta.NumeroOrden),
                new SqlParameter("@fecha_creacion", ordenVenta.FechaCreacion),
                new SqlParameter("@cliente_id", ordenVenta.ClienteId),
                new SqlParameter("@estado", ordenVenta.Estado)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(OrdenVenta ordenVenta) 
        {
            string query = "delete from Orden_Venta where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id", ordenVenta.Id)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameters);
        }


        public void Update(OrdenVenta ordenVenta)
        {
            string query = "update Orden_Venta set numero_orden = @numero_orden, fecha_creacion = @fecha_creacion, cliente_id = @cliente_id, estado = @estado where id = @id";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@numero_orden", ordenVenta.NumeroOrden),
                new SqlParameter("@fecha_creacion", ordenVenta.FechaCreacion),
                new SqlParameter("@cliente_id", ordenVenta.ClienteId),
                new SqlParameter("@estado", ordenVenta.Estado),
                new SqlParameter("@id", ordenVenta.Id)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        }


        public List<OrdenVenta> GetAll()
        {
            List<OrdenVenta> ordenVentas = new List<OrdenVenta>();
            //string query = "SELECT id, numero_orden, fecha_creacion, cliente_id, estado FROM Orden_Venta";
            string query = "select * from Orden_Venta";

            using (var reader = dbHelper.ExecuteQuery(query))
            {
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        OrdenVenta orden = new OrdenVenta
                        {
                            Id = reader.GetInt32(0),
                            NumeroOrden = reader.GetString(1),
                            FechaCreacion = reader.GetDateTime(2),
                            ClienteId = reader.GetInt32(3),
                            Estado = reader.GetString(4)
                        };
                        ordenVentas.Add(orden);
                    }
                }
            }

            return ordenVentas;
        }


        public string getNombreCliente(int clienteId)
        {
            string query = "select nombre_completo from Cliente where id = @clienteId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@clienteId", clienteId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre_completo"].ToString();
                    //return reader.GetString(0);
                }
            }
            return "no funciono";
        }
    }
}
