using CapaDatos;
using CapaEntidad;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class CP_DetalleOrdenVenta : Form
    {
        CN_Cliente cn_Cliente = new CN_Cliente();
        CN_Producto cn_Producto = new CN_Producto();
        CN_OrdenVenta cn_OrdenVenta = new CN_OrdenVenta();
        CN_DetalleOrdenVenta cn_DetalleOrdenVenta = new CN_DetalleOrdenVenta();


        private int _ordenVentaID = 0;
        private int _ordenDetalleVentaID = 0;
        private int _idSeleccionado = 0;


        public CP_DetalleOrdenVenta()
        {
            InitializeComponent();
        }

        

        public CP_DetalleOrdenVenta(int ordenVentaId)
        {
            InitializeComponent();
            _ordenVentaID = ordenVentaId;
        }

        //public CP_DetalleOrdenVenta()
        //{
        //    InitializeComponent();
        //    _ordenVentaID = 0;
        //}

        private void CP_DetalleOrdenVenta_Load(object sender, EventArgs e)
        {
            dataGridIngresarProducto.AutoGenerateColumns = false;
            dataGridProductosRegistrados.AutoGenerateColumns = false;

            CargarComboBoxClientes();
            CargarProductosDisponibles();
            CargarBomboxEstado();

            CargarOrdenExistente();


        }



        // =======================================================================
        // CUANDO NO YA SE TIENE UN REGISTRO
        // =======================================================================

        private void CrearNuevaOrdenVenta()
        {

            if (comboxCliente.SelectedItem == null || comboxEstado.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var listaOrdenes = cn_OrdenVenta.Listar();
            int nuevoNumero = listaOrdenes.Count + 1;

            comboxCliente.Enabled = true;
            txtCantidadProducto.Enabled = true;
            dataGridIngresarProducto.Enabled = true;
            comboxEstado.Enabled = true;

            txtNumeroVenta.Text = "ORD-" + nuevoNumero.ToString("D6");
            btnGuardarCambios.Text = "Guardar Nueva Orden";

            CapaEntidad.Cliente cliente = (CapaEntidad.Cliente)comboxCliente.SelectedItem;
            int clienteID = cliente.Id;

            dynamic estadoSeleccion = comboxEstado.SelectedItem;
            string estado = estadoSeleccion.Texto;

            OrdenVenta ordenVenta = new OrdenVenta
            {
                NumeroOrden = txtNumeroVenta.Text,
                FechaCreacion = DateTime.Now,
                ClienteId = clienteID,
                Estado = estado,
            };

            if (cn_OrdenVenta.Registrar(ordenVenta))
            {
                MessageBox.Show("La orden ha sido exitosamente creada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var ordenes = cn_OrdenVenta.Listar();
                var nuevaOrden = ordenes.LastOrDefault();
                if (nuevaOrden != null)
                {
                    _ordenVentaID = nuevaOrden.Id;
                }

                comboxCliente.Enabled = false;
                comboxEstado.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error al crear la orden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        // =======================================================================
        // CUANDO YA SE TIENE UN REGISTRO
        // =======================================================================

        private void CargarOrdenExistente()
        {
            var ordenes = cn_OrdenVenta.Listar();
            var orden = ordenes.FirstOrDefault(o => o.Id == _ordenVentaID);

            if (orden != null)
            {
                txtNumeroVenta.Text = orden.NumeroOrden;

                for (int i = 0; i < comboxCliente.Items.Count; i++)
                {
                    Cliente item = (Cliente)comboxCliente.Items[i];
                    if (item.Id == orden.ClienteId)
                    {
                        comboxCliente.SelectedIndex = i;
                        break;
                    }
                }
                comboxCliente.Enabled = false;

                CargarDetallesExistentes();

                btnGuardarCambios.Text = "Actualizar Orden";
            }
        }
        private void CargarDetallesExistentes()
        {
            var detalles = cn_DetalleOrdenVenta.Listar();
            var detallesOrden = detalles.Where(d => d.OrdenVentaID == _ordenVentaID).ToList();

            dataGridProductosRegistrados.Rows.Clear();

            foreach (var item in detallesOrden)
            {
                var producto = cn_Producto.Listar().FirstOrDefault(p => p.Id == item.ProductoID);

                dataGridProductosRegistrados.Rows.Add(
                    item.ID,
                    item.OrdenVentaID,
                    cn_Producto.getNombreProducto(item.ProductoID),
                    item.Cantidad,
                    item.PrecioUnitario,
                    cn_Producto.getImpuesto(producto.CategoriaId),
                    item.SubTotal,
                    "Eliminar",
                    "Editar"
                );
            }

            CalcularTotalVenta();
        }

        // =======================================================================
        // ACCIONES GENERALES DE LA CLASE
        // =======================================================================

        private void CargarComboBoxClientes()
        {
            var listaClientes = cn_Cliente.Listar();

            comboxCliente.DataSource = listaClientes;
            comboxCliente.DisplayMember = "NombreCompleto";
            comboxCliente.ValueMember = "Id";

            if (comboxCliente.Items.Count > 0)
            {
                comboxCliente.SelectedIndex = 0;
            }
        }

        private void CargarBomboxEstado()
        {
            comboxEstado.Items.Clear();
            comboxEstado.Items.Add(new { Texto = "Pendiente", Valor = 0 });
            comboxEstado.Items.Add(new { Texto = "Completada", Valor = 1 });
            comboxEstado.Items.Add(new { Texto = "Cancelada", Valor = 2 });

            comboxEstado.DisplayMember = "Texto";
            comboxEstado.ValueMember = "Valor";

            comboxEstado.SelectedIndex = 0;
        }

        private void CargarProductosDisponibles()
        {
            var listaProductos = cn_Producto.Listar();
            dataGridIngresarProducto.Rows.Clear();

            foreach (var item in listaProductos)
            {
                dataGridIngresarProducto.Rows.Add(
                    item.Id,
                    item.Nombre,
                    item.StockActual,
                    "Agregar"
                );
            }
        }

        private void CalcularTotalVenta()
        {
            double total = 0;
            foreach (DataGridViewRow row in dataGridProductosRegistrados.Rows)
            {
                if (row.Cells[6].Value != null)
                {
                    total += Convert.ToDouble(row.Cells[6].Value);
                }
            }
            txtVentaTotal.Text = total.ToString("0.00");
        }


        // =======================================================================
        // GRIDS
        // =======================================================================

        private void dataGridIngresarProducto_CellContentClick(object sender, DataGridViewCellEventArgs e) // GRID 1
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridIngresarProducto.Rows[e.RowIndex];

                if (_ordenVentaID == 0)
                {
                    CrearNuevaOrdenVenta();
                }

                _ordenVentaID = cn_DetalleOrdenVenta.getIdOrdenVenta(txtNumeroVenta.Text);

                RegistrarProducto_OrdenVenta_BD(row);

            }
        } 

        private void RegistrarProducto_OrdenVenta_BD(DataGridViewRow row)
        {

            int productoId = Convert.ToInt32(row.Cells[0].Value);
            string nombreProducto = row.Cells[1].Value?.ToString() ?? "";
            int stockDisponible = Convert.ToInt32(row.Cells[2].Value);

            int cantidad = 0;

            if (!string.IsNullOrWhiteSpace(txtCantidadProducto.Text))
            {
                cantidad = int.TryParse(txtCantidadProducto.Text, out int cant) ? cant : 0;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cantidad > stockDisponible)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {stockDisponible}", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = cn_Producto.Listar().FirstOrDefault(p => p.Id == productoId);


            decimal impuestoPorcentaje = cn_Producto.getImpuesto(producto.CategoriaId);

            DetalleOrdenVenta detalleOrdenVenta = new DetalleOrdenVenta
            {
                OrdenVentaID = _ordenVentaID,
                ProductoID = productoId,
                Cantidad = cantidad,
                PrecioUnitario = producto.PrecioVenta,
                SubTotal = producto.PrecioVenta * cantidad * (1 + (double)(impuestoPorcentaje / 100))
            };

            if (cn_DetalleOrdenVenta.Registrar(detalleOrdenVenta))
            {
                MessageBox.Show("Producto registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarOrdenExistente();
            }
            else
            {
                MessageBox.Show("Error al registrado el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dataGridProductosRegistrados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridProductosRegistrados.Rows[e.RowIndex];
                _ordenDetalleVentaID = Convert.ToInt32(row.Cells[0].Value);

                if (e.ColumnIndex == 7)
                {
                    DialogResult resultado = MessageBox.Show("Eliminar este producto de la venta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resultado == DialogResult.Yes)
                    {

                        //dataGridProductosRegistrados.Rows.RemoveAt(e.RowIndex);
                        dataGrid_BtnBorrar();
                        CalcularTotalVenta();
                        CargarOrdenExistente();
                    }
                }
                else if (e.ColumnIndex == 8)
                {
                    txtCantidadProducto.Text = row.Cells[3].Value?.ToString() ?? "";
                }
            }
        }

        private void dataGrid_BtnBorrar()
        {
            if (_ordenDetalleVentaID  == 0)
            {
                MessageBox.Show("Por favor, seleccione un item para eliminar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DetalleOrdenVenta detalleOrdenVentaDB = new DetalleOrdenVenta
            {
                ID = _ordenDetalleVentaID
            };

            if (cn_DetalleOrdenVenta.Eliminar(detalleOrdenVentaDB))
            {
                MessageBox.Show("Item eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarOrdenExistente();
            }

        }


        // =======================================================================
        // BOTONES - NO AGREGAMOS BOTON AGREGAR O REGISTRAR, YA ESTA CONTEMPLADO CON EL GRID 1
        // =======================================================================


        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (_ordenDetalleVentaID == 0)
            {
                MessageBox.Show("Por favor, seleccione un producto para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int cantidad = 0;

            if (!string.IsNullOrWhiteSpace(txtCantidadProducto.Text))
            {
                cantidad = int.TryParse(txtCantidadProducto.Text, out int cant) ? cant : 0;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var detalle_Orden = cn_DetalleOrdenVenta.Listar().FirstOrDefault(d => d.ID == _ordenDetalleVentaID);

            if (detalle_Orden == null)
            {
                MessageBox.Show("Detalle de orden no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var producto = cn_Producto.Listar().FirstOrDefault(p => p.Id == detalle_Orden.ProductoID);

            if (producto == null)
            {
                MessageBox.Show("Producto asociado no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal impuestoPorcentaje = cn_Producto.getImpuesto(producto.CategoriaId);


            DetalleOrdenVenta detalleOrdenVenta = new DetalleOrdenVenta
            {
                ID = _ordenDetalleVentaID,
                OrdenVentaID = _ordenVentaID,
                ProductoID = detalle_Orden.ProductoID,
                Cantidad = cantidad,
                PrecioUnitario = producto.PrecioVenta,
                SubTotal = producto.PrecioVenta * cantidad * (1 + (double)(impuestoPorcentaje / 100))
            };

            if (cn_DetalleOrdenVenta.Actualizar(detalleOrdenVenta))
            {
                MessageBox.Show("Producto actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarOrdenExistente();
                CalcularTotalVenta();
            }
            else
            {
                MessageBox.Show("Error al actualizar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnDescartarRegistro_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Descartar todos los cambios y salir?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }

    }
}



//private int getIdSeleccionado()
//{
//    return _ordenVentaID;
//}
