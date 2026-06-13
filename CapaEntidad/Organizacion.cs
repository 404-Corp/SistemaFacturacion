using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidad
{
    public class Organizacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string NumeroIdentificacion { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}


//--7.Tabla Organizacion
//CREATE TABLE Organizacion (
//    id INT IDENTITY(1,1) PRIMARY KEY,
//    nombre NVARCHAR(60) NOT NULL,
//    razon_social NVARCHAR(200) NOT NULL,
//    numero_identificacion NVARCHAR(15) NOT NULL UNIQUE,
//    direccion NVARCHAR(60) NOT NULL,
//    telefono NVARCHAR(9) NULL,
//    correo_electronico NVARCHAR(60) NULL,
//    activo BIT NOT NULL DEFAULT 1
//);