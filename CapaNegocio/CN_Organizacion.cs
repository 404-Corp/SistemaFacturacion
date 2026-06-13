using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Organizacion
    {
        private OrganizacionDB organizacionDB = new OrganizacionDB();

        public bool Registrar(Organizacion organizacion)
        {
            organizacionDB.Create(organizacion);
            return true;
        }

        public bool Eliminar(Organizacion organizacion)
        {
            organizacionDB.Delete(organizacion);
            return true;
        }

        public bool Actualizar(Organizacion organizacion)
        {
            organizacionDB.Update(organizacion);
            return true;
        }

        public List<Organizacion> Listar()
        {
            // Necesitas implementar este método en OrganizacionDB
             return organizacionDB.GetAll();
            //return new List<Organizacion>();
        }

        public string getNombreOrganizacion(int organizacionId)
        {
            return organizacionDB.getNombreOrganizacion(organizacionId);
        }

        public string getNumeroIdentificacion(int organizacionId)
        {
            return organizacionDB.getNumeroIdentificacion(organizacionId);
        }


    }
}