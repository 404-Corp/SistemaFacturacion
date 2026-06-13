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
    public partial class CP_Producto : Form
    {

        private int _idSeleccionado = 0;
        private CN_Producto cn_Producto = new CN_Producto();

        public CP_Producto()
        {
            InitializeComponent();
        }

        private void CP_Producto_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            CargarDatos();
            CargarComboBoxCategoria();
            CargarComboBoxActivo();
            LimpiarFormulario();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                string.IsNullOrWhiteSpace(txtPrecioVenta.Text) ||
                string.IsNullOrWhiteSpace(txtStockActual.Text) ||
                string.IsNullOrWhiteSpace(txtStockMinimo.Text) ||
                comboxCategoria.SelectedItem == null ||
                comboxActivo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapaEntidad.Categoria categoria = (CapaEntidad.Categoria)comboxCategoria.SelectedItem;
            int categoriaId = categoria.ID;

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado.Valor;

            // para estos me faltan agregar sus validaciones, pero por ahora los dejo asi para no complicar el codigo
            double precioVenta = double.TryParse(txtPrecioVenta.Text, out double precio) ? precio : 0;
            int stockActual = int.TryParse(txtStockActual.Text, out int stock) ? stock : 0;
            int stockMinimo = int.TryParse(txtStockMinimo.Text, out int minimo) ? minimo : 0;

            Producto nuevoProducto = new Producto
            {
                CategoriaId = categoriaId,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                PrecioVenta = precioVenta,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                Activo = activo,
                FechaCreacion = DateTime.Now
            };

            if (cn_Producto.Registrar(nuevoProducto))
            {
                MessageBox.Show("Producto registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al registrar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un producto para eliminar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult resultado = MessageBox.Show("¿Está seguro de que desea eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Producto producto = new Producto
                {
                    Id = _idSeleccionado
                };

                if (cn_Producto.Eliminar(producto))
                {
                    MessageBox.Show("Producto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un producto para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                string.IsNullOrWhiteSpace(txtPrecioVenta.Text) ||
                string.IsNullOrWhiteSpace(txtStockActual.Text) ||
                string.IsNullOrWhiteSpace(txtStockMinimo.Text) ||
                comboxCategoria.SelectedItem == null ||
                comboxActivo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapaEntidad.Categoria categoria = (CapaEntidad.Categoria)comboxCategoria.SelectedItem;
            int categoriaId = categoria.ID;

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado.Valor;

            // para estos me faltan agregar sus validaciones, pero por ahora los dejo asi para no complicar el codigo
            double precioVenta = double.TryParse(txtPrecioVenta.Text, out double precio) ? precio : 0;
            int stockActual = int.TryParse(txtStockActual.Text, out int stock) ? stock : 0;
            int stockMinimo = int.TryParse(txtStockMinimo.Text, out int minimo) ? minimo : 0;

            Producto producto = new Producto
            {
                Id = _idSeleccionado,
                CategoriaId = categoriaId,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                PrecioVenta = precioVenta,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                Activo = activo
            };

            if (cn_Producto.Actualizar(producto))
            {
                MessageBox.Show("Producto actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al actualizar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 9 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtNombre.Text = row.Cells[1].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells[3].Value?.ToString() ?? "";
                txtPrecioVenta.Text = row.Cells[4].Value?.ToString() ?? "";
                txtStockActual.Text = row.Cells[5].Value?.ToString() ?? "";
                txtStockMinimo.Text = row.Cells[6].Value?.ToString() ?? "";

                _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);

                var producto = cn_Producto.Listar().FirstOrDefault(p => p.Id == _idSeleccionado);

                if (producto != null)
                {
                    for (int i = 0; i < comboxCategoria.Items.Count; i++)
                    {
                        CapaEntidad.Categoria item = (CapaEntidad.Categoria)comboxCategoria.Items[i];
                        if (item.ID == producto.CategoriaId)
                        {
                            comboxCategoria.SelectedIndex = i;
                            break;
                        }
                    }
                }

                int activoIndex = row.Cells[7].Value?.ToString() == "Activo" ? 0 : 1;
                comboxActivo.SelectedIndex = activoIndex;

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnRegistrar.Enabled = false;
            }
        }

        private void CargarDatos()
        {
            var lista = cn_Producto.Listar();
            dataGridView1.Rows.Clear();
            foreach (var item in lista)
            {
                dataGridView1.Rows.Add(
                    item.Id,
                    item.Nombre,
                    cn_Producto.getNombreCategoria(item.CategoriaId),
                    item.Descripcion,
                    item.PrecioVenta,
                    item.StockActual,
                    item.StockMinimo,
                    item.Activo ? "Activo" : "Desactivo",
                    item.FechaCreacion,
                    "Editar"
                );
            }
        }


        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtPrecioVenta.Text = "";
            txtStockActual.Text = "";
            txtStockMinimo.Text = "";

            if (comboxCategoria.Items.Count > 0)
                comboxCategoria.SelectedIndex = 0;

            comboxActivo.SelectedIndex = 0;

            _idSeleccionado = 0;

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Enabled = true;
        }


        private void CargarComboBoxCategoria()
        {
            CN_Categoria cn_Categoria = new CN_Categoria();
            var listaCategorias = cn_Categoria.Listar();

            comboxCategoria.DataSource = listaCategorias;
            comboxCategoria.DisplayMember = "Nombre";
            comboxCategoria.ValueMember = "ID";

            if (comboxCategoria.Items.Count > 0)
            {
                comboxCategoria.SelectedIndex = 0;
            }
        }

        private void CargarComboBoxActivo()
        {
            comboxActivo.Items.Clear();
            comboxActivo.Items.Add(new { Texto = "Activo", Valor = true });
            comboxActivo.Items.Add(new { Texto = "Desactivo", Valor = false });

            comboxActivo.DisplayMember = "Texto";
            comboxActivo.ValueMember = "Valor";

            comboxActivo.SelectedIndex = 0;
        }



    }
}
