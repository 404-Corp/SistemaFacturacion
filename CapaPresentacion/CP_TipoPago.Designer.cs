namespace CapaPresentacion
{
    partial class CP_TipoPago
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
            txtNombrePago = new TextBox();
            label4 = new Label();
            txtDescripcion = new TextBox();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnRegistrar = new Button();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            descripcion = new DataGridViewTextBoxColumn();
            btnSeleccionar = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.DarkCyan;
            label1.Dock = DockStyle.Left;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(253, 450);
            label1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkCyan;
            label2.Font = new Font("Segoe UI Historic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(23, 31);
            label2.Name = "label2";
            label2.Size = new Size(138, 37);
            label2.TabIndex = 2;
            label2.Text = "Tipo Pago";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkCyan;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(23, 104);
            label3.Name = "label3";
            label3.Size = new Size(123, 25);
            label3.TabIndex = 3;
            label3.Text = "Nombre Tipo";
            // 
            // txtNombrePago
            // 
            txtNombrePago.Location = new Point(23, 132);
            txtNombrePago.Name = "txtNombrePago";
            txtNombrePago.Size = new Size(214, 23);
            txtNombrePago.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkCyan;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(23, 206);
            label4.Name = "label4";
            label4.Size = new Size(111, 25);
            label4.TabIndex = 7;
            label4.Text = "Descripcion";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(23, 234);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(214, 23);
            txtDescripcion.TabIndex = 8;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(255, 128, 0);
            btnActualizar.Location = new Point(88, 381);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(88, 332);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.MediumSpringGreen;
            btnRegistrar.Location = new Point(88, 286);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label6
            // 
            label6.BackColor = Color.DarkCyan;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(259, 9);
            label6.Name = "label6";
            label6.Size = new Size(529, 30);
            label6.TabIndex = 14;
            label6.Text = "Lista de Impuestos";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, nombre, descripcion, btnSeleccionar });
            dataGridView1.Location = new Point(259, 51);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(529, 387);
            dataGridView1.TabIndex = 15;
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
            nombre.HeaderText = "Nombre Tipo Pago";
            nombre.Name = "nombre";
            nombre.Width = 130;
            // 
            // descripcion
            // 
            descripcion.HeaderText = "Descripcion";
            descripcion.Name = "descripcion";
            descripcion.Width = 150;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.HeaderText = "";
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Width = 50;
            // 
            // CP_TipoPago
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(label6);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtDescripcion);
            Controls.Add(label4);
            Controls.Add(txtNombrePago);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_TipoPago";
            Text = "CP_TipoPago";
            Load += CP_TipoPago_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNombrePago;
        private Label label4;
        private TextBox txtDescripcion;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnRegistrar;
        private Label label6;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn descripcion;
        private DataGridViewButtonColumn btnSeleccionar;
    }
}