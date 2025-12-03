using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestionHospital.Utils
{
    public static class ValidadorTurno
    {
        // Permitir: letras, números, espacios, comas, puntos, guiones, paréntesis
        // Prohibir: símbolos como @ # $ % & * etc.
        private static readonly Regex regexMotivo =
            new Regex(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s\.,\-()]+$");

        public static bool ValidarMotivo(string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                MessageBox.Show("Debe ingresar un motivo para el turno.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (motivo.Length < 3)
            {
                MessageBox.Show("El motivo debe tener al menos 3 caracteres.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!regexMotivo.IsMatch(motivo))
            {
                MessageBox.Show("El motivo contiene caracteres no permitidos.\n" +
                                "No se permiten símbolos como @, #, $, %, &, etc.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}

