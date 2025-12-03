using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestionHospital.Utils
{
    public static class ValidadorMedico
    {
        // 🔹 Método general que valida cada campo con switch
        private static bool ValidarCampo(string nombreCampo, string valor)
        {
            switch (nombreCampo)
            {
                case "Nombre":
                case "Apellido":
                    return Regex.IsMatch(valor, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");

                case "DNI":
                    return Regex.IsMatch(valor, @"^\d{8}$");

                case "Edad":
                    return int.TryParse(valor, out int edad) && edad >= 0 && edad <= 120;

                case "Telefono":

                    return Regex.IsMatch(valor, @"^[0-9\s\-]{7,15}$");

                case "Email":
                    return Regex.IsMatch(valor, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

                case "Domicilio":
                    return Regex.IsMatch(valor, @"^[a-zA-Z0-9\s\.,°º\-\/]+$") && !valor.Contains("@");

                default:
                    return true;
            }
        }

        // 🔹 Valida todos los campos del médico antes de guardar
        public static bool ValidarCampos(TextBox txtNombre, TextBox txtApellido, TextBox txtDni,
                                         TextBox txtTelefono, TextBox txtEmail, TextBox txtEdad,
                                         TextBox txtDomicilio, TextBox txtMatricula, ComboBox cmbGenero, ComboBox cmbEspecialidad,
                                         DateTimePicker dtpFechaNacimiento)
        {
            // 🔸 1. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtDni.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtDomicilio.Text) ||
                string.IsNullOrWhiteSpace(txtMatricula.Text) ||
                cmbGenero.SelectedIndex == -1 ||
                cmbEspecialidad.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 🔸 2. Validaciones individuales con switch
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

            if (!ValidarCampo("DNI", txtDni.Text))
            {
                MessageBox.Show("El DNI debe contener exactamente 8 números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Edad", txtEdad.Text))
            {
                MessageBox.Show("Ingrese una edad válida (entre 0 y 120).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Telefono", txtTelefono.Text))
            {
                MessageBox.Show("Ingrese un número de teléfono válido (solo números, espacios o guiones).",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Email", txtEmail.Text))
            {
                MessageBox.Show("Ingrese un correo electrónico válido.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidarCampo("Domicilio", txtDomicilio.Text))
            {
                MessageBox.Show("El domicilio no puede contener caracteres especiales como @ o #.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtDomicilio.Text.Length < 5)
            {
                MessageBox.Show("El domicilio debe tener al menos 5 caracteres.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 🔸 3. Validar coherencia entre fecha de nacimiento y edad
            DateTime nacimiento = dtpFechaNacimiento.Value;
            if (nacimiento > DateTime.Now)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser futura.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int edadCalculada = CalcularEdadDesdeFecha(nacimiento);
            if (int.TryParse(txtEdad.Text, out int edadIngresada))
            {
                if (Math.Abs(edadCalculada - edadIngresada) > 1)
                {
                    MessageBox.Show($"La edad ingresada ({edadIngresada}) no coincide con la fecha de nacimiento seleccionada ({edadCalculada} años).",
                                    "Validación de coherencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // Matricula: no vacía y solo letras/números
            if (string.IsNullOrWhiteSpace(txtMatricula.Text) ||
                !Regex.IsMatch(txtMatricula.Text, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Ingrese una matrícula válida (solo letras o números, sin espacios ni símbolos).",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // 🔹 Calcular edad desde una fecha de nacimiento
        private static int CalcularEdadDesdeFecha(DateTime nacimiento)
        {
            DateTime hoy = DateTime.Today;
            int edad = hoy.Year - nacimiento.Year;
            if (nacimiento.Date > hoy.AddYears(-edad)) edad--;
            return edad < 0 ? 0 : edad;
        }
        
        // 🔹 Permitir solo letras (para eventos KeyPress)
        public static void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        // 🔹 Permitir solo números (para eventos KeyPress)
        public static void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
        
        // 🔹 Calcular edad automáticamente al cambiar la fecha de nacimiento
        public static void CalcularEdad(DateTimePicker dtpFechaNacimiento, TextBox txtEdad)
        {
            int edad = CalcularEdadDesdeFecha(dtpFechaNacimiento.Value);
            txtEdad.Text = edad.ToString();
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
