using CapaEntidad;
using System;
using System.Collections.Generic;

namespace CapaEntidad
{
    public class Categoria
    {
        public int ID { get; set; }
        public int ImpuestoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;


        public Impuesto Impuesto { get; set; }
        public ICollection<Producto> Productos { get; set; }

        public Categoria()
        {
            Productos = new List<Producto>();
        }
    }
}

//--2.Tabla Categoria
//CREATE TABLE Categoria (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    impuesto_id INT NOT NULL,
//    nombre NVARCHAR(100) NOT NULL,
//    descripcion NVARCHAR(500) NULL,
//    activo BIT NOT NULL DEFAULT 1
//);