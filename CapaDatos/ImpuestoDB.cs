using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    public class ImpuestoDB
    {

        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(Impuesto impuesto)
        {
            string query = "insert into Impuesto (nombre, porcentaje, descripcion) values (@nombre, @porcentaje, @descripcion)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", impuesto.Nombre),
                new SqlParameter("@porcentaje", impuesto.Porcentaje),
                new SqlParameter("@descripcion", impuesto.Descripcion)
            };

            bool exito = dbHelper.ExecuteInsert(query, parameters);

        }

        public void Delete(Impuesto impuesto)
        {
            string query = "delete from Impuesto where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", impuesto.ID)
            };

            bool exito = dbHelper.ExecuteDelete(query, parameter);
        }

        public void Update(Impuesto impuesto)
        {
            string query = "update Impuesto set nombre = @nombre, porcentaje = @porcentaje, descripcion = @descripcion where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", impuesto.Nombre),
                new SqlParameter("@porcentaje", impuesto.Porcentaje),
                new SqlParameter("@descripcion", impuesto.Descripcion),
                new SqlParameter("@id", impuesto.ID)
            };
            bool exito = dbHelper.ExecuteUpdate(query, parameters);
        }

        public List<Impuesto> Read()
        {
            List<Impuesto> impuestos = new List<Impuesto>();
            string query = "select * from Impuesto";

            var dataTable = dbHelper.ExecuteQuery(query);


            if (dataTable != null)
            {
                while (dataTable.Read())
                {
                    Impuesto impuesto = new Impuesto
                    {
                        ID = Convert.ToInt32(dataTable["id"]),
                        Nombre = dataTable["nombre"].ToString(),
                        Porcentaje = Convert.ToDecimal(dataTable["porcentaje"]),
                        Descripcion = dataTable["descripcion"].ToString()
                    };
                    impuestos.Add(impuesto);
                }
            }
            return impuestos;


        }
    }
}
