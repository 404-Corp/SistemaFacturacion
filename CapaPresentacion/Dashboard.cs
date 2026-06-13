namespace CapaPresentacion
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        
        private void ordenDeVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_OrdenVenta formOrdenVenta = new CP_OrdenVenta();
            formOrdenVenta.Show();
            this.Hide();

            formOrdenVenta.FormClosing += frm_closing;
        }

        private void facturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_Factura formFactura = new CP_Factura();
            formFactura.Show();
            this.Hide();

            formFactura.FormClosing += frm_closing;
        }


        private void tipoDeClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_TipoCliente formTipoCliente = new CP_TipoCliente();
            formTipoCliente.Show();
            this.Hide();

            formTipoCliente.FormClosing += frm_closing;

        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_Producto formProducto = new CP_Producto();
            formProducto.Show();
            this.Hide();

            formProducto.FormClosing += frm_closing;

        }

        private void categoriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_Categoria formCategoria = new CP_Categoria();
            formCategoria.Show();
            this.Hide();

            formCategoria.FormClosing += frm_closing;
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_Cliente formCliente = new CP_Cliente();
            formCliente.Show();
            this.Hide();

            formCliente.FormClosing += frm_closing;
        }

        private void tipoDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_TipoPago formTipoPago = new CP_TipoPago();
            formTipoPago.Show();
            this.Hide();

            formTipoPago.FormClosing += frm_closing;
        }


        private void impuestoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_Impuesto formImpuesto = new CP_Impuesto();
            formImpuesto.Show();
            this.Hide();


            formImpuesto.FormClosing += frm_closing;

        }

        private void frm_closing(object sender, FormClosingEventArgs e) // anidarlo a un boton para que redirija al login - ahora mismo todo es con X
        {
            this.Show();
        }

        private void organizacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CP_Organizacion formOrganizacion = new CP_Organizacion();
            formOrganizacion.Show(); 
            this.Hide();

            formOrganizacion.FormClosing += frm_closing;
        }
    }
}



//private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
//{

//}