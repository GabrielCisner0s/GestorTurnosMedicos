using GestionHospital.Data;
using GestionHospital.Models;
using GestionHospital.Utils;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestionHospital.Forms
{
    public partial class FormTurno : Form
    {
        private readonly TurnoRepository turnoRepo = new TurnoRepository();
        private readonly PacienteRepository pacienteRepo = new PacienteRepository();
        private readonly MedicoRepository medicoRepo = new MedicoRepository();

        private Turno turnoSeleccionado;

        public FormTurno()
        {
            InitializeComponent();
            //porcion de codigo agregado modifica fecha y hora
            dtpFechaHora.Format = DateTimePickerFormat.Custom;
            dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaHora.ShowUpDown = true; // muestra selector de hora
            CargarCombos();
            CargarTurnos();
        }

        // 🔹 Cargar pacientes y médicos en los combos
        private void CargarCombos()
        {
            // 🔹 Pacientes
            var pacientes = pacienteRepo.ObtenerTodos()
                .Select(p => new
                {
                    p.Id,
                    NombreCompleto = $"{p.Nombre} {p.Apellido}"
                })
                .ToList();

            cmbPacientes.DataSource = pacientes;
            cmbPacientes.DisplayMember = "NombreCompleto";
            cmbPacientes.ValueMember = "Id";
            cmbPacientes.SelectedIndex = -1;

            // 🔹 Médicos
            var medicos = medicoRepo.ObtenerTodos()
                .Select(m => new
                {
                    m.Id,
                    NombreCompleto = $"{m.Nombre} {m.Apellido}"
                })
                .ToList();

            cmbMedicos.DataSource = medicos;
            cmbMedicos.DisplayMember = "NombreCompleto";
            cmbMedicos.ValueMember = "Id";
            cmbMedicos.SelectedIndex = -1;
        }

        // 🔹 Cargar todos los turnos en el DataGridView
        private void CargarTurnos()
        {

            var turnos = turnoRepo.ObtenerTodos();

            // 🔹 Combinar datos con nombres completos
            var lista = turnos.Select(t =>
            {
                var paciente = pacienteRepo.ObtenerPorId(t.PacienteId);
                var medico = medicoRepo.ObtenerPorId(t.MedicoId);

                return new
                {
                    t.Id,
                    Paciente = paciente != null ? $"{paciente.Nombre} {paciente.Apellido}" : "Desconocido",
                    Medico = medico != null ? $"{medico.Nombre} {medico.Apellido}" : "Desconocido",
                    t.FechaHora,
                    t.Motivo
                };
            }).ToList();

            dgvTurnos.DataSource = lista;
            dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // 🔹 Botón Guardar
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbPacientes.SelectedValue == null || cmbMedicos.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un paciente y un médico.");
                return;
            }

            // 🔹 Validar MOTIVO usando la nueva clase
            if (!ValidadorTurno.ValidarMotivo(txtMotivo.Text))
                return;

            // 🔹 Validar fecha futura
            if (dtpFechaHora.Value <= DateTime.Now)
            {
                MessageBox.Show("La fecha del turno debe ser futura. No puede elegir una fecha o hora pasada.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int pacienteId = Convert.ToInt32(cmbPacientes.SelectedValue);
            int medicoId = Convert.ToInt32(cmbMedicos.SelectedValue);

            var turno = new Turno
            {
                PacienteId = pacienteId,
                MedicoId = medicoId,
                FechaHora = dtpFechaHora.Value,
                Motivo = txtMotivo.Text
            };

            turnoRepo.Insertar(turno);
            MessageBox.Show("Turno guardado correctamente.");

            CargarTurnos();
            LimpiarCampos();
        }

        // 🔹 Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvTurnos.CurrentRow.Cells["Id"].Value);
                turnoRepo.Eliminar(id);
                CargarTurnos();
            }
        }

        // 🔹 Al hacer click en una fila
        private void dgvTurnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var id = Convert.ToInt32(dgvTurnos.Rows[e.RowIndex].Cells["Id"].Value);
                turnoSeleccionado = turnoRepo.ObtenerPorId(id);

                if (turnoSeleccionado != null)
                {
                    cmbPacientes.SelectedValue = turnoSeleccionado.PacienteId;
                    cmbMedicos.SelectedValue = turnoSeleccionado.MedicoId;
                    dtpFechaHora.Value = turnoSeleccionado.FechaHora;
                    txtMotivo.Text = turnoSeleccionado.Motivo;
                }
            }
        }

        // 🔹 Limpiar campos
        private void LimpiarCampos()
        {
            cmbPacientes.SelectedIndex = -1;
            cmbMedicos.SelectedIndex = -1;
            txtMotivo.Clear();
            dtpFechaHora.Value = DateTime.Now;
        }



        private void txtBuscarPaciente_TextChanged(object sender, EventArgs e)
        {
            string textoBusqueda = txtBuscarPaciente.Text.Trim();

            if (string.IsNullOrEmpty(textoBusqueda))
            {
                CargarTurnos(); // Mostrar todos si está vacío
            }
            else
            {
                BuscarTurnosPorPaciente(textoBusqueda);
            }
        }




        private void BuscarTurnosPorPaciente(string nombre)
        {
            var turnos = turnoRepo.ObtenerTodos();

            var lista = turnos.Select(t =>
            {
                var paciente = pacienteRepo.ObtenerPorId(t.PacienteId);
                var medico = medicoRepo.ObtenerPorId(t.MedicoId);

                return new
                {
                    t.Id,
                    Paciente = paciente != null ? $"{paciente.Nombre} {paciente.Apellido}" : "Desconocido",
                    Medico = medico != null ? $"{medico.Nombre} {medico.Apellido}" : "Desconocido",
                    t.FechaHora,
                    t.Motivo
                };
            })
            .Where(x => x.Paciente.ToLower().Contains(nombre.ToLower()))
            .ToList();

            dgvTurnos.DataSource = lista;
        }



    }
}
