using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class OrdenVenta
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public int ClienteId { get; set; }
        public string Estado { get; set; } = "pendiente"; //completada, cancelada

        public Cliente Cliente { get; set; }
        public ICollection<DetalleOrdenVenta> Detalles { get; set; }
        public Factura Factura { get; set; }

        public OrdenVenta()
        {
            Detalles = new List<DetalleOrdenVenta>();
        }

    }
}

//--8.Tabla Orden_Venta
//CREATE TABLE Orden_Venta (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    numero_orden NVARCHAR(50) NOT NULL UNIQUE,
//    fecha_creacion DATETIME NOT NULL DEFAULT GETDATE(),
//    cliente_id INT NOT NULL,
//    estado NVARCHAR(20) NOT NULL CHECK (estado IN ('pendiente', 'completada', 'cancelada'))
//);