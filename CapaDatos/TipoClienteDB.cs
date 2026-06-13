using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class TipoClienteDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(TipoCliente tipoCliente)
        {
            string query = "insert into Tipo_Cliente (nombre, descripcion) values (@nombre, @descripcion)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", tipoCliente.Nombre),
                new SqlParameter("@descripcion", tipoCliente.Descripcion)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(TipoCliente tipoCliente)
        {
            string query = "delete from Tipo_Cliente where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", tipoCliente.Id)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }

        public void Update(TipoCliente tipoCliente)
        {
            string query = "update Tipo_Cliente set nombre = @nombre, descripcion = @descripcion where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", tipoCliente.Nombre),
                new SqlParameter("@descripcion", tipoCliente.Descripcion),
                new SqlParameter("@id", tipoCliente.Id)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        }

        public List<TipoCliente> Read()
        {
            List<TipoCliente> tipoClientes = new List<TipoCliente>();
            string query = "SELECT id, nombre, descripcion FROM Tipo_Cliente";

            using (var reader = dbHelper.ExecuteQuery(query))
            {
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        TipoCliente tipoCliente = new TipoCliente
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Descripcion = reader.IsDBNull(2) ? "" : reader.GetString(2)
                        };
                        tipoClientes.Add(tipoCliente);
                    }
                }
            }

            return tipoClientes;
        }


    }
}
