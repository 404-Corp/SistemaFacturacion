using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class UsuarioDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper(); 

        public List<Usuario> GetAll()
        {
            string query = "SELECT Id, Correo, Password FROM Usuario";
            using(var reader = dbHelper.ExecuteQuery(query))
            {
                List<Usuario> usuarios = new List<Usuario>();
                while (reader.Read())
                {
                    Usuario usuario = new Usuario
                    {
                        Id = reader.GetInt32(0),
                        Correo = reader.GetString(1),
                        Password = reader.GetString(2)
                    };
                    usuarios.Add(usuario);
                }
                return usuarios;
            }
        }

        public Usuario GetByCredenciales(string correo, string password)
        {
            string query = "SELECT id, correo, password FROM Usuario WHERE correo = @correo AND password = @password";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@correo", correo),
                new SqlParameter("@password", password)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return new Usuario
                    {
                        Id = reader.GetInt32(0),
                        Correo = reader.GetString(1),
                        Password = reader.GetString(2)
                    };
                }
            }
            return null;
        }

    }

}
