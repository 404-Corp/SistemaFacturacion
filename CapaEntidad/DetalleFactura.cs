using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class DetalleFactura
    {
        public int ID { get; set; }
        public int FacturaID { get; set; }
        public int DetalleOrdenID { get; set; }
        public decimal PorcentajeImpuesto { get; set; }
        public decimal MontoImpuesto { get; set; }
        public decimal Total {  get; set; }

        public Factura Factura { get; set; }
        public DetalleOrdenVenta DetalleOrvenVenta { get; set; }

    }
}

//--11.Tabla Detalle_Factura
//CREATE TABLE Detalle_Factura (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    factura_id INT NOT NULL,
//    detalle_orden_id INT NOT NULL,
//    porcentaje_impuesto DECIMAL(5,2) NOT NULL CHECK (porcentaje_impuesto >= 0),
//    monto_impuesto DECIMAL(18,2) NOT NULL CHECK (monto_impuesto >= 0),
//    total DECIMAL(18,2) NOT NULL CHECK (total >= 0)
//);