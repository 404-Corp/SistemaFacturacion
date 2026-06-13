namespace CapaPresentacion
{
    partial class CP_Impuesto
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
            label4 = new Label();
            label5 = new Label();
            txtNombreImpuesto = new TextBox();
            txtImpuestoPorcentaje = new TextBox();
            txtDescripcion = new TextBox();
            btnRegistrar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            txtID = new Label();
            label6 = new Label();
            dataGridImpuesto = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            porcentaje = new DataGridViewTextBoxColumn();
            descripcion = new DataGridViewTextBoxColumn();
            brnSeleccionar = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridImpuesto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.DarkCyan;
            label1.Dock = DockStyle.Left;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(277, 487);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkCyan;
            label2.Font = new Font("Segoe UI Historic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(12, 24);
            label2.Name = "label2";
            label2.Size = new Size(128, 37);
            label2.TabIndex = 1;
            label2.Text = "Impuesto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkCyan;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(12, 98);
            label3.Name = "label3";
            label3.Size = new Size(132, 25);
            label3.TabIndex = 2;
            label3.Text = "Tipo Impuesto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkCyan;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(12, 166);
            label4.Name = "label4";
            label4.Size = new Size(123, 25);
            label4.TabIndex = 3;
            label4.Text = "Impuesto (%)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkCyan;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(12, 235);
            label5.Name = "label5";
            label5.Size = new Size(111, 25);
            label5.TabIndex = 4;
            label5.Text = "Descripcion";
            // 
            // txtNombreImpuesto
            // 
            txtNombreImpuesto.Location = new Point(12, 126);
            txtNombreImpuesto.Name = "txtNombreImpuesto";
            txtNombreImpuesto.Size = new Size(214, 23);
            txtNombreImpuesto.TabIndex = 5;
            // 
            // txtImpuestoPorcentaje
            // 
            txtImpuestoPorcentaje.Location = new Point(12, 194);
            txtImpuestoPorcentaje.Name = "txtImpuestoPorcentaje";
            txtImpuestoPorcentaje.Size = new Size(214, 23);
            txtImpuestoPorcentaje.TabIndex = 6;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(12, 263);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(214, 23);
            txtDescripcion.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.MediumSpringGreen;
            btnRegistrar.Location = new Point(99, 327);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(99, 373);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(255, 128, 0);
            btnActualizar.Location = new Point(99, 422);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 10;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // txtID
            // 
            txtID.AutoSize = true;
            txtID.BackColor = Color.DarkCyan;
            txtID.ForeColor = SystemColors.ControlLightLight;
            txtID.Location = new Point(170, 103);
            txtID.Name = "txtID";
            txtID.Size = new Size(0, 15);
            txtID.TabIndex = 11;
            txtID.Visible = false;
            // 
            // label6
            // 
            label6.BackColor = Color.DarkCyan;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(301, 24);
            label6.Name = "label6";
            label6.Size = new Size(580, 30);
            label6.TabIndex = 12;
            label6.Text = "Lista de Impuestos";
            // 
            // dataGridImpuesto
            // 
            dataGridImpuesto.BackgroundColor = SystemColors.Info;
            dataGridImpuesto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridImpuesto.Columns.AddRange(new DataGridViewColumn[] { id, nombre, porcentaje, descripcion, brnSeleccionar });
            dataGridImpuesto.Location = new Point(301, 67);
            dataGridImpuesto.Name = "dataGridImpuesto";
            dataGridImpuesto.Size = new Size(580, 408);
            dataGridImpuesto.TabIndex = 13;
            dataGridImpuesto.CellContentClick += dataGridView1_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.Visible = false;
            // 
            // nombre
            // 
            nombre.HeaderText = "Tipo Impuesto";
            nombre.Name = "nombre";
            nombre.Resizable = DataGridViewTriState.True;
            nombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            nombre.Width = 120;
            // 
            // porcentaje
            // 
            porcentaje.HeaderText = "Impuesto (%)";
            porcentaje.Name = "porcentaje";
            porcentaje.Width = 120;
            // 
            // descripcion
            // 
            descripcion.HeaderText = "Descripcion";
            descripcion.Name = "descripcion";
            descripcion.Width = 150;
            // 
            // brnSeleccionar
            // 
            brnSeleccionar.HeaderText = "";
            brnSeleccionar.Name = "brnSeleccionar";
            brnSeleccionar.Width = 50;
            // 
            // CP_Impuesto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(893, 487);
            Controls.Add(dataGridImpuesto);
            Controls.Add(label6);
            Controls.Add(txtID);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtDescripcion);
            Controls.Add(txtImpuestoPorcentaje);
            Controls.Add(txtNombreImpuesto);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_Impuesto";
            Text = "CP_Impuesto";
            Load += CP_Impuesto_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridImpuesto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNombreImpuesto;
        private TextBox txtImpuestoPorcentaje;
        private TextBox txtDescripcion;
        private Button btnRegistrar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Label txtID;
        private Label label6;
        private DataGridView dataGridImpuesto;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn porcentaje;
        private DataGridViewTextBoxColumn descripcion;
        private DataGridViewButtonColumn brnSeleccionar;
    }
}