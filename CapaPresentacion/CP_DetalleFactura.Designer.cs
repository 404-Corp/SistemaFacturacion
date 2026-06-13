namespace CapaPresentacion
{
    partial class CP_DetalleFactura
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnPDF = new Button();
            label2 = new Label();
            comboxEstado = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            comboxPago = new ComboBox();
            txtNumFactura = new TextBox();
            txtFecha = new TextBox();
            txtCliente = new TextBox();
            txtOrganizacion = new TextBox();
            txtOrdenVenta = new TextBox();
            txtRUC = new TextBox();
            dataGrid_DetalleFactura = new DataGridView();
            id_detalle_factura = new DataGridViewTextBoxColumn();
            factura_id = new DataGridViewTextBoxColumn();
            detalle_orden_id = new DataGridViewTextBoxColumn();
            porcentaje_impuesto = new DataGridViewTextBoxColumn();
            producto_id = new DataGridViewTextBoxColumn();
            cantidad = new DataGridViewTextBoxColumn();
            precio_unitario = new DataGridViewTextBoxColumn();
            monto_impuesto = new DataGridViewTextBoxColumn();
            total = new DataGridViewTextBoxColumn();
            txtCostoBase = new TextBox();
            label13 = new Label();
            txtImpuestoAplicado = new TextBox();
            label14 = new Label();
            txtTotal = new TextBox();
            label11 = new Label();
            btnGuardar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGrid_DetalleFactura).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Navy;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Variable Small", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1008, 58);
            label1.TabIndex = 0;
            label1.Text = "Detalle de Factura";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPDF
            // 
            btnPDF.BackColor = Color.Red;
            btnPDF.ForeColor = SystemColors.ControlLightLight;
            btnPDF.Location = new Point(836, 21);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(94, 23);
            btnPDF.TabIndex = 1;
            btnPDF.Text = "Generar PDF";
            btnPDF.UseVisualStyleBackColor = false;
            btnPDF.Visible = false;
            btnPDF.Click += btnPDF_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Navy;
            label2.Font = new Font("Segoe UI Variable Small", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(538, 18);
            label2.Name = "label2";
            label2.Size = new Size(75, 26);
            label2.TabIndex = 2;
            label2.Text = "Estado:";
            // 
            // comboxEstado
            // 
            comboxEstado.Enabled = false;
            comboxEstado.FormattingEnabled = true;
            comboxEstado.Location = new Point(619, 21);
            comboxEstado.Name = "comboxEstado";
            comboxEstado.Size = new Size(151, 23);
            comboxEstado.TabIndex = 3;
            // 
            // label3
            // 
            label3.BackColor = Color.DarkCyan;
            label3.Dock = DockStyle.Left;
            label3.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 58);
            label3.Name = "label3";
            label3.Size = new Size(243, 431);
            label3.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkCyan;
            label4.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(16, 69);
            label4.Name = "label4";
            label4.Size = new Size(147, 26);
            label4.TabIndex = 5;
            label4.Text = "Numero Factura";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkCyan;
            label5.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(16, 124);
            label5.Name = "label5";
            label5.Size = new Size(61, 26);
            label5.TabIndex = 6;
            label5.Text = "Fecha";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkCyan;
            label6.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(16, 179);
            label6.Name = "label6";
            label6.Size = new Size(71, 26);
            label6.TabIndex = 7;
            label6.Text = "Cliente";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkCyan;
            label7.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(16, 234);
            label7.Name = "label7";
            label7.Size = new Size(144, 26);
            label7.TabIndex = 8;
            label7.Text = "Orden de Venta";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.DarkCyan;
            label8.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(23, 300);
            label8.Name = "label8";
            label8.Size = new Size(54, 26);
            label8.TabIndex = 9;
            label8.Text = "Pago";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkCyan;
            label9.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(12, 355);
            label9.Name = "label9";
            label9.Size = new Size(125, 26);
            label9.TabIndex = 10;
            label9.Text = "Organizacion";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkCyan;
            label10.Font = new Font("Segoe UI Variable Text", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(12, 410);
            label10.Name = "label10";
            label10.Size = new Size(48, 26);
            label10.TabIndex = 11;
            label10.Text = "RUC";
            // 
            // comboxPago
            // 
            comboxPago.FormattingEnabled = true;
            comboxPago.Location = new Point(12, 329);
            comboxPago.Name = "comboxPago";
            comboxPago.Size = new Size(184, 23);
            comboxPago.TabIndex = 12;
            // 
            // txtNumFactura
            // 
            txtNumFactura.Enabled = false;
            txtNumFactura.Location = new Point(12, 98);
            txtNumFactura.Name = "txtNumFactura";
            txtNumFactura.Size = new Size(184, 23);
            txtNumFactura.TabIndex = 13;
            // 
            // txtFecha
            // 
            txtFecha.Enabled = false;
            txtFecha.Location = new Point(12, 153);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(184, 23);
            txtFecha.TabIndex = 14;
            // 
            // txtCliente
            // 
            txtCliente.Enabled = false;
            txtCliente.Location = new Point(12, 208);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(184, 23);
            txtCliente.TabIndex = 15;
            // 
            // txtOrganizacion
            // 
            txtOrganizacion.Enabled = false;
            txtOrganizacion.Location = new Point(12, 384);
            txtOrganizacion.Name = "txtOrganizacion";
            txtOrganizacion.Size = new Size(184, 23);
            txtOrganizacion.TabIndex = 16;
            // 
            // txtOrdenVenta
            // 
            txtOrdenVenta.Enabled = false;
            txtOrdenVenta.Location = new Point(12, 263);
            txtOrdenVenta.Name = "txtOrdenVenta";
            txtOrdenVenta.Size = new Size(184, 23);
            txtOrdenVenta.TabIndex = 17;
            // 
            // txtRUC
            // 
            txtRUC.Enabled = false;
            txtRUC.Location = new Point(12, 439);
            txtRUC.Name = "txtRUC";
            txtRUC.Size = new Size(184, 23);
            txtRUC.TabIndex = 18;
            // 
            // dataGrid_DetalleFactura
            // 
            dataGrid_DetalleFactura.BackgroundColor = SystemColors.Info;
            dataGrid_DetalleFactura.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_DetalleFactura.Columns.AddRange(new DataGridViewColumn[] { id_detalle_factura, factura_id, detalle_orden_id, porcentaje_impuesto, producto_id, cantidad, precio_unitario, monto_impuesto, total });
            dataGrid_DetalleFactura.Location = new Point(249, 61);
            dataGrid_DetalleFactura.Name = "dataGrid_DetalleFactura";
            dataGrid_DetalleFactura.Size = new Size(750, 291);
            dataGrid_DetalleFactura.TabIndex = 19;
            // 
            // id_detalle_factura
            // 
            id_detalle_factura.HeaderText = "ID Detalle Factura";
            id_detalle_factura.Name = "id_detalle_factura";
            id_detalle_factura.Visible = false;
            // 
            // factura_id
            // 
            factura_id.HeaderText = "Factura ID";
            factura_id.Name = "factura_id";
            factura_id.Visible = false;
            // 
            // detalle_orden_id
            // 
            detalle_orden_id.HeaderText = "Detalle Orden ID";
            detalle_orden_id.Name = "detalle_orden_id";
            // 
            // porcentaje_impuesto
            // 
            porcentaje_impuesto.HeaderText = "Porcentaje Impuesto";
            porcentaje_impuesto.Name = "porcentaje_impuesto";
            // 
            // producto_id
            // 
            producto_id.HeaderText = "Producto";
            producto_id.Name = "producto_id";
            // 
            // cantidad
            // 
            cantidad.HeaderText = "Cantidad";
            cantidad.Name = "cantidad";
            // 
            // precio_unitario
            // 
            precio_unitario.HeaderText = "Precio Unitario";
            precio_unitario.Name = "precio_unitario";
            // 
            // monto_impuesto
            // 
            monto_impuesto.HeaderText = "Monto del Impuesto";
            monto_impuesto.Name = "monto_impuesto";
            // 
            // total
            // 
            total.HeaderText = "Total";
            total.Name = "total";
            // 
            // txtCostoBase
            // 
            txtCostoBase.Enabled = false;
            txtCostoBase.Location = new Point(816, 385);
            txtCostoBase.Name = "txtCostoBase";
            txtCostoBase.Size = new Size(184, 23);
            txtCostoBase.TabIndex = 23;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(641, 356);
            label13.Name = "label13";
            label13.Size = new Size(169, 25);
            label13.TabIndex = 20;
            label13.Text = "Impuesto Aplicado";
            // 
            // txtImpuestoAplicado
            // 
            txtImpuestoAplicado.Enabled = false;
            txtImpuestoAplicado.Location = new Point(816, 356);
            txtImpuestoAplicado.Name = "txtImpuestoAplicado";
            txtImpuestoAplicado.Size = new Size(184, 23);
            txtImpuestoAplicado.TabIndex = 21;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(706, 385);
            label14.Name = "label14";
            label14.Size = new Size(104, 25);
            label14.TabIndex = 22;
            label14.Text = "Costo Base";
            // 
            // txtTotal
            // 
            txtTotal.Enabled = false;
            txtTotal.HideSelection = false;
            txtTotal.Location = new Point(816, 416);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(184, 23);
            txtTotal.TabIndex = 25;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(756, 416);
            label11.Name = "label11";
            label11.Size = new Size(54, 25);
            label11.TabIndex = 24;
            label11.Text = "Total";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Lime;
            btnGuardar.ForeColor = SystemColors.ActiveCaptionText;
            btnGuardar.Location = new Point(279, 406);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(95, 41);
            btnGuardar.TabIndex = 26;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.ForeColor = SystemColors.ControlLightLight;
            btnSalir.Location = new Point(414, 406);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(95, 41);
            btnSalir.TabIndex = 27;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click_1;
            // 
            // CP_DetalleFactura
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1008, 489);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardar);
            Controls.Add(txtTotal);
            Controls.Add(label11);
            Controls.Add(txtCostoBase);
            Controls.Add(label14);
            Controls.Add(txtImpuestoAplicado);
            Controls.Add(label13);
            Controls.Add(dataGrid_DetalleFactura);
            Controls.Add(txtRUC);
            Controls.Add(txtOrdenVenta);
            Controls.Add(txtOrganizacion);
            Controls.Add(txtCliente);
            Controls.Add(txtFecha);
            Controls.Add(txtNumFactura);
            Controls.Add(comboxPago);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(comboxEstado);
            Controls.Add(label2);
            Controls.Add(btnPDF);
            Controls.Add(label1);
            Name = "CP_DetalleFactura";
            Text = "CP_DetalleFactura";
            Load += CP_DetalleFactura_Load;
            ((System.ComponentModel.ISupportInitialize)dataGrid_DetalleFactura).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnPDF;
        private Label label2;
        private ComboBox comboxEstado;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private ComboBox comboxPago;
        private TextBox txtNumFactura;
        private TextBox txtFecha;
        private TextBox txtCliente;
        private TextBox txtOrganizacion;
        private TextBox txtOrdenVenta;
        private TextBox txtRUC;
        private DataGridView dataGrid_DetalleFactura;
        private DataGridViewTextBoxColumn id_detalle_factura;
        private DataGridViewTextBoxColumn factura_id;
        private DataGridViewTextBoxColumn detalle_orden_id;
        private DataGridViewTextBoxColumn porcentaje_impuesto;
        private DataGridViewTextBoxColumn producto_id;
        private DataGridViewTextBoxColumn cantidad;
        private DataGridViewTextBoxColumn precio_unitario;
        private DataGridViewTextBoxColumn monto_impuesto;
        private DataGridViewTextBoxColumn total;
        private TextBox txtCostoBase;
        private Label label13;
        private TextBox txtImpuestoAplicado;
        private Label label14;
        private TextBox txtTotal;
        private Label label11;
        private Button btnGuardar;
        private Button btnSalir;
    }
}