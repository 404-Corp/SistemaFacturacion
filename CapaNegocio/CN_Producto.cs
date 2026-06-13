using System;
using System.Collections.Generic;
using System.Text;

using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Producto
    {
        private ProductoDB productoDB = new ProductoDB();

        public bool Registrar(Producto producto)
        {
            productoDB.Create(producto);
            return true;
        }

        public bool Eliminar(Producto producto)
        {
            productoDB.Delete(producto);
            return true;
        }

        public bool Actualizar(Producto producto)
        {
            productoDB.Update(producto);
            return true;
        }

        public List<Producto> Listar()
        {
            return productoDB.Read();
        }

        public string getNombreCategoria(int categoriaId)
        {
            return productoDB.getNombreCategoria(categoriaId);
        }

        public decimal getImpuesto(int categoria_id)
        {
            return productoDB.getImpuesto(categoria_id);
        }

        public string getNombreProducto(int productoId)
        {
            return productoDB.getNombreProducto(productoId);
        }

    }
}