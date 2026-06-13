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
    public partial class CP_Categoria : Form
    {

        private int _idSeleccionado = 0;
        private CN_Categoria cn_Categoria = new CN_Categoria();

        public CP_Categoria()
        {
            InitializeComponent();
        }


        private void CP_Categoria_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            CargarDatos();
            LimpiarFormulario();
            CargarComboBoxTipoImpuesto();
            CargarComboBoxActivo();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtCategoria.Text = row.Cells[2].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells[3].Value?.ToString() ?? "";

                _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);

                var categoria = cn_Categoria.Listar().FirstOrDefault(c => c.ID == _idSeleccionado);

                if (categoria != null)
                {
                    for (int i = 0; i < comboxTipoImpuesto.Items.Count; i++)
                    {
                        CapaEntidad.Impuesto item = (CapaEntidad.Impuesto)comboxTipoImpuesto.Items[i];
                        if (item.ID == categoria.ImpuestoId)
                        {
                            comboxTipoImpuesto.SelectedIndex = i;
                            break;
                        }
                    }
                }

                int activoIndex = row.Cells[4].Value?.ToString() == "Activo" ? 0 : 1;
                comboxActivo.SelectedIndex = activoIndex;

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnRegistrar.Enabled = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoria.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                comboxTipoImpuesto.SelectedItem == null ||
                comboxActivo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapaEntidad.Impuesto impuesto = (CapaEntidad.Impuesto)comboxTipoImpuesto.SelectedItem;
            int impuestoId = impuesto.ID;

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado.Valor;

            Categoria nuevaCategoria = new Categoria
            {
                ImpuestoId = impuestoId,
                Nombre = txtCategoria.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Activo = activo
            };

            if (cn_Categoria.Registrar(nuevaCategoria))
            {
                MessageBox.Show("Categoría registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
                CargarComboBoxTipoImpuesto();
                CargarComboBoxActivo();
            }
            else
            {
                MessageBox.Show("Error al registrar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un tipo de cliente para actualizar.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Categoria categoria = new Categoria
            {
                ID = _idSeleccionado
            };

            if (cn_Categoria.Eliminar(categoria))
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

            if (string.IsNullOrWhiteSpace(txtCategoria.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                comboxTipoImpuesto.SelectedItem == null ||
                comboxActivo.SelectedItem == null)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CapaEntidad.Impuesto impuesto = (CapaEntidad.Impuesto)comboxTipoImpuesto.SelectedItem;
            int impuestoId = impuesto.ID;

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado.Valor;

            Categoria nuevaCategoria = new Categoria
            {
                ID = impuestoId,
                ImpuestoId = impuestoId,
                Nombre = txtCategoria.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Activo = activo
            };


            if (cn_Categoria.Actualizar(nuevaCategoria))
            {
                MessageBox.Show("Categoría actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                LimpiarFormulario();
                CargarComboBoxTipoImpuesto();
                CargarComboBoxActivo();
            }
            else
            {
                MessageBox.Show("Error al registrar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void CargarDatos()
        {
            var lista = cn_Categoria.Listar();
            dataGridView1.Rows.Clear();
            foreach (var item in lista)
            {
                dataGridView1.Rows.Add(
                    item.ID,
                    cn_Categoria.getNombreImpuesto(item.ImpuestoId),
                    item.Nombre,
                    item.Descripcion,
                    item.Activo ? "Activo" : "Desactivo",
                    "Editar"
                );
            }
        }


        private void LimpiarFormulario()
        {
            txtCategoria.Text = "";
            txtDescripcion.Text = "";

            //comboxTipoImpuesto.Items.Clear();
            //comboxActivo.SelectedIndex = 0;

            _idSeleccionado = 0;

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnRegistrar.Enabled = true;
        }

        private void CargarComboBoxTipoImpuesto()
        {
            //comboxTipoImpuesto.Items.Clear();

            CN_Impuesto cn_Impuesto = new CN_Impuesto();
            var listaImpuestos = cn_Impuesto.Listar();

            //comboxTipoImpuesto.Items.Add(new { Texto = "Seleccione un impuesto", Valor = 0 });  <- para clausulas talves

            comboxTipoImpuesto.DataSource = listaImpuestos;
            comboxTipoImpuesto.DisplayMember = "Nombre";
            comboxTipoImpuesto.ValueMember = "ID";

            if (comboxTipoImpuesto.Items.Count > 0)
            {
                comboxTipoImpuesto.SelectedIndex = 0;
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
