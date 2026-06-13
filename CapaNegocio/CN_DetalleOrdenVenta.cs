using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_DetalleOrdenVenta
    {
        private DetalleOrdenVentaDB detalleOrdenVentaDB = new DetalleOrdenVentaDB();

        public bool Registrar(DetalleOrdenVenta detalleOrdenVenta)
        {
            detalleOrdenVentaDB.Create(detalleOrdenVenta);
            return true;
        }

        public bool Eliminar(DetalleOrdenVenta detalleOrdenVenta)
        {
            detalleOrdenVentaDB.Delete(detalleOrdenVenta);
            return true;
        }

        public bool Actualizar(DetalleOrdenVenta detalleOrdenVenta)
        {
            detalleOrdenVentaDB.Update(detalleOrdenVenta);
            return true;
        }

        public List<DetalleOrdenVenta> Listar()
        {
            return detalleOrdenVentaDB.Read();
        }

        public int getIdOrdenVenta(string numeroOrden)
        {
            return detalleOrdenVentaDB.getIdOrdenVenta(numeroOrden);
        }

    }
}