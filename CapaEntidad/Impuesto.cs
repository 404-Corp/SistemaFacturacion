using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class Impuesto
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Porcentaje { get; set; }
        public string Descripcion { get; set; } = string.Empty;


    }
}

//CREATE TABLE Impuesto (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    nombre NVARCHAR(50) NOT NULL,
//    porcentaje DECIMAL(5,2) NOT NULL CHECK (porcentaje >= 0),
//    descripcion NVARCHAR(200) NULL
//);