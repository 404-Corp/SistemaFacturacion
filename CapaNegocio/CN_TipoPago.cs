using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_TipoPago
    {
        private TipoPagoDB tipoPagoDB = new TipoPagoDB();

        public bool Registrar(TipoPago tipoPago)
        {
            tipoPagoDB.Create(tipoPago);
            return true;
        }

        public bool Eliminar(TipoPago tipoPago)
        {
            tipoPagoDB.Delete(tipoPago);
            return true;
        }

        public bool Actualizar(TipoPago tipoPago)
        {
            tipoPagoDB.Update(tipoPago);
            return true;
        }

        public List<TipoPago> Listar()
        {
            return tipoPagoDB.Read();
        }

        public string getNombreTipoPago(int tipoPagoId)
        {
            return tipoPagoDB.getNombreTipoPago(tipoPagoId);
        }

    }
}