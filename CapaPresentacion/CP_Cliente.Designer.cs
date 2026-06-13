namespace CapaPresentacion
{
    partial class CP_Cliente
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
            txtDocumentoIdentidad = new TextBox();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnRegistrar = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            comboxTipoCliente = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            txtNombre = new TextBox();
            label7 = new Label();
            txtCorreo = new TextBox();
            label8 = new Label();
            txtTelefono = new TextBox();
            label9 = new Label();
            label10 = new Label();
            txtDireccion = new TextBox();
            dataGridCliente = new DataGridView();
            comboxActivo = new ComboBox();
            id = new DataGridViewTextBoxColumn();
            tipo_cliente_id = new DataGridViewTextBoxColumn();
            documento_identidad = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            telefono = new DataGridViewTextBoxColumn();
            direccion = new DataGridViewTextBoxColumn();
            fecha_registro = new DataGridViewTextBoxColumn();
            activo = new DataGridViewTextBoxColumn();
            btnSeleccion = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridCliente).BeginInit();
            SuspendLayout();
            // 
            // txtDocumentoIdentidad
            // 
            txtDocumentoIdentidad.Location = new Point(14, 141);
            txtDocumentoIdentidad.Name = "txtDocumentoIdentidad";
            txtDocumentoIdentidad.Size = new Size(221, 23);
            txtDocumentoIdentidad.TabIndex = 26;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(255, 128, 0);
            btnActualizar.Location = new Point(169, 469);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 25;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(88, 469);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 24;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.MediumSpringGreen;
            btnRegistrar.Location = new Point(7, 469);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 23;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Navy;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(14, 59);
            label3.Name = "label3";
            label3.Size = new Size(113, 25);
            label3.TabIndex = 22;
            label3.Text = "Tipo Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Navy;
            label2.Font = new Font("Segoe UI Historic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(11, 6);
            label2.Name = "label2";
            label2.Size = new Size(100, 37);
            label2.TabIndex = 21;
            label2.Text = "Cliente";
            // 
            // label1
            // 
            label1.BackColor = Color.Navy;
            label1.Dock = DockStyle.Left;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(253, 504);
            label1.TabIndex = 20;
            // 
            // label4
            // 
            label4.BackColor = Color.Navy;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(259, 6);
            label4.Name = "label4";
            label4.Size = new Size(897, 30);
            label4.TabIndex = 27;
            label4.Text = "Lista de Tipos de Cliente";
            // 
            // comboxTipoCliente
            // 
            comboxTipoCliente.FormattingEnabled = true;
            comboxTipoCliente.Location = new Point(14, 87);
            comboxTipoCliente.Name = "comboxTipoCliente";
            comboxTipoCliente.Size = new Size(221, 23);
            comboxTipoCliente.TabIndex = 28;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Navy;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(14, 113);
            label5.Name = "label5";
            label5.Size = new Size(221, 25);
            label5.TabIndex = 29;
            label5.Text = "Documento de Identidad";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Navy;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(14, 167);
            label6.Name = "label6";
            label6.Size = new Size(168, 25);
            label6.TabIndex = 31;
            label6.Text = "Nombre Completo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(14, 195);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(221, 23);
            txtNombre.TabIndex = 30;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Navy;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(14, 221);
            label7.Name = "label7";
            label7.Size = new Size(70, 25);
            label7.TabIndex = 33;
            label7.Text = "Correo";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(14, 249);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(221, 23);
            txtCorreo.TabIndex = 32;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Navy;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(14, 275);
            label8.Name = "label8";
            label8.Size = new Size(84, 25);
            label8.TabIndex = 35;
            label8.Text = "Telefono";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(14, 303);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(221, 23);
            txtTelefono.TabIndex = 34;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Navy;
            label9.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(14, 383);
            label9.Name = "label9";
            label9.Size = new Size(64, 25);
            label9.TabIndex = 37;
            label9.Text = "Activo";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Navy;
            label10.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(14, 329);
            label10.Name = "label10";
            label10.Size = new Size(92, 25);
            label10.TabIndex = 39;
            label10.Text = "Direccion";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(14, 357);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(221, 23);
            txtDireccion.TabIndex = 38;
            // 
            // dataGridCliente
            // 
            dataGridCliente.BackgroundColor = SystemColors.Info;
            dataGridCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridCliente.Columns.AddRange(new DataGridViewColumn[] { id, tipo_cliente_id, documento_identidad, nombre, email, telefono, direccion, fecha_registro, activo, btnSeleccion });
            dataGridCliente.Location = new Point(259, 42);
            dataGridCliente.Name = "dataGridCliente";
            dataGridCliente.Size = new Size(897, 462);
            dataGridCliente.TabIndex = 40;
            dataGridCliente.CellContentClick += dataGridCliente_CellContentClick;
            // 
            // comboxActivo
            // 
            comboxActivo.FormattingEnabled = true;
            comboxActivo.Location = new Point(14, 411);
            comboxActivo.Name = "comboxActivo";
            comboxActivo.Size = new Size(221, 23);
            comboxActivo.TabIndex = 41;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.Visible = false;
            // 
            // tipo_cliente_id
            // 
            tipo_cliente_id.HeaderText = "Tipo Cliente";
            tipo_cliente_id.Name = "tipo_cliente_id";
            // 
            // documento_identidad
            // 
            documento_identidad.HeaderText = "Documento Identidad";
            documento_identidad.Name = "documento_identidad";
            // 
            // nombre
            // 
            nombre.HeaderText = "Nombre";
            nombre.Name = "nombre";
            // 
            // email
            // 
            email.HeaderText = "Correo";
            email.Name = "email";
            // 
            // telefono
            // 
            telefono.HeaderText = "Telefono";
            telefono.Name = "telefono";
            // 
            // direccion
            // 
            direccion.HeaderText = "Direccion";
            direccion.Name = "direccion";
            // 
            // fecha_registro
            // 
            fecha_registro.HeaderText = "Fecha Registro";
            fecha_registro.Name = "fecha_registro";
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
            btnSeleccion.SortMode = DataGridViewColumnSortMode.Automatic;
            btnSeleccion.Width = 50;
            // 
            // CP_Cliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1162, 504);
            Controls.Add(comboxActivo);
            Controls.Add(dataGridCliente);
            Controls.Add(label10);
            Controls.Add(txtDireccion);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txtTelefono);
            Controls.Add(label7);
            Controls.Add(txtCorreo);
            Controls.Add(label6);
            Controls.Add(txtNombre);
            Controls.Add(label5);
            Controls.Add(comboxTipoCliente);
            Controls.Add(label4);
            Controls.Add(txtDocumentoIdentidad);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_Cliente";
            Text = "CP_Cliente";
            Load += CP_Cliente_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridCliente).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtDocumentoIdentidad;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnRegistrar;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private ComboBox comboxTipoCliente;
        private Label label5;
        private Label label6;
        private TextBox txtNombre;
        private Label label7;
        private TextBox txtCorreo;
        private Label label8;
        private TextBox txtTelefono;
        private Label label9;
        private Label label10;
        private TextBox txtDireccion;
        private DataGridView dataGridCliente;
        private ComboBox comboxActivo;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn tipo_cliente_id;
        private DataGridViewTextBoxColumn documento_identidad;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn email;
        private DataGridViewTextBoxColumn telefono;
        private DataGridViewTextBoxColumn direccion;
        private DataGridViewTextBoxColumn fecha_registro;
        private DataGridViewTextBoxColumn activo;
        private DataGridViewButtonColumn btnSeleccion;
    }
}