using CapaEntidad;
using Microsoft.Data.SqlClient;
namespace CapaDatos
{
    public class TipoPagoDB
    {
        DatabaseHelper dbHelper = new DatabaseHelper();

        public void Create(TipoPago tipoPago)
        {
            string query = "insert into Tipo_Pago(nombre, descripcion) values (@nombre, @descripcion)";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", tipoPago.Nombre),
                new SqlParameter("@descripcion", tipoPago.Descripcion)
            };

            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }

        public void Delete(TipoPago tipoPago) 
        {
            string query = "delete from Tipo_Pago where id = @id";
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter("@id", tipoPago.Id)
            };

            bool exito = dbHelper.ExecuteDelete(query, parameter);

        }

        public void Update(TipoPago tipoPago)
        {
            string query = "update Tipo_Pago set nombre = @nombre, descripcion = @descripcion where id = @id";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@nombre", tipoPago.Nombre),
                new SqlParameter("@descripcion", tipoPago.Descripcion),
                new SqlParameter("@id", tipoPago.Id)
            };

            bool exito = dbHelper.ExecuteInsert(query, parameters);
        }


        public List<TipoPago> Read() 
        {
            List<TipoPago> tipoPagos = new List<TipoPago>();
            string query = "select * from Tipo_Pago";
            var datatable = dbHelper.ExecuteQuery(query);

            if (datatable != null) 
            {
                while (datatable.Read()) 
                {
                    TipoPago tipoPago = new TipoPago
                    {
                        Id = Convert.ToInt32(datatable["id"]),
                        Nombre = datatable["nombre"].ToString(),
                        Descripcion = datatable["descripcion"].ToString()
                    };
                    tipoPagos.Add(tipoPago);
                }
            }
            return tipoPagos;
        }


        public string getNombreTipoPago(int tipoPagoId)
        {
            string query = "select nombre from Tipo_Pago where id = @tipoPagoId";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@tipoPagoId", tipoPagoId)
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

    }
}
