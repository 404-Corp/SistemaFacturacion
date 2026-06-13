using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class DetalleOrdenVenta
    {
        public int ID { get; set; }
        public int OrdenVentaID { get; set; }
        public int ProductoID { get; set; }
        public int Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double SubTotal { get; set; }

        public OrdenVenta OrdenVenta { get; set; }
        public Producto Producto { get; set; }
        public DetalleFactura DetalleFactura { get; set; }

    }
}

//--9.Tabla Detalle_Orden
//CREATE TABLE Detalle_Orden (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    orden_id INT NOT NULL,
//    producto_id INT NOT NULL,
//    cantidad INT NOT NULL CHECK (cantidad > 0),
//    precio_unitario DECIMAL(18,2) NOT NULL CHECK (precio_unitario >= 0),
//    subtotal DECIMAL(18,2) NOT NULL CHECK (subtotal >= 0)
//);