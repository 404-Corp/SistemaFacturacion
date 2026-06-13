using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Impuesto
    {
        private ImpuestoDB impuestoDB = new ImpuestoDB();

        public bool Registrar(Impuesto impuesto)
        {
            impuestoDB.Create(impuesto);
            return true;
        }

        public bool Eliminar(Impuesto impuesto)
        {
            impuestoDB.Delete(impuesto);
            return true;
        }

        public bool Actualizar(Impuesto impuesto)
        {
            impuestoDB.Update(impuesto);
            return true;
        }


        public List<Impuesto> Listar()
        {
            return impuestoDB.Read();
        }

    }
}
