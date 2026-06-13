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
    public partial class CP_TipoPago : Form
    {
        private CN_TipoPago cn_TipoPago = new CN_TipoPago();
        private int _idSeleccionado = 0;

        public CP_TipoPago()
        {
            InitializeComponent();
        }

        private void CP_TipoPago_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            CargarDatos();
            LimpiarFormulario();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de pago para eliminar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // aqui se agrega algo nuevo, tipo exp para confirmar la eliminacion - debo de agregarlo en las otras vistas tambien y termianr las validaciones
            DialogResult resultado = MessageBox.Show("¿Está seguro de que desea eliminar este tipo de pago?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                TipoPago tipoPago = new TipoPago
                {
                    Id = _idSeleccionado
                };

                if (cn_TipoPago.Eliminar(tipoPago))
                {
                    MessageBox.Show("Tipo de pago eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el tipo de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePago.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TipoPago nuevoTipoPago = new TipoPago
            {
                Nombre = txtNombrePago.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            if (cn_TipoPago.Registrar(nuevoTipoPago))
            {
                MessageBox.Show("Tipo de pago registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al registrar el tipo de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de pago para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombrePago.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TipoPago tipoPago = new TipoPago
            {
                Id = _idSeleccionado,
                Nombre = txtNombrePago.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            if (cn_TipoPago.Actualizar(tipoPago))
            {
                MessageBox.Show("Tipo de pago actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al actualizar el tipo de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtNombrePago.Text = row.Cells[1].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells[2].Value?.ToString() ?? "";

                _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnRegistrar.Enabled = false;
            }
        }


        private void LimpiarFormulario()
        {
            txtNombrePago.Text = "";
            txtDescripcion.Text = "";
            _idSeleccionado = 0;

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Enabled = true;
        }


        private void CargarDatos()
        {
            var lista = cn_TipoPago.Listar();
            dataGridView1.Rows.Clear();
            foreach (var item in lista)
            {
                dataGridView1.Rows.Add(
                    item.Id,
                    item.Nombre,
                    item.Descripcion,
                    "Editar"
                );
            }
        }

    }
}
