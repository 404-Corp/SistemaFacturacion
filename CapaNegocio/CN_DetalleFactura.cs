using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_DetalleFactura
    {
        private DetalleFacturaBD detalleFacturaBD = new DetalleFacturaBD();

        public bool Registrar(DetalleFactura detalleFactura)
        {
            detalleFacturaBD.Create(detalleFactura);
            return true;
        }

        public bool Eliminar(DetalleFactura detalleFactura)
        {
            detalleFacturaBD.Delete(detalleFactura);
            return true;
        }

        public bool Actualizar(DetalleFactura detalleFactura)
        {
            detalleFacturaBD.Update(detalleFactura);
            return true;
        }

        public List<DetalleFactura> Listar()
        {
            return detalleFacturaBD.GetAll();
        }
    }
}