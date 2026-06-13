namespace CapaPresentacion
{
    partial class CP_Producto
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
            label8 = new Label();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnRegistrar = new Button();
            comboxCategoria = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            label5 = new Label();
            txtPrecioVenta = new TextBox();
            label6 = new Label();
            txtStockActual = new TextBox();
            label7 = new Label();
            txtStockMinimo = new TextBox();
            label9 = new Label();
            comboxActivo = new ComboBox();
            label10 = new Label();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            categoria_id = new DataGridViewTextBoxColumn();
            descripcion = new DataGridViewTextBoxColumn();
            precio_venta = new DataGridViewTextBoxColumn();
            stock_actual = new DataGridViewTextBoxColumn();
            stock_minimo = new DataGridViewTextBoxColumn();
            activo = new DataGridViewTextBoxColumn();
            fecha_creacion = new DataGridViewTextBoxColumn();
            btnSeleccionar = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.BackColor = Color.DarkBlue;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(228, 20);
            label8.Name = "label8";
            label8.Size = new Size(764, 37);
            label8.TabIndex = 23;
            label8.Text = "Lista de Productos";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(255, 128, 0);
            btnActualizar.Location = new Point(58, 482);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 22;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(58, 453);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 21;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.MediumSpringGreen;
            btnRegistrar.Location = new Point(58, 424);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 20;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // comboxCategoria
            // 
            comboxCategoria.FormattingEnabled = true;
            comboxCategoria.Location = new Point(12, 78);
            comboxCategoria.Name = "comboxCategoria";
            comboxCategoria.Size = new Size(160, 23);
            comboxCategoria.TabIndex = 19;
            //comboxCategoria.SelectedIndexChanged += comboxTipoImpuesto_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkBlue;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(12, 54);
            label3.Name = "label3";
            label3.Size = new Size(77, 21);
            label3.TabIndex = 18;
            label3.Text = "Categoria";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkBlue;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(8, 7);
            label2.Name = "label2";
            label2.Size = new Size(125, 37);
            label2.TabIndex = 17;
            label2.Text = "Producto";
            // 
            // label1
            // 
            label1.BackColor = Color.DarkBlue;
            label1.Dock = DockStyle.Left;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(213, 541);
            label1.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkBlue;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(12, 104);
            label4.Name = "label4";
            label4.Size = new Size(68, 21);
            label4.TabIndex = 24;
            label4.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 128);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(160, 23);
            txtNombre.TabIndex = 25;
            //txtNombre.TextChanged += txtCategoria_TextChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(12, 178);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(160, 23);
            txtDescripcion.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkBlue;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(12, 154);
            label5.Name = "label5";
            label5.Size = new Size(91, 21);
            label5.TabIndex = 26;
            label5.Text = "Descripcion";
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(12, 228);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new Size(160, 23);
            txtPrecioVenta.TabIndex = 29;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkBlue;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(12, 204);
            label6.Name = "label6";
            label6.Size = new Size(96, 21);
            label6.TabIndex = 28;
            label6.Text = "Precio Venta";
            // 
            // txtStockActual
            // 
            txtStockActual.Location = new Point(12, 278);
            txtStockActual.Name = "txtStockActual";
            txtStockActual.Size = new Size(160, 23);
            txtStockActual.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkBlue;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(12, 254);
            label7.Name = "label7";
            label7.Size = new Size(94, 21);
            label7.TabIndex = 30;
            label7.Text = "Stock Actual";
            // 
            // txtStockMinimo
            // 
            txtStockMinimo.Location = new Point(12, 328);
            txtStockMinimo.Name = "txtStockMinimo";
            txtStockMinimo.Size = new Size(160, 23);
            txtStockMinimo.TabIndex = 33;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.DarkBlue;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(12, 304);
            label9.Name = "label9";
            label9.Size = new Size(105, 21);
            label9.TabIndex = 32;
            label9.Text = "Stock Minimo";
            // 
            // comboxActivo
            // 
            comboxActivo.FormattingEnabled = true;
            comboxActivo.Location = new Point(12, 378);
            comboxActivo.Name = "comboxActivo";
            comboxActivo.Size = new Size(160, 23);
            comboxActivo.TabIndex = 34;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.DarkBlue;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(12, 354);
            label10.Name = "label10";
            label10.Size = new Size(53, 21);
            label10.TabIndex = 35;
            label10.Text = "Activo";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, nombre, categoria_id, descripcion, precio_venta, stock_actual, stock_minimo, activo, fecha_creacion, btnSeleccionar });
            dataGridView1.Location = new Point(228, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(764, 451);
            dataGridView1.TabIndex = 36;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.Visible = false;
            // 
            // nombre
            // 
            nombre.HeaderText = "Nombre";
            nombre.Name = "nombre";
            nombre.Width = 80;
            // 
            // categoria_id
            // 
            categoria_id.HeaderText = "Categoria";
            categoria_id.Name = "categoria_id";
            categoria_id.Width = 80;
            // 
            // descripcion
            // 
            descripcion.HeaderText = "Descripcion";
            descripcion.Name = "descripcion";
            // 
            // precio_venta
            // 
            precio_venta.HeaderText = "Precio Venta";
            precio_venta.Name = "precio_venta";
            precio_venta.Width = 70;
            // 
            // stock_actual
            // 
            stock_actual.HeaderText = "Stock Actual";
            stock_actual.Name = "stock_actual";
            stock_actual.Width = 70;
            // 
            // stock_minimo
            // 
            stock_minimo.HeaderText = "Stock Minimo";
            stock_minimo.Name = "stock_minimo";
            stock_minimo.Width = 70;
            // 
            // activo
            // 
            activo.HeaderText = "Activo";
            activo.Name = "activo";
            // 
            // fecha_creacion
            // 
            fecha_creacion.HeaderText = "Fecha Creacion";
            fecha_creacion.Name = "fecha_creacion";
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.HeaderText = "";
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Width = 50;
            // 
            // CP_Producto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1004, 541);
            Controls.Add(dataGridView1);
            Controls.Add(label10);
            Controls.Add(comboxActivo);
            Controls.Add(txtStockMinimo);
            Controls.Add(label9);
            Controls.Add(txtStockActual);
            Controls.Add(label7);
            Controls.Add(txtPrecioVenta);
            Controls.Add(label6);
            Controls.Add(txtDescripcion);
            Controls.Add(label5);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label8);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(comboxCategoria);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_Producto";
            Text = "CP_Producto";
            Load += CP_Producto_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnRegistrar;
        private ComboBox comboxCategoria;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private Label label5;
        private TextBox txtPrecioVenta;
        private Label label6;
        private TextBox txtStockActual;
        private Label label7;
        private TextBox txtStockMinimo;
        private Label label9;
        private ComboBox comboxActivo;
        private Label label10;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn categoria_id;
        private DataGridViewTextBoxColumn descripcion;
        private DataGridViewTextBoxColumn precio_venta;
        private DataGridViewTextBoxColumn stock_actual;
        private DataGridViewTextBoxColumn stock_minimo;
        private DataGridViewTextBoxColumn activo;
        private DataGridViewTextBoxColumn fecha_creacion;
        private DataGridViewButtonColumn btnSeleccionar;
    }
}