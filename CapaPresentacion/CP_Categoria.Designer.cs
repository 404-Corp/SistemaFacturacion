namespace CapaPresentacion
{
    partial class CP_Categoria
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
            label6 = new Label();
            label7 = new Label();
            comboxTipoImpuesto = new ComboBox();
            txtCategoria = new TextBox();
            txtDescripcion = new TextBox();
            txtID = new Label();
            btnRegistrar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            label8 = new Label();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            impuesto_id = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            descripcion = new DataGridViewTextBoxColumn();
            activo = new DataGridViewTextBoxColumn();
            btnSeleccion = new DataGridViewButtonColumn();
            comboxActivo = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.DarkBlue;
            label1.Dock = DockStyle.Left;
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(213, 454);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkBlue;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(133, 37);
            label2.TabIndex = 1;
            label2.Text = "Categoria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.DarkBlue;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(16, 61);
            label3.Name = "label3";
            label3.Size = new Size(130, 21);
            label3.TabIndex = 2;
            label3.Text = "Tipo de Impuesto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkBlue;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(16, 128);
            label4.Name = "label4";
            label4.Size = new Size(160, 21);
            label4.TabIndex = 3;
            label4.Text = "Nombre de Categoria";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DarkBlue;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(16, 190);
            label5.Name = "label5";
            label5.Size = new Size(91, 21);
            label5.TabIndex = 4;
            label5.Text = "Descripcion";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DarkBlue;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(16, 257);
            label6.Name = "label6";
            label6.Size = new Size(53, 21);
            label6.TabIndex = 5;
            label6.Text = "Activo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.DarkBlue;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(160, 61);
            label7.Name = "label7";
            label7.Size = new Size(0, 21);
            label7.TabIndex = 6;
            label7.Visible = false;
            // 
            // comboxTipoImpuesto
            // 
            comboxTipoImpuesto.FormattingEnabled = true;
            comboxTipoImpuesto.Location = new Point(16, 91);
            comboxTipoImpuesto.Name = "comboxTipoImpuesto";
            comboxTipoImpuesto.Size = new Size(160, 23);
            comboxTipoImpuesto.TabIndex = 7;
            //comboxTipoImpuesto.SelectedIndexChanged += comboxTipoImpuesto_SelectedIndexChanged;
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(16, 152);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(160, 23);
            txtCategoria.TabIndex = 8;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(16, 214);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(160, 23);
            txtDescripcion.TabIndex = 9;
            // 
            // txtID
            // 
            txtID.AutoSize = true;
            txtID.BackColor = Color.DarkBlue;
            txtID.ForeColor = SystemColors.ControlLightLight;
            txtID.Location = new Point(160, 66);
            txtID.Name = "txtID";
            txtID.Size = new Size(0, 15);
            txtID.TabIndex = 11;
            txtID.Visible = false;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.MediumSpringGreen;
            btnRegistrar.Location = new Point(57, 328);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(57, 357);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(255, 128, 0);
            btnActualizar.Location = new Point(57, 386);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 14;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // label8
            // 
            label8.BackColor = Color.DarkBlue;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(227, 9);
            label8.Name = "label8";
            label8.Size = new Size(600, 37);
            label8.TabIndex = 15;
            label8.Text = "Lista de Categoria";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, impuesto_id, nombre, descripcion, activo, btnSeleccion });
            dataGridView1.Location = new Point(227, 61);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(600, 372);
            dataGridView1.TabIndex = 16;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.Visible = false;
            // 
            // impuesto_id
            // 
            impuesto_id.HeaderText = "Tipo de Impuesto";
            impuesto_id.Name = "impuesto_id";
            impuesto_id.Width = 150;
            // 
            // nombre
            // 
            nombre.HeaderText = "Nombre Categoria";
            nombre.Name = "nombre";
            nombre.Width = 150;
            // 
            // descripcion
            // 
            descripcion.HeaderText = "Descripcion";
            descripcion.Name = "descripcion";
            // 
            // activo
            // 
            activo.HeaderText = "Activo";
            activo.Name = "activo";
            // 
            // btnSeleccion
            // 
            btnSeleccion.HeaderText = "";
            btnSeleccion.Name = "btnSeleccion";
            btnSeleccion.Resizable = DataGridViewTriState.True;
            btnSeleccion.Width = 50;
            // 
            // comboxActivo
            // 
            comboxActivo.FormattingEnabled = true;
            comboxActivo.Location = new Point(16, 281);
            comboxActivo.Name = "comboxActivo";
            comboxActivo.Size = new Size(160, 23);
            comboxActivo.TabIndex = 17;
            //comboxActivo.SelectedIndexChanged += comboxActivo_SelectedIndexChanged;
            // 
            // CP_Categoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(839, 454);
            Controls.Add(comboxActivo);
            Controls.Add(dataGridView1);
            Controls.Add(label8);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtID);
            Controls.Add(txtDescripcion);
            Controls.Add(txtCategoria);
            Controls.Add(comboxTipoImpuesto);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_Categoria";
            Text = "CP_Categoria";
            Load += CP_Categoria_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox comboxTipoImpuesto;
        private TextBox txtCategoria;
        private TextBox txtDescripcion;
        private Label txtID;
        private Button btnRegistrar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Label label8;
        private DataGridView dataGridView1;
        private ComboBox comboxActivo;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn impuesto_id;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn descripcion;
        private DataGridViewTextBoxColumn activo;
        private DataGridViewButtonColumn btnSeleccion;
    }
}