using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestionHospital.Utils
{
    public static class ValidadorFicha
    {
        // 🔹 Caracteres permitidos en textos médicos
        private static readonly Regex regexTexto = new Regex(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s\.,;:()\/\-]+$");

        // 🔹 Valida todos los campos antes de guardar
        public static bool Validar(TextBox txtConsultas, TextBox txtDiagnosticos,
                                   TextBox txtPrescripciones, TextBox txtObservaciones)
        {
            // Validar contenido mínimo
            if (CamposVacios(txtConsultas, txtDiagnosticos, txtPrescripciones, txtObservaciones))
            {
                MessageBox.Show("La ficha médica no puede estar completamente vacía.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validar contenido por campo
            if (!ValidarContenido(txtConsultas, "Consultas")) return false;
            if (!ValidarContenido(txtDiagnosticos, "Diagnósticos")) return false;
            if (!ValidarContenido(txtPrescripciones, "Prescripciones")) return false;
            if (!ValidarContenido(txtObservaciones, "Observaciones")) return false;

            return true;
        }

        // 🔹 Revisa si todos los campos están vacíos
        private static bool CamposVacios(params TextBox[] campos)
        {
            return campos.All(t => string.IsNullOrWhiteSpace(t.Text));
        }

        // 🔹 Regla general de validación
        private static bool ValidarContenido(TextBox txt, string nombreCampo)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
                return true; // Puede estar vacío, pero no todos a la vez

            string texto = txt.Text.Trim();
            string[] lineas = texto.Split(new[] { Environment.NewLine }, StringSplitOptions.None);

            foreach (var linea in lineas)
            {
                string l = linea.Trim();

                if (l.Length == 0)
                    continue; // Permitimos líneas en blanco aisladas

                // Validación de caracteres permitidos
                if (!regexTexto.IsMatch(l))
                {
                    MessageBox.Show($"{nombreCampo}: contiene caracteres no permitidos.\n" +
                                    "Evite símbolos como @, #, %, $, etc.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Longitud mínima razonable
                if (l.Length < 3)
                {
                    MessageBox.Show($"{nombreCampo}: cada línea debe tener al menos 3 caracteres.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }
    }
}
