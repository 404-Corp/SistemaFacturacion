using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class Cliente
    {
        public int Id { get; set; }
        public int TipoClienteId { get; set; }
        public string DocumentoIdentidad { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public bool Activo { get; set; }

        public TipoCliente TipoCliente { get; set; }
        public ICollection<OrdenVenta> OrdenesVenta { get; set; }
        public ICollection<Factura> Factura { get; set; }

        public Cliente()
        {
            OrdenesVenta = new List<OrdenVenta>();
            Factura = new List<Factura>();
        }

    }
}

//--5.Tabla Cliente
//CREATE TABLE Cliente (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    tipo_cliente_id INT NOT NULL,
//    documento_identidad NVARCHAR(15) NOT NULL UNIQUE,
//    nombre_completo NVARCHAR(60) NOT NULL,
//    email NVARCHAR(60) NULL,
//    telefono NVARCHAR(9) NULL,
//    direccion NVARCHAR(60) NULL,
//    fecha_registro DATE NOT NULL DEFAULT GETDATE(),
//    activo BIT NOT NULL DEFAULT 1
//);