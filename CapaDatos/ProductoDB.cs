using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class ProductoDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(Producto producto)
        {
            string query = "insert into Producto (categoria_id, nombre, descripcion, precio_venta, stock_actual, stock_minimo, activo, fecha_creacion) values (@categoria_id, @nombre, @descripcion, @precio_venta, @stock_actual, @stock_minimo, @activo, @fecha_creacion)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@categoria_id", producto.CategoriaId),
                new SqlParameter("@nombre", producto.Nombre),
                new SqlParameter("@descripcion", producto.Descripcion),
                new SqlParameter("@precio_venta", producto.PrecioVenta),
                new SqlParameter("@stock_actual", producto.StockActual),
                new SqlParameter("@stock_minimo", producto.StockMinimo),
                new SqlParameter("@activo", producto.Activo),
                new SqlParameter("@fecha_creacion", producto.FechaCreacion)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(Producto producto)
        {
            string query = "delete from Producto where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", producto.Id)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }

        public void Update(Producto producto)
        {
            string query = "update Producto set categoria_id = @categoria_id, nombre = @nombre, descripcion = @descripcion, precio_venta = @precio_venta, stock_actual = @stock_actual, stock_minimo = @stock_minimo, activo = @activo where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@categoria_id", producto.CategoriaId),
                new SqlParameter("@nombre", producto.Nombre),
                new SqlParameter("@descripcion", producto.Descripcion),
                new SqlParameter("@precio_venta", producto.PrecioVenta),
                new SqlParameter("@stock_actual", producto.StockActual),
                new SqlParameter("@stock_minimo", producto.StockMinimo),
                new SqlParameter("@activo", producto.Activo),
                new SqlParameter("@id", producto.Id)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);

        }

        public List<Producto> Read()
        {
            List<Producto> productos = new List<Producto>();
            string query = "select * from Producto";
            var dataTable = dbHelper.ExecuteQuery(query);
            if (dataTable != null)
            {
                while (dataTable.Read())
                {
                    Producto producto = new Producto
                    {
                        Id = Convert.ToInt32(dataTable["id"]),
                        CategoriaId = Convert.ToInt32(dataTable["categoria_id"]),
                        Nombre = dataTable["nombre"].ToString(),
                        Descripcion = dataTable["descripcion"].ToString(),
                        PrecioVenta = Convert.ToDouble(dataTable["precio_venta"]),
                        StockActual = Convert.ToInt32(dataTable["stock_actual"]),
                        StockMinimo = Convert.ToInt32(dataTable["stock_minimo"]),
                        Activo = Convert.ToBoolean(dataTable["activo"]),
                        FechaCreacion = dataTable.GetDateTime(8)
                    };
                    productos.Add(producto);
                }
            }
            return productos;
        }


        public string getNombreCategoria(int categoriaId)
        {
            string query = "select nombre from Categoria where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", categoriaId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameter))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre"].ToString();
                }
            }

            return "no funciono xd";
        }

        public decimal getImpuesto(int categoriaId)
        {
            string query = "select i.porcentaje from Impuesto i inner join Categoria c on c.impuesto_id = i.id where c.id = @categoriaId";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@categoriaId", categoriaId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader.GetDecimal(0);
                }
            }
            return 0;

        }

        public string getNombreProducto(int productoId)
        {
            string query = "SELECT nombre FROM Producto WHERE id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id", productoId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre"].ToString();
                }
            }
            return "no hay xd";
        }

    }
}


//public int Id { get; set; }
//public int categoria_id { get; set; }
//public string Nombre { get; set; } = string.Empty;
//public string Descripcion { get; set; } = string.Empty;
//public double precio_venta { get; set; }
//public int stock_actual { get; set; }
//public int stock_minimo { get; set; }
//public bool Activo { get; set; }