using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class ClienteDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(Cliente cliente)
        {
            string query = "insert into Cliente (tipo_cliente_id, documento_identidad, nombre_completo, email, telefono, direccion, fecha_registro, activo) values (@tipo_cliente_id, @documento_identidad, @nombre_completo, @email, @telefono, @direccion, @fecha_registro, @activo)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@tipo_cliente_id", cliente.TipoClienteId),
                new SqlParameter("@documento_identidad", cliente.DocumentoIdentidad),
                new SqlParameter("@nombre_completo", cliente.NombreCompleto),
                new SqlParameter("@email", cliente.Email),
                new SqlParameter("@telefono", cliente.Telefono),
                new SqlParameter("@direccion", cliente.Direccion),
                new SqlParameter("@fecha_registro", cliente.FechaRegistro),
                new SqlParameter("@activo", cliente.Activo)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(Cliente cliente) 
        { 
            string query = "delete from Cliente where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id", cliente.Id)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameters);
        }

        public void Update(Cliente cliente)
        {
            string query = "update Cliente set tipo_cliente_id = @tipo_cliente_id, documento_identidad = @documento_identidad, nombre_completo = @nombre_completo, email = @email, telefono = @telefono, direccion = @direccion, fecha_registro = @fecha_registro, activo = @activo where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@tipo_cliente_id", cliente.TipoClienteId),
                new SqlParameter("@documento_identidad", cliente.DocumentoIdentidad),
                new SqlParameter("@nombre_completo", cliente.NombreCompleto),
                new SqlParameter("@email", cliente.Email),
                new SqlParameter("@telefono", cliente.Telefono),
                new SqlParameter("@direccion", cliente.Direccion),
                new SqlParameter("@fecha_registro", cliente.FechaRegistro),
                new SqlParameter("@activo", cliente.Activo),
                new SqlParameter("@id", cliente.Id)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        }

        public List<Cliente> Read()
        {
            List<Cliente> clientes = new List<Cliente>();
            string query = "select * from Cliente";
            var dataTable = dbHelper.ExecuteQuery(query);
            if (dataTable != null)
            {
                while (dataTable.Read())
                {
                    Cliente cliente = new Cliente
                    {
                        Id = Convert.ToInt32(dataTable["id"]),
                        TipoClienteId = Convert.ToInt32(dataTable["tipo_cliente_id"]),
                        DocumentoIdentidad = dataTable["documento_identidad"].ToString(),
                        NombreCompleto = dataTable["nombre_completo"].ToString(),
                        Email = dataTable["email"].ToString(),
                        Telefono = dataTable["telefono"].ToString(),
                        Direccion = dataTable["direccion"].ToString(),
                        Activo = Convert.ToBoolean(dataTable["activo"]),
                        FechaRegistro = dataTable.GetDateTime(7)
                    };
                    clientes.Add(cliente);
                }
            }
            return clientes;
        }

        public string getTipoCliente(int tipoClienteId)
        {
            string query = "select nombre from Tipo_Cliente WHERE id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id", tipoClienteId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre"].ToString();
                }
            }
            return "sigue sin funcionar xd";
        }

        public string getNombreCliente(int clienteId)
        {
            string query = "select  nombre_completo from Cliente WHERE id = @clienteId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@clienteId", clienteId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre_completo"].ToString();
                }
            }
            return "fallo el exp";
        }

    }
}
