using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Factura
    {
        private FacturaDB facturaDB = new FacturaDB();

        public bool Registrar(Factura factura)
        {
            facturaDB.Create(factura);
            return true;
        }

        public bool Eliminar(Factura factura)
        {
            facturaDB.Delete(factura);
            return true;
        }

        public bool Actualizar(Factura factura)
        {
            facturaDB.Update(factura);
            return true;
        }

        public List<Factura> Listar()
        {
            return facturaDB.GetAll();
        }
    }
}