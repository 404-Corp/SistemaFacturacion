namespace CapaPresentacion
{
    partial class Dashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cabezeraMenu = new Label();
            categoriaToolStripMenuItem = new ToolStripMenuItem();
            productoToolStripMenuItem = new ToolStripMenuItem();
            clienteToolStripMenuItem = new ToolStripMenuItem();
            tipoDeClienteToolStripMenuItem = new ToolStripMenuItem();
            tipoDePagoToolStripMenuItem = new ToolStripMenuItem();
            ordenDeVentaToolStripMenuItem = new ToolStripMenuItem();
            facturaToolStripMenuItem = new ToolStripMenuItem();
            impuestoToolStripMenuItem = new ToolStripMenuItem();
            organizacionToolStripMenuItem = new ToolStripMenuItem();
            menuStrip2 = new MenuStrip();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // cabezeraMenu
            // 
            cabezeraMenu.BackColor = SystemColors.Highlight;
            cabezeraMenu.Dock = DockStyle.Top;
            cabezeraMenu.Font = new Font("Segoe UI Symbol", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cabezeraMenu.ForeColor = SystemColors.Control;
            cabezeraMenu.Location = new Point(0, 0);
            cabezeraMenu.Name = "cabezeraMenu";
            cabezeraMenu.Size = new Size(996, 59);
            cabezeraMenu.TabIndex = 0;
            cabezeraMenu.Text = "Sistema de Factura";
            cabezeraMenu.TextAlign = ContentAlignment.MiddleCenter;
            //cabezeraMenu.Click += cabezeraMenu_Click;
            // 
            // categoriaToolStripMenuItem
            // 
            categoriaToolStripMenuItem.BackColor = Color.Blue;
            categoriaToolStripMenuItem.ForeColor = SystemColors.ButtonHighlight;
            categoriaToolStripMenuItem.Name = "categoriaToolStripMenuItem";
            categoriaToolStripMenuItem.Size = new Size(70, 35);
            categoriaToolStripMenuItem.Text = "Categoria";
            categoriaToolStripMenuItem.Click += categoriaToolStripMenuItem_Click;
            // 
            // productoToolStripMenuItem
            // 
            productoToolStripMenuItem.BackColor = Color.FromArgb(64, 0, 0);
            productoToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            productoToolStripMenuItem.Name = "productoToolStripMenuItem";
            productoToolStripMenuItem.Size = new Size(68, 35);
            productoToolStripMenuItem.Text = "Producto";
            productoToolStripMenuItem.Click += productoToolStripMenuItem_Click;
            // 
            // clienteToolStripMenuItem
            // 
            clienteToolStripMenuItem.BackColor = Color.BlueViolet;
            clienteToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            clienteToolStripMenuItem.Size = new Size(56, 35);
            clienteToolStripMenuItem.Text = "Cliente";
            clienteToolStripMenuItem.Click += clienteToolStripMenuItem_Click;
            // 
            // tipoDeClienteToolStripMenuItem
            // 
            tipoDeClienteToolStripMenuItem.BackColor = Color.SaddleBrown;
            tipoDeClienteToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            tipoDeClienteToolStripMenuItem.Name = "tipoDeClienteToolStripMenuItem";
            tipoDeClienteToolStripMenuItem.Size = new Size(99, 35);
            tipoDeClienteToolStripMenuItem.Text = "Tipo de Cliente";
            tipoDeClienteToolStripMenuItem.Click += tipoDeClienteToolStripMenuItem_Click;
            // 
            // tipoDePagoToolStripMenuItem
            // 
            tipoDePagoToolStripMenuItem.BackColor = Color.DarkCyan;
            tipoDePagoToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            tipoDePagoToolStripMenuItem.Name = "tipoDePagoToolStripMenuItem";
            tipoDePagoToolStripMenuItem.Size = new Size(89, 35);
            tipoDePagoToolStripMenuItem.Text = "Tipo de Pago";
            tipoDePagoToolStripMenuItem.Click += tipoDePagoToolStripMenuItem_Click;
            // 
            // ordenDeVentaToolStripMenuItem
            // 
            ordenDeVentaToolStripMenuItem.BackColor = Color.FromArgb(0, 0, 64);
            ordenDeVentaToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            ordenDeVentaToolStripMenuItem.Name = "ordenDeVentaToolStripMenuItem";
            ordenDeVentaToolStripMenuItem.Size = new Size(100, 35);
            ordenDeVentaToolStripMenuItem.Text = "Orden de Venta";
            ordenDeVentaToolStripMenuItem.Click += ordenDeVentaToolStripMenuItem_Click;
            // 
            // facturaToolStripMenuItem
            // 
            facturaToolStripMenuItem.BackColor = Color.Red;
            facturaToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            facturaToolStripMenuItem.Name = "facturaToolStripMenuItem";
            facturaToolStripMenuItem.Size = new Size(58, 35);
            facturaToolStripMenuItem.Text = "Factura";
            facturaToolStripMenuItem.Click += facturaToolStripMenuItem_Click;
            // 
            // impuestoToolStripMenuItem
            // 
            impuestoToolStripMenuItem.BackColor = Color.DarkGoldenrod;
            impuestoToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            impuestoToolStripMenuItem.Name = "impuestoToolStripMenuItem";
            impuestoToolStripMenuItem.Size = new Size(69, 35);
            impuestoToolStripMenuItem.Text = "Impuesto";
            impuestoToolStripMenuItem.Click += impuestoToolStripMenuItem_Click;
            // 
            // organizacionToolStripMenuItem
            // 
            organizacionToolStripMenuItem.BackColor = Color.Blue;
            organizacionToolStripMenuItem.ForeColor = SystemColors.ControlLightLight;
            organizacionToolStripMenuItem.Name = "organizacionToolStripMenuItem";
            organizacionToolStripMenuItem.Size = new Size(89, 35);
            organizacionToolStripMenuItem.Text = "Organizacion";
            organizacionToolStripMenuItem.Click += organizacionToolStripMenuItem_Click;
            // 
            // menuStrip2
            // 
            menuStrip2.AutoSize = false;
            menuStrip2.BackColor = Color.FromArgb(192, 255, 255);
            menuStrip2.Dock = DockStyle.None;
            menuStrip2.Items.AddRange(new ToolStripItem[] { categoriaToolStripMenuItem, productoToolStripMenuItem, clienteToolStripMenuItem, tipoDeClienteToolStripMenuItem, tipoDePagoToolStripMenuItem, ordenDeVentaToolStripMenuItem, facturaToolStripMenuItem, impuestoToolStripMenuItem, organizacionToolStripMenuItem });
            menuStrip2.Location = new Point(0, 59);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(714, 39);
            menuStrip2.TabIndex = 2;
            menuStrip2.Text = "menuStrip2";
            //menuStrip2.ItemClicked += menuStrip2_ItemClicked;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 255);
            ClientSize = new Size(996, 575);
            Controls.Add(cabezeraMenu);
            Controls.Add(menuStrip2);
            Name = "Dashboard";
            Text = "Sistema de Factura";
            Load += Dashboard_Load;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label cabezeraMenu;
        private ToolStripMenuItem categoriaToolStripMenuItem;
        private ToolStripMenuItem productoToolStripMenuItem;
        private ToolStripMenuItem clienteToolStripMenuItem;
        private ToolStripMenuItem tipoDeClienteToolStripMenuItem;
        private ToolStripMenuItem tipoDePagoToolStripMenuItem;
        private ToolStripMenuItem ordenDeVentaToolStripMenuItem;
        private ToolStripMenuItem facturaToolStripMenuItem;
        private ToolStripMenuItem impuestoToolStripMenuItem;
        private ToolStripMenuItem organizacionToolStripMenuItem;
        private MenuStrip menuStrip2;
    }
}
