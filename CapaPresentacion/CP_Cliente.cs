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
    public partial class CP_Cliente : Form
    {
        private CN_Cliente cn_Cliente = new CN_Cliente();
        private int _idSeleccionado = 0;

        public CP_Cliente()
        {
            InitializeComponent();
        }

        private void CP_Cliente_Load(object sender, EventArgs e)
        {
            dataGridCliente.AutoGenerateColumns = false;
            CargarDatos();
            CargarComboBoxTipoCliente();
            CargarComboBoxActivo();
            LimpiarFormulario();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDocumentoIdentidad.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                comboxTipoCliente.SelectedItem == null ||
                comboxActivo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapaEntidad.TipoCliente tipoCliente = (CapaEntidad.TipoCliente)comboxTipoCliente.SelectedItem;
            int tipoClienteId = tipoCliente.Id;

            //MessageBox.Show($"Tipo Cliente seleccionado: {tipoCliente.Nombre} (ID: {tipoCliente.Id})");

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado.Valor;
            string estadoActivo = activo ? "Activo" : "Desactivo"; // creo que esto no lo estoy usando


            //MessageBox.Show($"llega el mensaje?)");
            //MessageBox.Show($"Activo: {activo} (ID: {estadoActivo})");

            Cliente nuevoCliente = new Cliente
            {
                TipoClienteId = tipoClienteId,
                NombreCompleto = txtNombre.Text.Trim(),
                DocumentoIdentidad = txtDocumentoIdentidad.Text.Trim(),
                Email = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                FechaRegistro = DateTime.Now,
                Activo = activo
            };

            if (cn_Cliente.Registrar(nuevoCliente))
            {
                MessageBox.Show("Cliente registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al registrar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Cliente cliente = new Cliente
            {
                Id = _idSeleccionado
            };

            if (cn_Cliente.Delete(cliente))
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

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDocumentoIdentidad.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                comboxTipoCliente.SelectedItem == null ||
                comboxActivo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapaEntidad.TipoCliente tipoCliente = (CapaEntidad.TipoCliente)comboxTipoCliente.SelectedItem;
            int tipoClienteId = tipoCliente.Id;

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado.Valor;
            string estadoActivo = activo ? "Activo" : "Desactivo";


            Cliente nuevoCliente = new Cliente
            {
                Id = _idSeleccionado,
                TipoClienteId = tipoClienteId,
                NombreCompleto = txtNombre.Text.Trim(),
                DocumentoIdentidad = txtDocumentoIdentidad.Text.Trim(),
                Email = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                FechaRegistro = DateTime.Now,
                Activo = activo
            };

            if(cn_Cliente.Update(nuevoCliente))
            {
                MessageBox.Show("Cliente actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Error al actualizar el cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void dataGridCliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 9 && e.RowIndex >= 0) 
            {
                DataGridViewRow row = dataGridCliente.Rows[e.RowIndex];

                
                txtDocumentoIdentidad.Text = row.Cells[2].Value?.ToString() ?? "";
                txtNombre.Text = row.Cells[3].Value?.ToString() ?? "";
                txtCorreo.Text = row.Cells[4].Value?.ToString() ?? "";
                txtTelefono.Text = row.Cells[5].Value?.ToString() ?? "";
                txtDireccion.Text = row.Cells[6].Value?.ToString() ?? "";


                _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);

                var cliente = cn_Cliente.Listar().FirstOrDefault(c => c.Id == _idSeleccionado);
                
                if (cliente != null)
                {
                    for (int i = 0; i < comboxTipoCliente.Items.Count; i++)
                    {
                        TipoCliente item = (TipoCliente)comboxTipoCliente.Items[i];
                        if (item.Id == cliente.TipoClienteId)
                        {
                            comboxTipoCliente.SelectedIndex = i;
                            break;
                        }
                    }
                }

                int activoIndex = row.Cells[8].Value?.ToString() == "Activo" ? 0 : 1;

                comboxActivo.SelectedIndex = activoIndex;

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnRegistrar.Enabled = false;

            }
        }


        private void CargarDatos()
        {
            var lista = cn_Cliente.Listar();
            dataGridCliente.Rows.Clear();
            foreach (var item in lista)
            {
                //MessageBox.Show($"{cn_Cliente.getTipoCliente((int)item.TipoClienteId)} y {item.TipoClienteId.GetType}");
                dataGridCliente.Rows.Add(
                    item.Id,
                    cn_Cliente.getTipoCliente(item.TipoClienteId),
                    item.DocumentoIdentidad,
                    item.NombreCompleto,
                    item.Email,
                    item.Telefono,
                    item.Direccion,
                    item.FechaRegistro,
                    item.Activo ? "Activo" : "Desactivo",
                    "Editar"
                );
            }
        }


        private void CargarComboBoxTipoCliente()
        {
            comboxActivo.Items.Clear();
            CN_TipoCliente cn_TipoCliente = new CN_TipoCliente();
            var listaTipoCliente = cn_TipoCliente.Listar();

            comboxTipoCliente.DataSource = listaTipoCliente;
            comboxTipoCliente.DisplayMember = "Nombre";
            comboxTipoCliente.ValueMember = "Id";

            if (comboxTipoCliente.Items.Count > 0)
            {
                comboxTipoCliente.SelectedIndex = 0;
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

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            comboxTipoCliente.SelectedIndex = 0;
            txtDocumentoIdentidad.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
            comboxActivo.SelectedIndex = 0;


            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Enabled = true;
        }

    }
}
