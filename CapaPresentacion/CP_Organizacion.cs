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
    public partial class CP_Organizacion : Form
    {
        private CN_Organizacion cn_Organizacion = new CN_Organizacion();
        private int _idSeleccionado = 0;

        public CP_Organizacion()
        {
            InitializeComponent();
        }

        private void CP_Organizacion_Load(object sender, EventArgs e)
        {
            CargarComboBoxActivo();
            CargarDatos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("No hay datos de organización para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNombre.Text) ||
                string.IsNullOrWhiteSpace(TxtRazonSocial.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("Por favor, complete los campos obligatorios (Nombre, Razón Social, Dirección).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dynamic activoSeleccionado = comboxActivo.SelectedItem;
            bool activo = activoSeleccionado != null ? activoSeleccionado.Valor : true;

            Organizacion organizacion = new Organizacion
            {
                Id = _idSeleccionado,
                Nombre = TxtNombre.Text.Trim(),
                RazonSocial = TxtRazonSocial.Text.Trim(),
                NumeroIdentificacion = txtNumeroIdentificacion.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                CorreoElectronico = txtCorreoElectronico.Text.Trim(),
                Activo = activo
            };

            if (cn_Organizacion.Actualizar(organizacion))
            {
                MessageBox.Show("Datos de la organización actualizados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
            }
            else
            {
                MessageBox.Show("Error al actualizar los datos de la organización.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarComboBoxActivo()
        {
            comboxActivo.Items.Clear();
            comboxActivo.Items.Add(new { Texto = "Activo", Valor = true });
            comboxActivo.Items.Add(new { Texto = "Desactivo", Valor = false });

            comboxActivo.DisplayMember = "Texto";
            comboxActivo.ValueMember = "Valor";
        }

        private void CargarDatos()
        {
            var lista = cn_Organizacion.Listar();

            if (lista != null && lista.Count > 0)
            {
                var org = lista[0];

                _idSeleccionado = org.Id;
                txtID.Text = org.Id.ToString();
                TxtNombre.Text = org.Nombre;
                TxtRazonSocial.Text = org.RazonSocial;
                txtNumeroIdentificacion.Text = org.NumeroIdentificacion;
                txtDireccion.Text = org.Direccion;
                txtTelefono.Text = org.Telefono;
                txtCorreoElectronico.Text = org.CorreoElectronico;

                int activoIndex = org.Activo ? 0 : 1;
                comboxActivo.SelectedIndex = activoIndex;
            }
            else
            {
                MessageBox.Show("No se encontró configuración de organización.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
