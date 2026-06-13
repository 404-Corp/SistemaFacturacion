namespace CapaPresentacion
{
    partial class CP_DetalleOrdenVenta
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
            label2 = new Label();
            label3 = new Label();
            txtNumeroVenta = new TextBox();
            label4 = new Label();
            comboxCliente = new ComboBox();
            dataGridIngresarProducto = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            producto = new DataGridViewTextBoxColumn();
            stock_total = new DataGridViewTextBoxColumn();
            btnSeleccionar = new DataGridViewButtonColumn();
            label5 = new Label();
            txtCantidadProducto = new TextBox();
            dataGridProductosRegistrados = new DataGridView();
            id_detalle = new DataGridViewTextBoxColumn();
            id_orden = new DataGridViewTextBoxColumn();
            id_producto = new DataGridViewTextBoxColumn();
            cantidad_llevar = new DataGridViewTextBoxColumn();
            costo_unitario = new DataGridViewTextBoxColumn();
            impuesto = new DataGridViewTextBoxColumn();
            total = new DataGridViewTextBoxColumn();
            btnEliminar = new DataGridViewButtonColumn();
            btnEditar = new DataGridViewButtonColumn();
            label6 = new Label();
            txtVentaTotal = new TextBox();
            label7 = new Label();
            btnDescartarRegistro = new Button();
            btnGuardarCambios = new Button();
            comboxEstado = new ComboBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridIngresarProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridProductosRegistrados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.MidnightBlue;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Variable Small", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1090, 41);
            label1.TabIndex = 0;
            label1.Text = "Administrar Ventas";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.Teal;
            label2.Dock = DockStyle.Left;
            label2.Location = new Point(0, 41);
            label2.Name = "label2";
            label2.Size = new Size(326, 634);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Teal;
            label3.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(12, 58);
            label3.Name = "label3";
            label3.Size = new Size(138, 21);
            label3.TabIndex = 2;
            label3.Text = "Numero De Venta:";
            // 
            // txtNumeroVenta
            // 
            txtNumeroVenta.Enabled = false;
            txtNumeroVenta.Location = new Point(156, 60);
            txtNumeroVenta.Name = "txtNumeroVenta";
            txtNumeroVenta.Size = new Size(151, 23);
            txtNumeroVenta.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Teal;
            label4.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(12, 87);
            label4.Name = "label4";
            label4.Size = new Size(61, 21);
            label4.TabIndex = 4;
            label4.Text = "Cliente:";
            // 
            // comboxCliente
            // 
            comboxCliente.FormattingEnabled = true;
            comboxCliente.Location = new Point(79, 89);
            comboxCliente.Name = "comboxCliente";
            comboxCliente.Size = new Size(228, 23);
            comboxCliente.TabIndex = 5;
            // 
            // dataGridIngresarProducto
            // 
            dataGridIngresarProducto.BackgroundColor = SystemColors.Info;
            dataGridIngresarProducto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridIngresarProducto.Columns.AddRange(new DataGridViewColumn[] { id, producto, stock_total, btnSeleccionar });
            dataGridIngresarProducto.Location = new Point(12, 193);
            dataGridIngresarProducto.Name = "dataGridIngresarProducto";
            dataGridIngresarProducto.Size = new Size(295, 470);
            dataGridIngresarProducto.TabIndex = 6;
            dataGridIngresarProducto.CellContentClick += dataGridIngresarProducto_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.Visible = false;
            // 
            // producto
            // 
            producto.HeaderText = "Producto";
            producto.Name = "producto";
            // 
            // stock_total
            // 
            stock_total.HeaderText = "Stock";
            stock_total.Name = "stock_total";
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.HeaderText = "";
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Width = 50;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Teal;
            label5.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(12, 123);
            label5.Name = "label5";
            label5.Size = new Size(142, 21);
            label5.TabIndex = 8;
            label5.Text = "Cantidad Producto:";
            // 
            // txtCantidadProducto
            // 
            txtCantidadProducto.Location = new Point(156, 125);
            txtCantidadProducto.Name = "txtCantidadProducto";
            txtCantidadProducto.Size = new Size(151, 23);
            txtCantidadProducto.TabIndex = 7;
            // 
            // dataGridProductosRegistrados
            // 
            dataGridProductosRegistrados.BackgroundColor = SystemColors.Info;
            dataGridProductosRegistrados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridProductosRegistrados.Columns.AddRange(new DataGridViewColumn[] { id_detalle, id_orden, id_producto, cantidad_llevar, costo_unitario, impuesto, total, btnEliminar, btnEditar });
            dataGridProductosRegistrados.Location = new Point(335, 58);
            dataGridProductosRegistrados.Name = "dataGridProductosRegistrados";
            dataGridProductosRegistrados.Size = new Size(743, 358);
            dataGridProductosRegistrados.TabIndex = 10;
            dataGridProductosRegistrados.CellContentClick += dataGridProductosRegistrados_CellContentClick;
            // 
            // id_detalle
            // 
            id_detalle.HeaderText = "ID Detalle";
            id_detalle.Name = "id_detalle";
            id_detalle.Visible = false;
            // 
            // id_orden
            // 
            id_orden.HeaderText = "Orden ID";
            id_orden.Name = "id_orden";
            id_orden.Visible = false;
            // 
            // id_producto
            // 
            id_producto.HeaderText = "Producto";
            id_producto.Name = "id_producto";
            // 
            // cantidad_llevar
            // 
            cantidad_llevar.HeaderText = "Cantidad";
            cantidad_llevar.Name = "cantidad_llevar";
            // 
            // costo_unitario
            // 
            costo_unitario.HeaderText = "Costo Unitario";
            costo_unitario.Name = "costo_unitario";
            // 
            // impuesto
            // 
            impuesto.HeaderText = "Impuesto";
            impuesto.Name = "impuesto";
            // 
            // total
            // 
            total.HeaderText = "Sub Total";
            total.Name = "total";
            // 
            // btnEliminar
            // 
            btnEliminar.HeaderText = "";
            btnEliminar.Name = "btnEliminar";
            // 
            // btnEditar
            // 
            btnEditar.HeaderText = "";
            btnEditar.Name = "btnEditar";
            // 
            // label6
            // 
            label6.BackColor = Color.MidnightBlue;
            label6.Dock = DockStyle.Bottom;
            label6.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(326, 541);
            label6.Name = "label6";
            label6.Size = new Size(764, 134);
            label6.TabIndex = 12;
            // 
            // txtVentaTotal
            // 
            txtVentaTotal.Enabled = false;
            txtVentaTotal.Location = new Point(922, 454);
            txtVentaTotal.Name = "txtVentaTotal";
            txtVentaTotal.Size = new Size(151, 23);
            txtVentaTotal.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Symbol", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(804, 452);
            label7.Name = "label7";
            label7.Size = new Size(112, 25);
            label7.TabIndex = 13;
            label7.Text = "Total Venta:";
            // 
            // btnDescartarRegistro
            // 
            btnDescartarRegistro.BackColor = Color.Red;
            btnDescartarRegistro.ForeColor = SystemColors.ControlLightLight;
            btnDescartarRegistro.Location = new Point(804, 586);
            btnDescartarRegistro.Name = "btnDescartarRegistro";
            btnDescartarRegistro.Size = new Size(154, 28);
            btnDescartarRegistro.TabIndex = 14;
            btnDescartarRegistro.Text = "Descartar Registro";
            btnDescartarRegistro.UseVisualStyleBackColor = false;
            btnDescartarRegistro.Click += btnDescartarRegistro_Click;
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.BackColor = Color.MediumSpringGreen;
            btnGuardarCambios.Location = new Point(480, 586);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new Size(154, 28);
            btnGuardarCambios.TabIndex = 15;
            btnGuardarCambios.Text = "Guardar Cambios";
            btnGuardarCambios.UseVisualStyleBackColor = false;
            btnGuardarCambios.Click += btnGuardarCambios_Click;
            // 
            // comboxEstado
            // 
            comboxEstado.FormattingEnabled = true;
            comboxEstado.Location = new Point(79, 157);
            comboxEstado.Name = "comboxEstado";
            comboxEstado.Size = new Size(228, 23);
            comboxEstado.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Teal;
            label8.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(12, 155);
            label8.Name = "label8";
            label8.Size = new Size(59, 21);
            label8.TabIndex = 16;
            label8.Text = "Estado:";
            // 
            // CP_DetalleOrdenVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1090, 675);
            Controls.Add(comboxEstado);
            Controls.Add(label8);
            Controls.Add(btnGuardarCambios);
            Controls.Add(btnDescartarRegistro);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtVentaTotal);
            Controls.Add(dataGridProductosRegistrados);
            Controls.Add(label5);
            Controls.Add(txtCantidadProducto);
            Controls.Add(dataGridIngresarProducto);
            Controls.Add(comboxCliente);
            Controls.Add(label4);
            Controls.Add(txtNumeroVenta);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_DetalleOrdenVenta";
            Text = "CP_DetalleOrdenVenta";
            Load += CP_DetalleOrdenVenta_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridIngresarProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridProductosRegistrados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNumeroVenta;
        private Label label4;
        private ComboBox comboxCliente;
        private DataGridView dataGridIngresarProducto;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn producto;
        private DataGridViewTextBoxColumn stock_total;
        private DataGridViewButtonColumn btnSeleccionar;
        private Label label5;
        private TextBox txtCantidadProducto;
        private DataGridView dataGridProductosRegistrados;
        private Label label6;
        private TextBox txtVentaTotal;
        private Label label7;
        private Button btnDescartarRegistro;
        private Button btnGuardarCambios;
        private DataGridViewTextBoxColumn id_detalle;
        private DataGridViewTextBoxColumn id_orden;
        private DataGridViewTextBoxColumn id_producto;
        private DataGridViewTextBoxColumn cantidad_llevar;
        private DataGridViewTextBoxColumn costo_unitario;
        private DataGridViewTextBoxColumn impuesto;
        private DataGridViewTextBoxColumn total;
        private DataGridViewButtonColumn btnEliminar;
        private DataGridViewButtonColumn btnEditar;
        private ComboBox comboxEstado;
        private Label label8;
    }
}