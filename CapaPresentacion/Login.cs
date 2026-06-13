using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using CapaNegocio;
using CapaEntidad;

namespace CapaPresentacion
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {

            txtUsuario.Text = "admin@sistema.in";
            txtPassword.Text = "admin123";

            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Por favor, ingrese un usuario y contraseña válidos.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Usuario usuario = new CN_Usuario().ValidarUsuario(txtUsuario.Text, txtPassword.Text);


            if (usuario != null)
            {
                Dashboard formDashboard = new Dashboard();

                formDashboard.Show();
                this.Hide();

                formDashboard.FormClosing += frm_closing;

            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsuario.Clear();
                txtPassword.Clear();
            }


        }

        private void frm_closing(object sender, FormClosingEventArgs e) // anidarlo a un boton para que redirija al login
        {
            txtUsuario.Text = "";
            txtPassword.Text = "";
            this.Show();
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
