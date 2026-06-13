using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_OrdenVenta
    {
        private OrdenVentaDB ordenVentaDB = new OrdenVentaDB();

        public bool Registrar(OrdenVenta ordenVenta)
        {
            ordenVentaDB.Create(ordenVenta);
            return true;
        }

        public bool Eliminar(OrdenVenta ordenVenta)
        {
            ordenVentaDB.Delete(ordenVenta);
            return true;
        }

        public bool Actualizar(OrdenVenta ordenVenta)
        {
            ordenVentaDB.Update(ordenVenta);
            return true;
        }

        public List<OrdenVenta> Listar()
        {
            return ordenVentaDB.GetAll();
        }

        public string getNombreCliente(int clienteId)
        {
            return ordenVentaDB.getNombreCliente(clienteId);
        }


    }
}