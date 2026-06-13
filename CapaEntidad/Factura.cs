using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class Factura
    {
        public int ID { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime FechaEmision { get; set; }
        public int ClienteID { get; set; }
        public int OrdenID { get; set; }
        public int TipoPagoID { get; set; }
        public int OrganizacionID { get; set; }
        public string Estado { get; set; } = "pendiente"; // pagada, cancelada
        public decimal Total { get; set; }

        public Cliente Cliente { get; set; }
        public OrdenVenta Orden { get; set; }
        public TipoPago TipoPago { get; set; }
        public Organizacion Organizacion { get; set; }
        public ICollection<DetalleFactura> Detalles { get; set; }

        public Factura()
        {
            Detalles = new List<DetalleFactura>();
        }
    }
}

//--10.Tabla Factura
//CREATE TABLE Factura (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    numero_factura NVARCHAR(50) NOT NULL UNIQUE,
//    fecha_emision DATETIME NOT NULL DEFAULT GETDATE(),
//    cliente_id INT NOT NULL,
//    orden_id INT NULL,
//    tipo_pago_id INT NOT NULL,
//    organizacion_id INT NOT NULL,
//    estado VARCHAR(10) NOT NULL CHECK (estado IN ('pagada', 'pendiente', 'anulada')),
//    total DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (total >= 0)
//);