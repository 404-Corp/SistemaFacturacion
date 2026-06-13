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
    public partial class CP_DetalleFactura : Form
    {
        private CN_Factura cn_Factura = new CN_Factura();
        private CN_DetalleFactura cn_DetalleFactura = new CN_DetalleFactura();
        private CN_Cliente cn_Cliente = new CN_Cliente();
        private CN_TipoPago cn_TipoPago = new CN_TipoPago();
        private CN_Organizacion cn_Organizacion = new CN_Organizacion();
        private CN_Producto cn_Producto = new CN_Producto();
        private CN_DetalleOrdenVenta cn_DetalleOrdenVenta = new CN_DetalleOrdenVenta();

        private int _facturaID = 0;

        public CP_DetalleFactura(int facturaID)
        {
            InitializeComponent();
            _facturaID = facturaID;
        }

        private void CP_DetalleFactura_Load(object sender, EventArgs e)
        {
            dataGrid_DetalleFactura.AutoGenerateColumns = false;
            CargarComboBoxEstado();
            CargarComboBoxPago();
            CargarDatosFactura();
            CargarDetallesFactura();
            CalcularTotales();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_facturaID == 0)
            {
                MessageBox.Show("No hay factura seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var facturas = cn_Factura.Listar();
            var factura = facturas.FirstOrDefault(f => f.ID == _facturaID);

            if (factura != null)
            {
                dynamic estadoSeleccion = comboxEstado.SelectedItem;
                factura.Estado = estadoSeleccion.Valor;

                TipoPago pagoSeleccion = (TipoPago)comboxPago.SelectedItem;
                factura.TipoPagoID = pagoSeleccion.Id;

                if (cn_Factura.Actualizar(factura))
                {
                    MessageBox.Show("Factura actualizada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatosFactura();
                }
                else
                {
                    MessageBox.Show("Error al actualizar la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No lo termine xd", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        


        private void CargarComboBoxEstado()
        {
            comboxEstado.Items.Clear();
            comboxEstado.Items.Add(new { Texto = "Pendiente", Valor = "pendiente" });
            comboxEstado.Items.Add(new { Texto = "Pagada", Valor = "pagada" });
            comboxEstado.Items.Add(new { Texto = "Anulada", Valor = "anulada" });

            comboxEstado.DisplayMember = "Texto";
            comboxEstado.ValueMember = "Valor";
        }

        private void CargarComboBoxPago()
        {
            var listaPagos = cn_TipoPago.Listar();

            comboxPago.DataSource = listaPagos;
            comboxPago.DisplayMember = "Nombre";
            comboxPago.ValueMember = "Id";
        }

        private void CargarDatosFactura()
        {
            var facturas = cn_Factura.Listar();
            var factura = facturas.FirstOrDefault(f => f.ID == _facturaID);

            if (factura != null)
            {
                txtNumFactura.Text = factura.NumeroFactura;
                txtFecha.Text = factura.FechaEmision.ToString("dd/MM/yyyy");
                txtCliente.Text = cn_Cliente.getNombreCliente(factura.ClienteID);
                txtOrdenVenta.Text = factura.OrdenID.ToString();
                txtOrganizacion.Text = cn_Organizacion.getNombreOrganizacion(factura.OrganizacionID);
                txtRUC.Text = cn_Organizacion.getNumeroIdentificacion(factura.OrganizacionID);

                for (int i = 0; i < comboxEstado.Items.Count; i++)
                {
                    dynamic item = comboxEstado.Items[i];
                    if (item.Valor == factura.Estado)
                    {
                        comboxEstado.SelectedIndex = i;
                        break;
                    }
                }

                for (int i = 0; i < comboxPago.Items.Count; i++)
                {
                    TipoPago item = (TipoPago)comboxPago.Items[i];
                    if (item.Id == factura.TipoPagoID)
                    {
                        comboxPago.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void CargarDetallesFactura()
        {
            var detalles = cn_DetalleFactura.Listar();

            //MessageBox.Show($"Total de detalles en DetalleFactura: {detalles.Count}");

            var detallesFactura = detalles.Where(d => d.FacturaID == _facturaID).ToList();

            //MessageBox.Show($"Detalles para factura ID {_facturaID}: {detallesFactura.Count}");

            dataGrid_DetalleFactura.Rows.Clear();

            if (detallesFactura.Count == 0)
            {
                MessageBox.Show("No hay detalles registrados para esta factura.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var item in detallesFactura)
            {
                var detalleOrden = cn_DetalleOrdenVenta.Listar().FirstOrDefault(d => d.ID == item.DetalleOrdenID);

                var producto = cn_Producto.Listar().FirstOrDefault(p => p.Id == detalleOrden.ProductoID);

                dataGrid_DetalleFactura.Rows.Add(
                    item.ID,
                    item.FacturaID,
                    item.DetalleOrdenID,
                    item.PorcentajeImpuesto,
                    producto.Nombre,
                    detalleOrden.Cantidad,
                    detalleOrden.PrecioUnitario,
                    item.MontoImpuesto,
                    item.Total
                );
            }

            CalcularTotales();
        }

        private void CalcularTotales()
        {
            double costoBase = 0;
            double totalImpuesto = 0;
            double totalGeneral = 0;

            foreach (DataGridViewRow row in dataGrid_DetalleFactura.Rows)
            {
                if (row.Cells[5].Value != null && row.Cells[6].Value != null) 
                {
                    double cantidad = Convert.ToDouble(row.Cells[5].Value);
                    double precioUnitario = Convert.ToDouble(row.Cells[6].Value);
                    double subtotal = cantidad * precioUnitario;

                    costoBase += subtotal;
                    totalImpuesto += Convert.ToDouble(row.Cells[7].Value);
                    totalGeneral += Convert.ToDouble(row.Cells[8].Value);
                }
            }

            txtCostoBase.Text = costoBase.ToString("0.00");
            txtImpuestoAplicado.Text = totalImpuesto.ToString("0.00");
            txtTotal.Text = totalGeneral.ToString("0.00");
        }






    }
}
