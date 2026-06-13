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
    public partial class CP_OrdenVenta : Form
    {
        private CN_Factura cn_Factura = new CN_Factura();
        private CN_TipoPago cn_TipoPago = new CN_TipoPago();
        private CN_Organizacion cn_Organizacion = new CN_Organizacion();
        private CN_DetalleOrdenVenta cn_DetalleOrdenVenta = new CN_DetalleOrdenVenta();
        private CN_Producto cn_Producto = new CN_Producto();
        private CN_DetalleFactura cn_DetalleFactura = new CN_DetalleFactura();

        private int _idSeleccionado = 0;
        private CN_OrdenVenta cn_OrdenVenta = new CN_OrdenVenta();

        public CP_OrdenVenta()
        {
            InitializeComponent();
        }

        private void CP_OrdenVenta_Load(object sender, EventArgs e)
        {
            dataGrid_OrdenVenta.AutoGenerateColumns = false;
            CargarDatos();
            BotonesActivar();
        }

        private void btnCrearOrdenVenta_Click(object sender, EventArgs e)
        {
            CP_DetalleOrdenVenta formDetalleOrdenVenta = new CP_DetalleOrdenVenta(0);
            formDetalleOrdenVenta.Show();
            this.Hide();

            formDetalleOrdenVenta.FormClosing += frm_closing;

        }

        private void frm_closing(object sender, FormClosingEventArgs e) // anidarlo a un boton para que redirija al login - pero sera en el futuro, ahora no, ignorar
        {
            this.Show();
        }

        private void btnEliminarOrdenVenta_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una orden para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OrdenVenta orden = new OrdenVenta
            {
                Id = _idSeleccionado
            };

            if (cn_OrdenVenta.Eliminar(orden))
            {
                MessageBox.Show("Orden eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                _idSeleccionado = 0;
            }
            else
            {
                MessageBox.Show("Error al eliminar la orden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizarOrdenVenta_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una orden para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CP_DetalleOrdenVenta formDetalleOrdenVenta = new CP_DetalleOrdenVenta(_idSeleccionado);
            formDetalleOrdenVenta.Show();
            this.Hide();

            formDetalleOrdenVenta.FormClosing += frm_closing;
        }

        private void btnAprobarOrdenVenta_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione una orden para aprobar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show($"¿Aprobar la orden N° {_idSeleccionado}? Esto cambiará su estado a 'completada' y generará una factura.", "Confirmar Aprobación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                var ordenes = cn_OrdenVenta.Listar();
                var orden = ordenes.FirstOrDefault(o => o.Id == _idSeleccionado);

                if (orden != null)
                {
                    orden.Estado = "completada";

                    if (cn_OrdenVenta.Actualizar(orden))
                    {
                        MessageBox.Show("Orden aprobada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        var facturaID = GenerarFacturaDesdeOrden(orden);
                        GenerarDetallesFactura(orden, facturaID);

                        CargarDatos();
                        _idSeleccionado = 0;
                    }
                    else
                    {
                        MessageBox.Show("Error al aprobar la orden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private int GenerarFacturaDesdeOrden(OrdenVenta orden)
        {

            //var facturas = cn_Factura.Listar().LastOrDefault();
            // implementar validacinoes para evitar facturas ducplicadas

            var organizaciones = cn_Organizacion.Listar();
            var organizacion = organizaciones.FirstOrDefault();

            if (organizacion == null)
            {
                MessageBox.Show("No se encontró configuración de organización.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }

            var tiposPago = cn_TipoPago.Listar();
            var tipoPago = tiposPago.FirstOrDefault();

            if (tipoPago == null)
            {
                MessageBox.Show("No se encontraron tipos de pago configurados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }

            int nuevoNumero = cn_Factura.Listar().Count + 1;
            string numeroFactura = "FAC-" + nuevoNumero.ToString("D8");

            var detalles = cn_DetalleOrdenVenta.Listar();
            var detallesOrden = detalles.Where(d => d.OrdenVentaID == orden.Id).ToList();
            decimal total = 0;

            foreach (var detalle in detallesOrden)
            {
                total += (decimal)detalle.SubTotal;
            }

            Factura nuevaFactura = new Factura
            {
                NumeroFactura = numeroFactura,
                FechaEmision = DateTime.Now,
                ClienteID = orden.ClienteId,
                OrdenID = orden.Id,
                TipoPagoID = tipoPago.Id,
                OrganizacionID = organizacion.Id,
                Estado = "pendiente",
                Total = total
            };

            if (cn_Factura.Registrar(nuevaFactura))
            {

                var facturas = cn_Factura.Listar().LastOrDefault();

                MessageBox.Show($"Factura {numeroFactura} generada automáticamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return facturas.ID;
            }
            else
            {
                MessageBox.Show("La orden fue aprobada pero hubo error al generar la factura.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
        }

        private void GenerarDetallesFactura(OrdenVenta orden, int facturaID)
        {
            try
            {
                var detallesOrden = cn_DetalleOrdenVenta.Listar().Where(d => d.OrdenVentaID == orden.Id).ToList();

                foreach (var detalle in detallesOrden)
                {

                    var producto = cn_Producto.Listar().FirstOrDefault(p => p.Id == detalle.ProductoID);

                    decimal porcentajeImpuesto = cn_Producto.getImpuesto(producto.CategoriaId);

                    double subtotalSinImpuesto = detalle.PrecioUnitario * detalle.Cantidad;
                    double montoImpuesto = subtotalSinImpuesto * (double)(porcentajeImpuesto / 100);
                    double totalConImpuesto = subtotalSinImpuesto + montoImpuesto;

                    DetalleFactura detalleFactura = new DetalleFactura
                    {
                        FacturaID = facturaID,
                        DetalleOrdenID = detalle.ID,
                        PorcentajeImpuesto = porcentajeImpuesto,
                        MontoImpuesto = (decimal)montoImpuesto,
                        Total = (decimal)totalConImpuesto
                    };

                    cn_DetalleFactura.Registrar(detalleFactura);
                }

                MessageBox.Show("Detalles de factura generados exitosamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar detalles de factura: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGrid_OrdenVenta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex >= 0)
            {
                DataGridViewRow row= dataGrid_OrdenVenta.Rows[e.RowIndex];

                _idSeleccionado = Convert.ToInt32(row.Cells["id"].Value);
                BotonesActivar();

            }
        }

        private void BotonesActivar()
        {
            btnCrearOrdenVenta.Enabled = true;
            btnActualizarOrdenVenta.Enabled = (_idSeleccionado != 0);
            btnAprobarOrdenVenta.Enabled = (_idSeleccionado != 0);
            btnEliminarOrdenVenta.Enabled = (_idSeleccionado != 0);
        }

        private void CargarDatos()
        {
            var lista = cn_OrdenVenta.Listar();
            dataGrid_OrdenVenta.Rows.Clear();

            foreach (var item in lista)
            {
                dataGrid_OrdenVenta.Rows.Add(
                    item.Id, 
                    item.NumeroOrden, 
                    item.FechaCreacion, 
                    cn_OrdenVenta.getNombreCliente(item.ClienteId),
                    item.Estado,
                    "Editar"
                    );
            }
        }

    }
}
