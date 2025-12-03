using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestionHospital.Utils
{
    public static class ValidadorPaciente
    {
        // 🔹 Método general que valida los campos usando switch
        private static bool ValidarCampo(string nombreCampo, string valor)
        {
            switch (nombreCampo)
            {
                case "Nombre":
                case "Apellido":
                    return Regex.IsMatch(valor, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

                case "Edad":
                    return int.TryParse(valor, out int edad) && edad >= 0 && edad <= 120;

                case "DNI":
                    return Regex.IsMatch(valor, @"^\d{8}$");

                case "Telefono":
                    return Regex.IsMatch(valor, @"^[0-9\s\-]{7,15}$");

                case "Domicilio":
                    // Solo permite letras, números, espacios, puntos, comas, grados, guiones y barras.
                    // Prohíbe arrobas (@) y numerales (#)
                    return Regex.IsMatch(valor, @"^[a-zA-Z0-9\s\.,°º\-\/]+$") &&
                           !valor.Contains("@") &&
                           !valor.Contains("#");

                default:
                    return true;
            }
        }

        // 🔹 Valida todos los campos antes de guardar
        public static bool ValidarCampos(TextBox txtNombre, TextBox txtApellido, TextBox txtEdad,
                                         TextBox txtDni, TextBox txtTelefono, TextBox txtDomicilio,
                                         DateTimePicker dtpFechaNacimiento)
        {
            // Campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtDni.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtDomicilio.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validaciones individuales con switch
            if (!ValidarCampo("Nombre", txtNombre.Text))
            {
                MessageBox.Show("El nombre solo debe contener letras.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Apellido", txtApellido.Text))
            {
                MessageBox.Show("El apellido solo debe contener letras.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Edad", txtEdad.Text))
            {
                MessageBox.Show("Ingrese una edad válida (entre 0 y 120).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("DNI", txtDni.Text))
            {
                MessageBox.Show("El DNI debe contener exactamente 8 números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Telefono", txtTelefono.Text))
            {
                MessageBox.Show("Ingrese un número de teléfono válido (solo números, espacios o guiones).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Domicilio", txtDomicilio.Text))
            {
                MessageBox.Show("El domicilio no puede contener caracteres especiales como @ o #.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtDomicilio.Text.Length < 5)
            {
                MessageBox.Show("El domicilio debe tener al menos 5 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Fecha de nacimiento
            DateTime nacimiento = dtpFechaNacimiento.Value;
            DateTime hoy = DateTime.Today;

            if (nacimiento > hoy)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser futura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 🔹 Coherencia entre edad y fecha de nacimiento
            int edadCalculada = hoy.Year - nacimiento.Year;
            if (nacimiento > hoy.AddYears(-edadCalculada)) edadCalculada--;

            if (int.TryParse(txtEdad.Text, out int edadIngresada) && Math.Abs(edadCalculada - edadIngresada) > 1)
            {
                MessageBox.Show($"La edad ingresada ({edadIngresada}) no coincide con la fecha de nacimiento seleccionada ({nacimiento:dd/MM/yyyy}).\n" +
                                $"Edad calculada: {edadCalculada} años.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


           
            // 🔹 Nueva coherencia entre DNI y Edad
            int dniNum = int.Parse(txtDni.Text);

            if (!EsDniCoherenteConEdad(dniNum, edadIngresada))
            {
                MessageBox.Show("El DNI ingresado no coincide con la edad aproximada del paciente.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            return true;
        }

        // 🔹 Permite solo letras
        public static void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
            
        }

        // 🔹 Permite solo números
        public static void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // 🔹 Calcula la edad automáticamente y verifica coherencia
        public static void CalcularEdad(DateTimePicker dtpFechaNacimiento, TextBox txtEdad)
        {
            DateTime nacimiento = dtpFechaNacimiento.Value;
            DateTime hoy = DateTime.Today;

            int edadCalculada = hoy.Year - nacimiento.Year;
            if (nacimiento.Date > hoy.AddYears(-edadCalculada)) edadCalculada--;
            if (edadCalculada < 0) edadCalculada = 0;

            if (string.IsNullOrWhiteSpace(txtEdad.Text) || !int.TryParse(txtEdad.Text, out int edadIngresada))
            {
                txtEdad.Text = edadCalculada.ToString();
                return;
            }

            if (Math.Abs(edadCalculada - edadIngresada) > 1)
            {
                MessageBox.Show($"La edad ingresada ({edadIngresada}) no coincide con la fecha de nacimiento seleccionada ({nacimiento:dd/MM/yyyy}).\n" +
                                $"Edad calculada: {edadCalculada} años.",
                                "Aviso de coherencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEdad.Text = edadCalculada.ToString();
            }
            else
            {
                txtEdad.Text = edadCalculada.ToString();
            }
        }

        // 🔹 Verifica coherencia entre DNI y Edad
        private static bool EsDniCoherenteConEdad(int dni, int edad)
        {
            if (edad >= 60)
                return dni < 25000000;

            if (edad >= 40)
                return dni >= 20000000 && dni < 35000000;

            if (edad >= 20)
                return dni >= 30000000 && dni < 50000000;

            if (edad >= 10)
                return dni >= 45000000 && dni < 60000000;

            if (edad < 10)
                return dni >= 60000000;

            return true;
        }




    }
}
