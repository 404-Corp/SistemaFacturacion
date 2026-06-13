namespace CapaPresentacion
{
    partial class CP_Organizacion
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
            label8 = new Label();
            label9 = new Label();
            txtID = new TextBox();
            TxtNombre = new TextBox();
            TxtRazonSocial = new TextBox();
            txtNumeroIdentificacion = new TextBox();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtCorreoElectronico = new TextBox();
            btnActualizar = new Button();
            comboxActivo = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.DarkCyan;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Lucida Sans Unicode", 21.75F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(886, 55);
            label1.TabIndex = 0;
            label1.Text = "Configuración de la Organización";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(80, 90);
            label2.Name = "label2";
            label2.Size = new Size(27, 21);
            label2.TabIndex = 1;
            label2.Text = "ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(80, 166);
            label3.Name = "label3";
            label3.Size = new Size(73, 21);
            label3.TabIndex = 2;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(80, 253);
            label4.Name = "label4";
            label4.Size = new Size(107, 21);
            label4.TabIndex = 3;
            label4.Text = "Razón Social";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(80, 361);
            label5.Name = "label5";
            label5.Size = new Size(153, 21);
            label5.TabIndex = 4;
            label5.Text = "Nro. Identificación";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(450, 90);
            label6.Name = "label6";
            label6.Size = new Size(83, 21);
            label6.TabIndex = 5;
            label6.Text = "Dirección";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(450, 166);
            label7.Name = "label7";
            label7.Size = new Size(77, 21);
            label7.TabIndex = 6;
            label7.Text = "Teléfono";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(450, 253);
            label8.Name = "label8";
            label8.Size = new Size(151, 21);
            label8.TabIndex = 7;
            label8.Text = "Correo Electrónico";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.Location = new Point(450, 361);
            label9.Name = "label9";
            label9.Size = new Size(61, 21);
            label9.TabIndex = 8;
            label9.Text = "Estado";
            // 
            // txtID
            // 
            txtID.BackColor = Color.LightGray;
            txtID.Enabled = false;
            txtID.Font = new Font("Segoe UI", 11F);
            txtID.Location = new Point(80, 114);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(250, 27);
            txtID.TabIndex = 9;
            // 
            // TxtNombre
            // 
            TxtNombre.Font = new Font("Segoe UI", 11F);
            TxtNombre.Location = new Point(80, 190);
            TxtNombre.Name = "TxtNombre";
            TxtNombre.Size = new Size(250, 27);
            TxtNombre.TabIndex = 10;
            // 
            // TxtRazonSocial
            // 
            TxtRazonSocial.Font = new Font("Segoe UI", 11F);
            TxtRazonSocial.Location = new Point(80, 277);
            TxtRazonSocial.Name = "TxtRazonSocial";
            TxtRazonSocial.Size = new Size(250, 27);
            TxtRazonSocial.TabIndex = 11;
            // 
            // txtNumeroIdentificacion
            // 
            txtNumeroIdentificacion.BackColor = Color.LightGray;
            txtNumeroIdentificacion.Enabled = false;
            txtNumeroIdentificacion.Font = new Font("Segoe UI", 11F);
            txtNumeroIdentificacion.Location = new Point(80, 385);
            txtNumeroIdentificacion.Name = "txtNumeroIdentificacion";
            txtNumeroIdentificacion.ReadOnly = true;
            txtNumeroIdentificacion.Size = new Size(250, 27);
            txtNumeroIdentificacion.TabIndex = 12;
            // 
            // txtDireccion
            // 
            txtDireccion.Font = new Font("Segoe UI", 11F);
            txtDireccion.Location = new Point(450, 114);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(350, 27);
            txtDireccion.TabIndex = 13;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 11F);
            txtTelefono.Location = new Point(450, 190);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(350, 27);
            txtTelefono.TabIndex = 14;
            // 
            // txtCorreoElectronico
            // 
            txtCorreoElectronico.Font = new Font("Segoe UI", 11F);
            txtCorreoElectronico.Location = new Point(450, 277);
            txtCorreoElectronico.Name = "txtCorreoElectronico";
            txtCorreoElectronico.Size = new Size(350, 27);
            txtCorreoElectronico.TabIndex = 15;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(40, 167, 69);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(350, 440);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(200, 35);
            btnActualizar.TabIndex = 23;
            btnActualizar.Text = "Guardar Cambios";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // comboxActivo
            // 
            comboxActivo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxActivo.Font = new Font("Segoe UI", 11F);
            comboxActivo.FormattingEnabled = true;
            comboxActivo.Location = new Point(451, 395);
            comboxActivo.Name = "comboxActivo";
            comboxActivo.Size = new Size(349, 28);
            comboxActivo.TabIndex = 24;
            // 
            // CP_Organizacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(886, 487);
            Controls.Add(comboxActivo);
            Controls.Add(btnActualizar);
            Controls.Add(txtCorreoElectronico);
            Controls.Add(txtTelefono);
            Controls.Add(txtDireccion);
            Controls.Add(txtNumeroIdentificacion);
            Controls.Add(TxtRazonSocial);
            Controls.Add(TxtNombre);
            Controls.Add(txtID);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CP_Organizacion";
            Text = "CP_Organizacion";
            Load += CP_Organizacion_Load;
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
        private Label label8;
        private Label label9;
        private TextBox txtID;
        private TextBox TxtNombre;
        private TextBox TxtRazonSocial;
        private TextBox txtNumeroIdentificacion;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtCorreoElectronico;
        private Button btnActualizar;
        private ComboBox comboxActivo;
    }
}