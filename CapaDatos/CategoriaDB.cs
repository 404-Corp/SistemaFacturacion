using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class CategoriaDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(Categoria categoria)
        {
            string query = "insert into Categoria (impuesto_id, nombre, descripcion, activo) values (@impuesto_id, @nombre, @descripcion, @activo)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@impuesto_id", categoria.ImpuestoId),
                new SqlParameter("@nombre", categoria.Nombre),
                new SqlParameter("@descripcion", categoria.Descripcion),
                new SqlParameter("@activo", categoria.Activo)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(Categoria categoria)
        {
            string query = "delete from Categoria where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", categoria.ID)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }

        public void Update(Categoria categoria)
        {
            string query = "update Categoria set impuesto_id = @impuesto_id, nombre = @nombre, descripcion = @descripcion, activo = @activo where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@impuesto_id", categoria.ImpuestoId),
                new SqlParameter("@nombre", categoria.Nombre),
                new SqlParameter("@descripcion", categoria.Descripcion),
                new SqlParameter("@activo", categoria.Activo),
                new SqlParameter("@id", categoria.ID)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        }

        public List<Categoria> Read()
        {
            List<Categoria> categorias = new List<Categoria>();
            string query = "select * from Categoria";
            var dataTable = dbHelper.ExecuteQuery(query);
            if (dataTable != null)
            {
                while (dataTable.Read())
                {
                    Categoria categoria = new Categoria
                    {
                        ID = Convert.ToInt32(dataTable["id"]),
                        ImpuestoId = Convert.ToInt32(dataTable["impuesto_id"]),
                        Nombre = dataTable["nombre"].ToString(),
                        Descripcion = dataTable["descripcion"].ToString(),
                        Activo = Convert.ToBoolean(dataTable["activo"])
                    };
                    categorias.Add(categoria);
                }
            }
            return categorias;
        }


        public string getNombreImpuesto(int impuestoId)
        {
            string query = "select nombre from Impuesto where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", impuestoId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameter))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre"].ToString();
                }
            }

            return "no funciona xd";

        }
    }
}
