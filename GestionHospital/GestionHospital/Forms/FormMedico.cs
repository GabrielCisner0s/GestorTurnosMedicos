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
    public partial class FormMedico : Form
    {

        private readonly MedicoRepository repo = new MedicoRepository();
        private int medicoSeleccionadoId = 0;



        public FormMedico()
        {
            InitializeComponent();
            Database.Inicializar();
            CargarMedicos();
            ConfigurarControles();

        }



        private void FormMedico_Load(object sender, EventArgs e)
        {

            // Eventos KeyPress
            
            txtNombre.KeyPress += GestionHospital.Utils.ValidadorMedico.SoloLetras_KeyPress;
            txtApellido.KeyPress += GestionHospital.Utils.ValidadorMedico.SoloLetras_KeyPress;
            txtDni.KeyPress += GestionHospital.Utils.ValidadorMedico.SoloNumeros_KeyPress;
            txtTelefono.KeyPress += GestionHospital.Utils.ValidadorMedico.SoloNumeros_KeyPress;
            txtEdad.KeyPress += GestionHospital.Utils.ValidadorMedico.SoloNumeros_KeyPress;
            
            // Calcular edad automáticamente
            dtpFechaNacimiento.ValueChanged += (s, ev) =>
            {
                GestionHospital.Utils.ValidadorMedico.CalcularEdad(dtpFechaNacimiento, txtEdad);
            };
        }





        //configura controles iniciales
        private void ConfigurarControles()
        {
            cmbEspecialidad.Items.AddRange(new string[]
            {
                "Neurologo", "Cardiologo", "Gastroenterologo",
                "Ginecologo", "Medico General", "Cirujano", "Dermatologo"
            });
            cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbGenero.Items.AddRange(new string[]
            {
                "Masculino", "Femenino", "Otro"
            });
            cmbGenero.DropDownStyle = ComboBoxStyle.DropDownList;

        }


        //btn Guardar
        private void btnGuardar_Click(object sender, EventArgs e)
        {


            if (!GestionHospital.Utils.ValidadorMedico.ValidarCampos(
                txtNombre, txtApellido, txtDni, txtTelefono, txtEmail, txtEdad,
                txtDomicilio, txtMatricula, cmbGenero, cmbEspecialidad, dtpFechaNacimiento))
            {
                return;
            }

            string matricula = medicoSeleccionadoId == 0 ? GenerarMatricula() : txtMatricula.Text;

            var medico = new Medico
            {
                Id = medicoSeleccionadoId,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Dni = txtDni.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Edad = int.TryParse(txtEdad.Text, out int edad) ? edad : 0,
                Genero = cmbGenero.SelectedItem?.ToString() ?? "",
                Domicilio = txtDomicilio.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Value,
                Especialidad = cmbEspecialidad.SelectedItem.ToString(),

                // ✅ Aquí agregamos el prefijo "MP" a la matrícula ingresada
                MatriculaProfesional = FormatearMatricula(txtMatricula.Text)
            };

            if (medicoSeleccionadoId == 0)
            {
                repo.Insertar(medico);
                MessageBox.Show($"Médico agregado correctamente. Matrícula: {matricula}");
            }
            else
            {
                repo.Actualizar(medico);
                MessageBox.Show("Médico actualizado correctamente.");
            }
            LimpiarCampos();
            CargarMedicos();

        }

        //DataGridView Medicos
        private void dgvMedicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvMedicos.Rows[e.RowIndex];
                medicoSeleccionadoId = Convert.ToInt32(fila.Cells["Id"].Value);
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
                txtDni.Text = fila.Cells["Dni"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtEmail.Text = fila.Cells["Email"].Value.ToString();
                txtEdad.Text = fila.Cells["Edad"].Value.ToString();
                cmbGenero.SelectedItem = fila.Cells["Genero"].Value.ToString();
                txtDomicilio.Text = fila.Cells["Domicilio"].Value.ToString();
                if (DateTime.TryParse(fila.Cells["FechaNacimiento"].Value.ToString(), out DateTime fecha))
                    dtpFechaNacimiento.Value = fecha;
                cmbEspecialidad.SelectedItem = fila.Cells["Especialidad"].Value.ToString();
                txtMatricula.Text = fila.Cells["MatriculaProfesional"].Value.ToString();
            }
        }


        //btn Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (medicoSeleccionadoId == 0)
            {
                MessageBox.Show("Seleccione un médico para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Desea eliminar este médico?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                repo.Eliminar(Convert.ToString(medicoSeleccionadoId));
                MessageBox.Show("Médico eliminado correctamente.");
                LimpiarCampos();
                CargarMedicos();
            }
        }

        //metodo CargarMedicos
        private void CargarMedicos(string filtro = "")
        {
            try
            {
                var lista = repo.ObtenerTodos();

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    filtro = filtro.ToLower();
                    lista = lista.Where(m =>
                        m.Nombre.ToLower().Contains(filtro) ||
                        m.Apellido.ToLower().Contains(filtro) ||
                        m.Especialidad.ToLower().Contains(filtro)
                    ).ToList();
                }

                dgvMedicos.DataSource = null;
                dgvMedicos.DataSource = lista;
                dgvMedicos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar médicos: " + ex.Message);
            }
        }



        //metodo limpiarCampos
        private void LimpiarCampos()
        {
            medicoSeleccionadoId = 0;
            txtNombre.Clear();
            txtApellido.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtEdad.Clear();
            txtDomicilio.Clear();
            txtMatricula.Clear();
            cmbGenero.SelectedIndex = -1;
            cmbEspecialidad.SelectedIndex = -1;
            dtpFechaNacimiento.Value = DateTime.Now;

        }


        //Metodo generar matricula
        private string GenerarMatricula()
        {
            Random rnd = new Random();
            int numero = rnd.Next(1000, 10000);
            return $"MP{numero}";
        }


        //metodo cargar medicos
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarMedicos(txtBuscar.Text);
        }

        //metodo para agregar MP
        private string FormatearMatricula(string matricula)
        {
            matricula = matricula.Trim();

            // Si el usuario ya escribió MP al principio, no duplicar
            if (matricula.StartsWith("MP", StringComparison.OrdinalIgnoreCase))
                return matricula.ToUpper();

            // Si solo puso números o letras, agregamos el prefijo MP
            return "MP" + matricula.ToUpper();
        }

    }
}
