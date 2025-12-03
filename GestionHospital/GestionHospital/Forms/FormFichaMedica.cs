using GestionHospital.Data;
using GestionHospital.Models;
using GestionHospital.Utils;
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
    public partial class FormFichaMedica : Form
    {
        private PacienteRepository pacienteRepo = new PacienteRepository();
        private FichaMedicaRepository fichaRepo = new FichaMedicaRepository();
        private Paciente pacienteSeleccionado;


        public FormFichaMedica()
        {
            InitializeComponent();
            panelFicha.Visible = false;
            CargarPacientes();
        }



        private void FormFichaMedica_Load(object sender, EventArgs e)
        {
            CargarPacientes();
        }

        private void CargarPacientes(string filtro = "")
        {
            var lista = pacienteRepo.ObtenerTodos();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                filtro = filtro.ToLower();
                lista = lista.Where(p =>
                    p.Nombre.ToLower().Contains(filtro) ||
                    p.Apellido.ToLower().Contains(filtro)
                ).ToList();
            }

            dgvPacientes.AutoGenerateColumns = false; // 🔸 Desactiva la autogeneración
            dgvPacientes.DataSource = null;

            // 🔹 Si aún no tiene columnas, las agregamos manualmente:
            if (dgvPacientes.Columns.Count == 0)
            {
                dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
                dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Nombre", Width = 100 });
                dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Apellido", HeaderText = "Apellido", Width = 100 });
                dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DNI", HeaderText = "DNI", Width = 100 });
                dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefono", HeaderText = "Teléfono", Width = 100 });
                dgvPacientes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Edad", HeaderText = "Edad", Width = 50 });
            }

            dgvPacientes.DataSource = lista;
        }


        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtener directamente el objeto Paciente desde la fila seleccionada
                var paciente = (Paciente)dgvPacientes.Rows[e.RowIndex].DataBoundItem;
                pacienteSeleccionado = paciente;
                // Mostrar panel al seleccionar paciente
                panelFicha.Visible = true;

                // Cargar la ficha médica asociada
                CargarFichaMedica(pacienteSeleccionado.Id);
            }
        }


        private void CargarFichaMedica(int pacienteId)
        {
            var ficha = fichaRepo.ObtenerPorPacienteId(pacienteId);
            if (ficha != null)
            {
                lblConsultas.Text =
                    ficha.HistorialConsultas.Count > 0
                    ? string.Join("\n• ", ficha.HistorialConsultas.Prepend("Consultas:"))
                    : "Consultas: (sin registros)";

                lblDiagnosticos.Text =
                    ficha.Diagnosticos.Count > 0
                    ? string.Join("\n• ", ficha.Diagnosticos.Prepend("Diagnósticos:"))
                    : "Diagnósticos: (sin registros)";

                lblPrescripciones.Text =
                    ficha.Prescripciones.Count > 0
                    ? string.Join("\n• ", ficha.Prescripciones.Prepend("Prescripciones:"))
                    : "Prescripciones: (sin registros)";

                lblObservaciones.Text =
                    !string.IsNullOrEmpty(ficha.Observaciones)
                    ? $"Observaciones:\n{ficha.Observaciones}"
                    : "Observaciones: (sin observaciones)";
            }
            else
            {
                // Si el paciente no tiene ficha aún
                lblConsultas.Text = "Consultas: (sin registros)";
                lblDiagnosticos.Text = "Diagnósticos: (sin registros)";
                lblPrescripciones.Text = "Prescripciones: (sin registros)";
                lblObservaciones.Text = "Observaciones: (sin registros)";
            }
        }



        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Intentando guardar ficha para PacienteId = {pacienteSeleccionado?.Id}");
            if (pacienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un paciente primero.");
                return;
            }
            // 🔹 Validación de ficha médica ANTES de guardar
            if (!ValidadorFicha.Validar(txtConsultas, txtDiagnosticos, txtPrescripciones, txtObservaciones))
                return;
            var fichaExistente = fichaRepo.ObtenerPorPacienteId(pacienteSeleccionado.Id);
            var ficha = new FichaMedica(pacienteSeleccionado.Id)
            {
                HistorialConsultas = new List<string>(txtConsultas.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)),
                Diagnosticos = new List<string>(txtDiagnosticos.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)),
                Prescripciones = new List<string>(txtPrescripciones.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)),
                Observaciones = txtObservaciones.Text.Trim()
            };

            if (fichaExistente == null)
                fichaRepo.Insertar(ficha);
            else
                fichaRepo.Actualizar(ficha);

            MessageBox.Show("Ficha médica guardada correctamente.");
            CargarPacientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (pacienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un paciente para eliminar su ficha médica.");
                return;
            }

            var confirm = MessageBox.Show("¿Está seguro de eliminar la ficha médica de este paciente?", "Confirmar eliminación", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                fichaRepo.EliminarPorPacienteId(pacienteSeleccionado.Id);
                MessageBox.Show("Ficha médica eliminada correctamente.");
                CargarFichaMedica(pacienteSeleccionado.Id);
            }
            CargarPacientes();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarPacientes(txtBuscar.Text.Trim());
        }

        
    }
}
