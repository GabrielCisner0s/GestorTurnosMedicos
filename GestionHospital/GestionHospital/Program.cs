using GestionHospital.Data;
using GestionHospital.Forms;
using System;
using System.Windows.Forms;

namespace GestionHospital
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Inicializa la base de datos (si falla, queremos ver el error)
                Database.Inicializar();

                // Muestra el login primero
                Application.Run(new FormLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar el programa:\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }
    }
}
