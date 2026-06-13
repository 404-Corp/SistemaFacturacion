using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Usuario
    {

        private UsuarioDB usuarioDB = new UsuarioDB();

        public Usuario ValidarUsuario(string correo, string password)
        {
            return usuarioDB.GetByCredenciales(correo, password);
        }

    }
}
