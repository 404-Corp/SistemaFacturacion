using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class Producto
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public double PrecioVenta { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public Categoria Categoria { get; set; }
    }
}

//--3.Tabla Producto
//CREATE TABLE Producto (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    categoria_id INT NOT NULL,
//    nombre NVARCHAR(100) NOT NULL,
//    descripcion NVARCHAR(500) NULL,
//    precio_venta DECIMAL(18,2) NOT NULL CHECK (precio_venta >= 0),
//    stock_actual INT NOT NULL DEFAULT 0 CHECK (stock_actual >= 0),
//    stock_minimo INT NOT NULL DEFAULT 0 CHECK (stock_minimo >= 0),
//    activo BIT NOT NULL DEFAULT 1,
//    fecha_creacion DATE NOT NULL DEFAULT GETDATE()
//);