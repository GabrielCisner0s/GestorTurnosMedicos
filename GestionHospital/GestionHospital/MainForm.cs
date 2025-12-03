using GestionHospital.Data;
using GestionHospital.Forms;
using GestionHospital.Models;
using System.Runtime.InteropServices;

namespace GestionHospital
{
    public partial class MainForm : Form
    {

        private Usuario usuarioActual;


        // Importamos funciones de la API de Windows
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        // Constantes para mover la ventana
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;



        public MainForm(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            this.Load += MainForm_Load;
            lblUsuario.Text = $"{usuarioActual.NombreCompleto} ({usuarioActual.Rol})";


        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            ConfigurarInterfazSegunRol(usuarioActual.Rol);
        }




        // 🔹 Configurar botones visibles según el rol
        private void ConfigurarInterfazSegunRol(string rol)
        {
            

            switch (rol.ToLower())
            {
                case "administrador":

                    // puede ver todo
                    break;

                case "medico":
                    btnPaciente.Visible = false;
                    btnReportes.Visible = false;
                    break;

                case "paciente":
                    btnMedico.Visible = false;
                    btnDiagnostico.Visible = false;
                    btnPaciente.Visible = false;
                    break;
            }
            flowLayoutPanelBotones.PerformLayout(); // fuerza el reordenamiento visual
        }











        //botones de acceso a los formularios
        private void btnPaciente_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FormPaciente());
        }

        private void btnMedico_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FormMedico());
        }

        private void btnDiagnostico_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FormFichaMedica());

        }

        private void btnTurnos_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FormTurno());
        }
        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FormReporte());
        }

       


        //metodo para ajustar el form al panelContenido
        private void AbrirFormularioEnPanel(Form formHijo)
        {
            panelContenido.Controls.Clear(); // limpia el panel donde mostrarás el formulario
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(formHijo);
            formHijo.Show();
        }








        //botones de la esquina superior
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            btnMaximizar.Visible = false;
            btnRestaurar.Visible = true;
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            btnRestaurar.Visible = false;
            btnMaximizar.Visible = true;
        }




        //metodo para movimiento de la ventana
        private void panelNav_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panelContenido.Controls.Clear();
            
        }
    }
}
