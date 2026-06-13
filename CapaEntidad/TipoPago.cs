using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class TipoPago
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}

//--6.Tabla Tipo_Pago
//CREATE TABLE Tipo_Pago (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    nombre NVARCHAR(50) NOT NULL,
//    descripcion NVARCHAR(200) NULL
//);