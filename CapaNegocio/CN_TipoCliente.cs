using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_TipoCliente
    {
        private TipoClienteDB tipoClienteDB = new TipoClienteDB();

        public bool Registrar(TipoCliente tipoCliente)
        {
            tipoClienteDB.Create(tipoCliente);
            return true;
        }

        public bool Eliminar(TipoCliente tipoCliente)
        {
            tipoClienteDB.Delete(tipoCliente);
            return true;
        }

        public bool Actualizar(TipoCliente tipoCliente)
        {
            tipoClienteDB.Update(tipoCliente);
            return true;
        }

        public List<TipoCliente> Listar()
        {
            return tipoClienteDB.Read();
        }


    }
}
