namespace CapaPresentacion
{
    partial class CP_OrdenVenta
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
            btnActualizarOrdenVenta = new Button();
            btnEliminarOrdenVenta = new Button();
            btnCrearOrdenVenta = new Button();
            btnAprobarOrdenVenta = new Button();
            dataGrid_OrdenVenta = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            numero_orden = new DataGridViewTextBoxColumn();
            fecha_creacion = new DataGridViewTextBoxColumn();
            cliente = new DataGridViewTextBoxColumn();
            estado = new DataGridViewTextBoxColumn();
            btnSeleccion = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGrid_OrdenVenta).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Navy;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Symbol", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(909, 43);
            label1.TabIndex = 0;
            label1.Text = "ORDENES DE VENTA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.Teal;
            label2.Dock = DockStyle.Left;
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(0, 43);
            label2.Name = "label2";
            label2.Size = new Size(213, 434);
            label2.TabIndex = 1;
            // 
            // btnActualizarOrdenVenta
            // 
            btnActualizarOrdenVenta.BackColor = Color.Orange;
            btnActualizarOrdenVenta.ForeColor = SystemColors.ActiveCaptionText;
            btnActualizarOrdenVenta.Location = new Point(44, 243);
            btnActualizarOrdenVenta.Name = "btnActualizarOrdenVenta";
            btnActualizarOrdenVenta.Size = new Size(110, 49);
            btnActualizarOrdenVenta.TabIndex = 25;
            btnActualizarOrdenVenta.Text = "Actualizar Orden de Venta";
            btnActualizarOrdenVenta.UseVisualStyleBackColor = false;
            btnActualizarOrdenVenta.Click += btnActualizarOrdenVenta_Click;
            // 
            // btnEliminarOrdenVenta
            // 
            btnEliminarOrdenVenta.BackColor = Color.Red;
            btnEliminarOrdenVenta.ForeColor = SystemColors.ControlLightLight;
            btnEliminarOrdenVenta.Location = new Point(44, 157);
            btnEliminarOrdenVenta.Name = "btnEliminarOrdenVenta";
            btnEliminarOrdenVenta.Size = new Size(110, 44);
            btnEliminarOrdenVenta.TabIndex = 24;
            btnEliminarOrdenVenta.Text = "Eliminar Orden de Venta";
            btnEliminarOrdenVenta.UseVisualStyleBackColor = false;
            btnEliminarOrdenVenta.Click += btnEliminarOrdenVenta_Click;
            // 
            // btnCrearOrdenVenta
            // 
            btnCrearOrdenVenta.BackColor = Color.MediumSpringGreen;
            btnCrearOrdenVenta.Location = new Point(44, 75);
            btnCrearOrdenVenta.Name = "btnCrearOrdenVenta";
            btnCrearOrdenVenta.Size = new Size(110, 42);
            btnCrearOrdenVenta.TabIndex = 23;
            btnCrearOrdenVenta.Text = "Crear Orden de Venta";
            btnCrearOrdenVenta.UseVisualStyleBackColor = false;
            btnCrearOrdenVenta.Click += btnCrearOrdenVenta_Click;
            // 
            // btnAprobarOrdenVenta
            // 
            btnAprobarOrdenVenta.BackColor = Color.Lime;
            btnAprobarOrdenVenta.ForeColor = SystemColors.ControlText;
            btnAprobarOrdenVenta.Location = new Point(44, 339);
            btnAprobarOrdenVenta.Name = "btnAprobarOrdenVenta";
            btnAprobarOrdenVenta.Size = new Size(110, 49);
            btnAprobarOrdenVenta.TabIndex = 26;
            btnAprobarOrdenVenta.Text = "Aprobar Orden de Venta";
            btnAprobarOrdenVenta.UseVisualStyleBackColor = false;
            btnAprobarOrdenVenta.Click += btnAprobarOrdenVenta_Click;
            // 
            // dataGrid_OrdenVenta
            // 
            dataGrid_OrdenVenta.BackgroundColor = SystemColors.Info;
            dataGrid_OrdenVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_OrdenVenta.Columns.AddRange(new DataGridViewColumn[] { id, numero_orden, fecha_creacion, cliente, estado, btnSeleccion });
            dataGrid_OrdenVenta.Location = new Point(228, 55);
            dataGrid_OrdenVenta.Name = "dataGrid_OrdenVenta";
            dataGrid_OrdenVenta.Size = new Size(669, 410);
            dataGrid_OrdenVenta.TabIndex = 27;
            dataGrid_OrdenVenta.CellContentClick += dataGrid_OrdenVenta_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.Visible = false;
            // 
            // numero_orden
            // 
            numero_orden.HeaderText = "Numero de Orden";
            numero_orden.Name = "numero_orden";
            numero_orden.Width = 150;
            // 
            // fecha_creacion
            // 
            fecha_creacion.HeaderText = "Fecha de Creacion";
            fecha_creacion.Name = "fecha_creacion";
            fecha_creacion.Width = 150;
            // 
            // cliente
            // 
            cliente.HeaderText = "Cliente";
            cliente.Name = "cliente";
            // 
            // estado
            // 
            estado.HeaderText = "Estado";
            estado.Name = "estado";
            // 
            // btnSeleccion
            // 
            btnSeleccion.HeaderText = "";
            btnSeleccion.Name = "btnSeleccion";
            btnSeleccion.Resizable = DataGridViewTriState.True;
            btnSeleccion.SortMode = DataGridViewColumnSortMode.Automatic;
            btnSeleccion.Width = 80;
            // 
            // CP_OrdenVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(909, 477);
            Controls.Add(dataGrid_OrdenVenta);
            Controls.Add(btnAprobarOrdenVenta);
            Controls.Add(btnActualizarOrdenVenta);
            Controls.Add(btnEliminarOrdenVenta);
            Controls.Add(btnCrearOrdenVenta);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_OrdenVenta";
            Text = "CP_OrdenVenta";
            Load += CP_OrdenVenta_Load;
            ((System.ComponentModel.ISupportInitialize)dataGrid_OrdenVenta).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnActualizarOrdenVenta;
        private Button btnEliminarOrdenVenta;
        private Button btnCrearOrdenVenta;
        private Button btnAprobarOrdenVenta;
        private DataGridView dataGrid_OrdenVenta;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn numero_orden;
        private DataGridViewTextBoxColumn fecha_creacion;
        private DataGridViewTextBoxColumn cliente;
        private DataGridViewTextBoxColumn estado;
        private DataGridViewButtonColumn btnSeleccion;
    }
}