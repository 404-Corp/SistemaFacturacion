using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class CP_Impuesto : Form
    {
        private CN_Impuesto cn_Impuesto = new CN_Impuesto();
        private int _idSeleccionado = 0;

        public CP_Impuesto()
        {
            InitializeComponent();
        }

        private void CP_Impuesto_Load(object sender, EventArgs e)
        {
            dataGridImpuesto.AutoGenerateColumns = false;
            CargarDatos();
            LimpiarFormulario();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreImpuesto.Text) ||
                string.IsNullOrEmpty(txtImpuestoPorcentaje.Text) ||
                string.IsNullOrEmpty(txtDescripcion.Text)
                )
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Impuesto impuesto = new Impuesto
            {
                Nombre = txtNombreImpuesto.Text,
                Descripcion = txtDescripcion.Text,
                Porcentaje = decimal.TryParse(txtImpuestoPorcentaje.Text, out decimal porcentaje) ? porcentaje : 0
            };

            if (cn_Impuesto.Registrar(impuesto))
            {
                MessageBox.Show("Impuesto registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al registrar el impuesto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Impuesto impuesto = new Impuesto
            {
                ID = _idSeleccionado
            };

            if(cn_Impuesto.Eliminar(impuesto))
            {
                MessageBox.Show("Impuesto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al eliminar el impuesto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtNombreImpuesto.Text) ||
                string.IsNullOrEmpty(txtImpuestoPorcentaje.Text) ||
                string.IsNullOrEmpty(txtDescripcion.Text)
                )
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Impuesto impuesto = new Impuesto
            {
                ID = _idSeleccionado,
                Nombre = txtNombreImpuesto.Text,
                Descripcion = txtDescripcion.Text,
                Porcentaje = decimal.TryParse(txtImpuestoPorcentaje.Text, out decimal porcentaje) ? porcentaje : 0
            };

            if(cn_Impuesto.Actualizar(impuesto))
            {
                MessageBox.Show("Impuesto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al actualizar el impuesto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridImpuesto.Rows[e.RowIndex];

                txtNombreImpuesto.Text = row.Cells[1].Value?.ToString() ?? "";
                txtImpuestoPorcentaje.Text = row.Cells[2].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells[3].Value?.ToString() ?? "";

                if (row.Cells[0].Value != null)
                {
                    _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                }

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnRegistrar.Enabled = false;
            }

        }

        private void CargarDatos()
        {
            var lista = cn_Impuesto.Listar();
            dataGridImpuesto.Rows.Clear();

            foreach (var item in lista) 
            {
                dataGridImpuesto.Rows.Add(
                    item.ID, 
                    item.Nombre, 
                    item.Porcentaje, 
                    item.Descripcion,
                    "Editar"
                );
            }
        }

        private void LimpiarFormulario()
        {
            txtNombreImpuesto.Text = "";
            txtImpuestoPorcentaje.Text = "";
            txtDescripcion.Text = "";
            _idSeleccionado = 0;

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Enabled = true;
        }
    }
}
