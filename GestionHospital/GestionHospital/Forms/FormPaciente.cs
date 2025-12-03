using GestionHospital.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using GestionHospital.Data;
using GestionHospital.Utils;
using GestionHospital.Forms;

namespace GestionHospital.Forms
{
    public partial class FormPaciente : Form
    {


        private readonly PacienteRepository repo = new PacienteRepository();
        private int idSeleccionado = -1;
        private Paciente pacienteSeleccionado = null;




        public FormPaciente()
        {
            InitializeComponent();
            CargarPacientes();
            ConfigurarControles();
        }




        private void FormPaciente_Load(object sender, EventArgs e)
        {
          
            try
            {
                Database.Inicializar();
                CargarPacientes();
                // Asignar validaciones en tiempo real
                txtNombre.KeyPress += GestionHospital.Utils.ValidadorPaciente.SoloLetras_KeyPress;
                txtApellido.KeyPress += GestionHospital.Utils.ValidadorPaciente.SoloLetras_KeyPress;
                txtDni.KeyPress += GestionHospital.Utils.ValidadorPaciente.SoloNumeros_KeyPress;
                txtEdad.KeyPress += GestionHospital.Utils.ValidadorPaciente.SoloNumeros_KeyPress;
                txtTelefono.KeyPress += GestionHospital.Utils.ValidadorPaciente.SoloNumeros_KeyPress;

                // Calcular edad automáticamente al cambiar la fecha
                dtpFechaNacimiento.ValueChanged += (s, ev) =>
                {
                    GestionHospital.Utils.ValidadorPaciente.CalcularEdad(dtpFechaNacimiento, txtEdad);
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pacientes: " + ex.Message);
            }
            
        }




        // 🔹 Configura opciones iniciales
        private void ConfigurarControles()
        {
            cbGenero.Items.Clear();
            cbGenero.Items.AddRange(new[] { "Masculino", "Femenino", "Otro" });
            cbGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGenero.SelectedIndex = 0;
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
        }


        // 🔹 Carga todos los pacientes en el DataGridView (con o sin filtro)
        private void CargarPacientes(string filtro = "")
        {
            try
            {
                var lista = repo.ObtenerTodos();

                if (!string.IsNullOrWhiteSpace(filtro))
                    lista = lista.Where(p => p.Nombre.ToLower().Contains(filtro.ToLower())).ToList();

                dgvPacientes.DataSource = lista;
                Console.WriteLine("Pacientes cargados: " + lista.Count);
                dgvPacientes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pacientes: " + ex.Message);
            }
        }





        // 🔹 Guarda un nuevo paciente
        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!GestionHospital.Utils.ValidadorPaciente.ValidarCampos(
                txtNombre, txtApellido, txtEdad, txtDni, txtTelefono, txtDomicilio, dtpFechaNacimiento))
                return;

            var p = new Paciente
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                DNI = txtDni.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Edad = int.TryParse(txtEdad.Text, out int edad) ? edad : 0,
                Genero = cbGenero.SelectedItem?.ToString() ?? "",
                Domicilio = txtDomicilio.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Value
            };

            try
            {
                if (idSeleccionado == -1)
                {
                    repo.Insertar(p);
                    MessageBox.Show("Paciente agregado correctamente.");
                }
                else
                {
                    repo.Actualizar(idSeleccionado, p);
                    MessageBox.Show("Paciente actualizado correctamente.");
                }

                LimpiarCampos();
                CargarPacientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar paciente: " + ex.Message);
            }

        }





        // 🔹 Elimina el paciente seleccionado
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1)
            {
                MessageBox.Show("Seleccione un paciente para eliminar.");
                return;
            }

            var confirm = MessageBox.Show("¿Está seguro de eliminar este paciente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No) return;

            try
            {
                repo.Eliminar(idSeleccionado);
                LimpiarCampos();
                CargarPacientes();
                MessageBox.Show("Paciente eliminado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar paciente: " + ex.Message);
            }
        }




        // 🔹 Filtro dinámico de búsqueda
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarPacientes(txtBuscar.Text);
        }



        // 🔹 Selecciona un paciente del DataGridView
        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvPacientes.Rows[e.RowIndex];
            if (fila?.Cells["Id"].Value == null) return;

            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
            txtEdad.Text = fila.Cells["Edad"].Value.ToString();
            txtDni.Text = fila.Cells["DNI"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtDomicilio.Text = fila.Cells["Domicilio"].Value.ToString();

            string genero = fila.Cells["Genero"].Value.ToString();

            if (cbGenero.Items.Contains(genero))
                cbGenero.SelectedItem = genero;

            if (DateTime.TryParse(fila.Cells["FechaNacimiento"].Value.ToString(), out DateTime fecha))
                dtpFechaNacimiento.Value = fecha;
        }




        // 🔹 Limpia los campos y resetea la selección
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtDomicilio.Clear();
            cbGenero.SelectedIndex = 0;
            dtpFechaNacimiento.Value = DateTime.Now;
            idSeleccionado = -1;
            dgvPacientes.ClearSelection();
            pacienteSeleccionado = null;
        }

       

    }
}