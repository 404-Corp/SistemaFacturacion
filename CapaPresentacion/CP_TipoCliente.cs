using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class CP_TipoCliente : Form
    {
        private CN_TipoCliente cn_TipoCliente = new CN_TipoCliente();
        private int _idSeleccionado = 0;

        public CP_TipoCliente()
        {
            InitializeComponent();
        }

        private void CP_TipoCliente_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            CargarDatos();
            LimpiarFormulario();
        }

        private void CargarDatos()
        {
            var lista = cn_TipoCliente.Listar();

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

            //MessageBox.Show($"Se cargaron {dataGridView1.Rows.Count} registros en el grid");
        }

        private void LimpiarFormulario()
        {
            txtNombreClienteTipo.Text = "";
            txtDescripcion.Text = "";
            _idSeleccionado = 0;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Enabled = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) // se tenia error por referencias no incluidas
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtNombreClienteTipo.Text = row.Cells[1].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells[2].Value?.ToString() ?? "";

                if (row.Cells[0].Value != null)
                {
                    _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                }

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnRegistrar.Enabled = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e) // agregar mas validaciones
        {
            if (string.IsNullOrEmpty(txtNombreClienteTipo.Text) || string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TipoCliente tipoCliente = new TipoCliente
            {
                Nombre = txtNombreClienteTipo.Text,
                Descripcion = txtDescripcion.Text
            };


            if (cn_TipoCliente.Registrar(tipoCliente))
            {
                MessageBox.Show("Tipo de cliente registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarDatos();

            }
            else
            {
                MessageBox.Show("Error al registrar el tipo de cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtNombreClienteTipo.Text) || string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TipoCliente tipoCliente = new TipoCliente
            {
                Id = _idSeleccionado,
                Nombre = txtNombreClienteTipo.Text,
                Descripcion = txtDescripcion.Text
            };

            if (cn_TipoCliente.Actualizar(tipoCliente))
            {
                MessageBox.Show("Tipo de cliente actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarDatos();

            }
            else
            {
                MessageBox.Show("Error al actualizar el tipo de cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TipoCliente tipoCliente = new TipoCliente
            {
                Id = _idSeleccionado
            };

            if (cn_TipoCliente.Eliminar(tipoCliente))
            {
                MessageBox.Show("Tipo de cliente eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarDatos();
            }
            else
            {
                MessageBox.Show("Error al eliminar el tipo de cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
