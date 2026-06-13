using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Categoria
    {
        private CategoriaDB categoriaDB = new CategoriaDB();

        public bool Registrar(Categoria categoria)
        {
            categoriaDB.Create(categoria);
            return true;
        }

        public bool Eliminar(Categoria categoria)
        {
            categoriaDB.Delete(categoria);
            return true;
        }

        public bool Actualizar(Categoria categoria)
        {
            categoriaDB.Update(categoria);
            return true;
        }

        public List<Categoria> Listar()
        {
            return categoriaDB.Read();
        }


        public string getNombreImpuesto(int impuestoId)
        {
            return categoriaDB.getNombreImpuesto(impuestoId);
        }


    }
}