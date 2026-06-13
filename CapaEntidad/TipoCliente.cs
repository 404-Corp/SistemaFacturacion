using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class TipoCliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; }
    }
}

//--4.Tabla Tipo_Cliente
//CREATE TABLE Tipo_Cliente (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    nombre NVARCHAR(50) NOT NULL,
//    descripcion NVARCHAR(200) NULL
//);