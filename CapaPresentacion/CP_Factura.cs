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
    public partial class CP_Factura : Form
    {
        private CN_Factura cn_Factura = new CN_Factura();
        private CN_Cliente cn_Cliente = new CN_Cliente();
        private CN_TipoPago cn_TipoPago = new CN_TipoPago();
        private CN_Organizacion cn_Organizacion = new CN_Organizacion();
        private int _idSeleccionado = 0;

        public CP_Factura()
        {
            InitializeComponent();
        }

        private void CP_Factura_Load(object sender, EventArgs e)
        {
            dataGrid_FacturaDatos.AutoGenerateColumns = false;
            CargarDatos();
            BotonesActivar();
        }

        private void CargarDatos()
        {
            var lista = cn_Factura.Listar();
            dataGrid_FacturaDatos.Rows.Clear();

            foreach (var item in lista)
            {
                dataGrid_FacturaDatos.Rows.Add(
                    item.ID,
                    item.NumeroFactura,
                    item.FechaEmision,
                    cn_Cliente.getNombreCliente(item.ClienteID),
                    cn_TipoPago.getNombreTipoPago(item.TipoPagoID),
                    cn_Organizacion.getNombreOrganizacion(item.OrganizacionID),
                    item.Estado,
                    item.Total,
                    "Seleccionar"
                );
            }
        }

        private void BotonesActivar()
        {
            btnAprobar.Enabled = (_idSeleccionado != 0);
            btnModificar.Enabled = (_idSeleccionado != 0);
            btnEliminar.Enabled = (_idSeleccionado != 0);
        }

        private void btnRevisarDetalle_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una factura para ver sus detalles.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CP_DetalleFactura formDetalleFactura = new CP_DetalleFactura(_idSeleccionado);
            formDetalleFactura.Show();
            formDetalleFactura.FormClosing += frm_closing;
            this.Hide();
        }

        private void frm_closing(object sender, FormClosingEventArgs e)
        {
            this.Show();
            CargarDatos();
        }

        private void btnAprobar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una factura para aprobar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show($"¿Aprobar la factura seleccionada? Esto cambiará su estado a 'pagada'.", "Confirmar Aprobación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                var facturas = cn_Factura.Listar();
                var factura = facturas.FirstOrDefault(f => f.ID == _idSeleccionado);

                if (factura != null)
                {
                    factura.Estado = "pagada";

                    if (cn_Factura.Actualizar(factura))
                    {
                        MessageBox.Show("Factura aprobada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                        _idSeleccionado = 0;
                        BotonesActivar();
                    }
                    else
                    {
                        MessageBox.Show("Error al aprobar la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una factura para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Factura factura = new Factura
            {
                ID = _idSeleccionado
            };

            if (cn_Factura.Eliminar(factura))
            {
                MessageBox.Show("Factura eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                _idSeleccionado = 0;
                BotonesActivar();
            }
            else
            {
                MessageBox.Show("Error al eliminar la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGrid_FacturaDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 8 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGrid_FacturaDatos.Rows[e.RowIndex];
                _idSeleccionado = Convert.ToInt32(row.Cells[0].Value);
                BotonesActivar();

                MessageBox.Show($"Factura seleccionada: {row.Cells[1].Value}", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtIdFactura.Text = row.Cells[1].Value?.ToString();

            }
        }





        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una factura para modificar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CP_DetalleFactura formDetalleFactura = new CP_DetalleFactura(_idSeleccionado);
            formDetalleFactura.Show();
            formDetalleFactura.FormClosing += frm_closing;
            this.Hide();
        }


    }
}
