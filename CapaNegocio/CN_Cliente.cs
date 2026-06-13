using CapaEntidad;
using CapaDatos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class CN_Cliente
    {

        private ClienteDB clienteDB = new ClienteDB();

        public bool Registrar(Cliente cliente)
        {
            clienteDB.Create(cliente);
            return true;
        }

        public bool Delete(Cliente cliente)
        {
            clienteDB.Delete(cliente);
            return true;
        }

        public bool Update(Cliente cliente)
        {
            clienteDB.Update(cliente);
            return true;
        }

        public List<Cliente> Listar()
        {
            return clienteDB.Read();
        }

        public string getTipoCliente(int tipoClienteId)
        {
            return clienteDB.getTipoCliente(tipoClienteId);
        }

        public string getNombreCliente(int clienteId)
        {
            return clienteDB.getNombreCliente(clienteId);
        }


    }
}
