using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class OrganizacionDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(Organizacion organizacion)
        {
            string query = "insert into Organizacion (nombre, razon_social, numero_identificacion, direccion, telefono, correo_electronico, activo) values (@nombre, @razon_social, @numero_identificacion, @direccion, @telefono, @correo_electronico, @activo)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", organizacion.Nombre),
                new SqlParameter("@razon_social", organizacion.RazonSocial),
                new SqlParameter("@numero_identificacion", organizacion.NumeroIdentificacion),
                new SqlParameter("@direccion", organizacion.Direccion),
                new SqlParameter("@telefono", organizacion.Telefono),
                new SqlParameter("@correo_electronico", organizacion.CorreoElectronico),
                new SqlParameter("@activo", organizacion.Activo)
            };
            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(Organizacion organizacion)
        {
            string query = "delete from Organizacion where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", organizacion.Id)
            };
            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }

        public void Update(Organizacion organizacion)
        {
            string query = "update Organizacion set nombre = @nombre, razon_social = @razon_social, numero_identificacion = @numero_identificacion, direccion = @direccion, telefono = @telefono, correo_electronico = @correo_electronico, activo = @activo where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", organizacion.Nombre),
                new SqlParameter("@razon_social", organizacion.RazonSocial),
                new SqlParameter("@numero_identificacion", organizacion.NumeroIdentificacion),
                new SqlParameter("@direccion", organizacion.Direccion),
                new SqlParameter("@telefono", organizacion.Telefono),
                new SqlParameter("@correo_electronico", organizacion.CorreoElectronico),
                new SqlParameter("@activo", organizacion.Activo),
                new SqlParameter("@id", organizacion.Id)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        }

        public List<Organizacion> GetAll()
        {
            List<Organizacion> organizaciones = new List<Organizacion>();
            string query = "SELECT id, nombre, razon_social, numero_identificacion, direccion, telefono, correo_electronico, activo FROM Organizacion";

            using (var reader = dbHelper.ExecuteQuery(query))
            {
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        Organizacion organizacion = new Organizacion
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            RazonSocial = reader.GetString(2),
                            NumeroIdentificacion = reader.GetString(3),
                            Direccion = reader.GetString(4),
                            Telefono = reader.GetString(5),
                            CorreoElectronico = reader.GetString(6),
                            Activo = reader.GetBoolean(7)
                        };
                        organizaciones.Add(organizacion);
                    }
                }
            }

            return organizaciones;
        }


        public string getNombreOrganizacion(int organizacionId)
        {
            string query = "select nombre from Organizacion where id = @organizacionId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@organizacionId", organizacionId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader["nombre"].ToString();
                }
            }
            return "no encontrado";
        }


        public string getNumeroIdentificacion(int organizacionId)
        {
            string query = "select numero_identificacion from Organizacion where id = @organizacionId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@organizacionId", organizacionId)
            };

            using (var reader = dbHelper.ExecuteQuery(query, parameters))
            {
                if (reader != null && reader.Read())
                {
                    return reader["numero_identificacion"].ToString();
                }
            }
            return "no encontrado";
        }

    }
}
