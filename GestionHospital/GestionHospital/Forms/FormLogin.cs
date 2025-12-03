using GestionHospital.Data;
using GestionHospital.Models;
using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionHospital.Forms
{
    public partial class FormLogin : Form
    {
        private UsuarioRepository usuarioRepo;
        public string UsuarioLogueado { get; private set; }




        public FormLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            usuarioRepo = new UsuarioRepository();
            pnlRegistro.Visible = false; // Ocultar panel de registro al inicio
            CargarRoles();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contraseña = txtContraseña.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña.");
                return;
            }

            var user = usuarioRepo.ObtenerPorCredenciales(usuario, contraseña);

            if (user == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            MessageBox.Show($"Bienvenido {user.NombreCompleto} ({user.Rol})", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);


            AbrirFormularioPorRol(user);
        }


        private void AbrirFormularioPorRol(Usuario user)
        {
            this.Hide();
            var main = new MainForm(user);
            main.ShowDialog();
            this.Close();
        }


        //metodo cargarRoles
        private void CargarRoles()
        {
            cbRol.Items.AddRange(new string[] { "administrador", "medico", "paciente" });
            cbRol.SelectedIndex = 0;
        }

        //boton registrar
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNuevoUsuario.Text.Trim();
            string pass = txtNuevaContraseña.Text.Trim();
            string rol = cbRol.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(rol))
            {
                MessageBox.Show("Complete todos los campos antes de registrar el usuario.");
                return;
            }

            try
            {
                var nuevo = new Usuario
                {
                    NombreUsuario = nombre,
                    Contraseña = pass,
                    Rol = rol,
                    NombreCompleto = nombre
                };

                usuarioRepo.Insertar(nuevo);
                MessageBox.Show("Usuario creado correctamente. Ahora puede iniciar sesión.");

                // limpiar y ocultar el panel
                txtNuevoUsuario.Clear();
                txtNuevaContraseña.Clear();
                cbRol.SelectedIndex = -1;
                pnlRegistro.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar usuario: " + ex.Message);
            }
        }


        //boton mostrar_registro
        private void btnRegistro_Click(object sender, EventArgs e)
        {
            pnlRegistro.Visible = !pnlRegistro.Visible;
        }


        //boton cerrar
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //boton volver atras
        private void btnAtras_Click(object sender, EventArgs e)
        {
            pnlRegistro.Visible = false;
        }





        

    }
}

