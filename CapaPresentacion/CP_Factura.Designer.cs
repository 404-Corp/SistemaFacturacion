namespace CapaPresentacion
{
    partial class CP_Factura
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
            btnRevisarDetalle = new Button();
            btnAprobar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            dataGrid_FacturaDatos = new DataGridView();
            label3 = new Label();
            txtIdFactura = new TextBox();
            id_factura = new DataGridViewTextBoxColumn();
            numero_factura = new DataGridViewTextBoxColumn();
            fecha_emision = new DataGridViewTextBoxColumn();
            cliente_id = new DataGridViewTextBoxColumn();
            tipo_pago_id = new DataGridViewTextBoxColumn();
            organizacion_id = new DataGridViewTextBoxColumn();
            estado = new DataGridViewTextBoxColumn();
            total = new DataGridViewTextBoxColumn();
            btnSeleccion = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGrid_FacturaDatos).BeginInit();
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
            label1.Size = new Size(1047, 44);
            label1.TabIndex = 0;
            label1.Text = "FACTURA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.DarkCyan;
            label2.Dock = DockStyle.Left;
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(0, 44);
            label2.Name = "label2";
            label2.Size = new Size(204, 525);
            label2.TabIndex = 1;
            // 
            // btnRevisarDetalle
            // 
            btnRevisarDetalle.BackColor = Color.Yellow;
            btnRevisarDetalle.ForeColor = SystemColors.ControlText;
            btnRevisarDetalle.Location = new Point(33, 89);
            btnRevisarDetalle.Name = "btnRevisarDetalle";
            btnRevisarDetalle.Size = new Size(139, 34);
            btnRevisarDetalle.TabIndex = 2;
            btnRevisarDetalle.Text = "Revisar Detalle";
            btnRevisarDetalle.UseVisualStyleBackColor = false;
            btnRevisarDetalle.Click += btnRevisarDetalle_Click;
            // 
            // btnAprobar
            // 
            btnAprobar.BackColor = Color.Chartreuse;
            btnAprobar.Location = new Point(33, 148);
            btnAprobar.Name = "btnAprobar";
            btnAprobar.Size = new Size(139, 32);
            btnAprobar.TabIndex = 3;
            btnAprobar.Text = "Aprobar";
            btnAprobar.UseVisualStyleBackColor = false;
            btnAprobar.Click += btnAprobar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(255, 128, 0);
            btnModificar.Location = new Point(33, 276);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(139, 35);
            btnModificar.TabIndex = 4;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Visible = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(33, 203);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(139, 35);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dataGrid_FacturaDatos
            // 
            dataGrid_FacturaDatos.BackgroundColor = SystemColors.Info;
            dataGrid_FacturaDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_FacturaDatos.Columns.AddRange(new DataGridViewColumn[] { id_factura, numero_factura, fecha_emision, cliente_id, tipo_pago_id, organizacion_id, estado, total, btnSeleccion });
            dataGrid_FacturaDatos.Location = new Point(210, 47);
            dataGrid_FacturaDatos.Name = "dataGrid_FacturaDatos";
            dataGrid_FacturaDatos.Size = new Size(831, 518);
            dataGrid_FacturaDatos.TabIndex = 6;
            dataGrid_FacturaDatos.CellContentClick += dataGrid_FacturaDatos_CellContentClick;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label3.BackColor = Color.Navy;
            label3.Font = new Font("Segoe UI Variable Small", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(0, 353);
            label3.Name = "label3";
            label3.Size = new Size(204, 216);
            label3.TabIndex = 7;
            label3.Text = "ID FACTURA:";
            // 
            // txtIdFactura
            // 
            txtIdFactura.Enabled = false;
            txtIdFactura.Location = new Point(12, 403);
            txtIdFactura.Name = "txtIdFactura";
            txtIdFactura.Size = new Size(160, 23);
            txtIdFactura.TabIndex = 8;
            // 
            // id_factura
            // 
            id_factura.HeaderText = "ID";
            id_factura.Name = "id_factura";
            id_factura.Visible = false;
            // 
            // numero_factura
            // 
            numero_factura.HeaderText = "Num Factura";
            numero_factura.Name = "numero_factura";
            // 
            // fecha_emision
            // 
            fecha_emision.HeaderText = "Fecha Emision";
            fecha_emision.Name = "fecha_emision";
            // 
            // cliente_id
            // 
            cliente_id.HeaderText = "Cliente";
            cliente_id.Name = "cliente_id";
            // 
            // tipo_pago_id
            // 
            tipo_pago_id.HeaderText = "Tipo Pago";
            tipo_pago_id.Name = "tipo_pago_id";
            // 
            // organizacion_id
            // 
            organizacion_id.HeaderText = "Organizacion";
            organizacion_id.Name = "organizacion_id";
            // 
            // estado
            // 
            estado.HeaderText = "Estado";
            estado.Name = "estado";
            // 
            // total
            // 
            total.HeaderText = "Total";
            total.Name = "total";
            // 
            // btnSeleccion
            // 
            btnSeleccion.HeaderText = "";
            btnSeleccion.Name = "btnSeleccion";
            btnSeleccion.Width = 80;
            // 
            // CP_Factura
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1047, 569);
            Controls.Add(txtIdFactura);
            Controls.Add(label3);
            Controls.Add(dataGrid_FacturaDatos);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAprobar);
            Controls.Add(btnRevisarDetalle);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_Factura";
            Text = "CP_Factura";
            Load += CP_Factura_Load;
            ((System.ComponentModel.ISupportInitialize)dataGrid_FacturaDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnRevisarDetalle;
        private Button btnAprobar;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dataGrid_FacturaDatos;
        private Label label3;
        private TextBox txtIdFactura;
        private DataGridViewTextBoxColumn id_factura;
        private DataGridViewTextBoxColumn numero_factura;
        private DataGridViewTextBoxColumn fecha_emision;
        private DataGridViewTextBoxColumn cliente_id;
        private DataGridViewTextBoxColumn tipo_pago_id;
        private DataGridViewTextBoxColumn organizacion_id;
        private DataGridViewTextBoxColumn estado;
        private DataGridViewTextBoxColumn total;
        private DataGridViewButtonColumn btnSeleccion;
    }
}