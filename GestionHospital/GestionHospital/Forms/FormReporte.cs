using GestionHospital.Data;
using GestionHospital.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
namespace GestionHospital.Forms
{
    public partial class FormReporte : Form
    {
        private PacienteRepository pacienteRepo;
        private FichaMedicaRepository fichaRepo;
        private Paciente pacienteSeleccionado;

        public FormReporte()
        {
            InitializeComponent();
            pacienteRepo = new PacienteRepository();
            fichaRepo = new FichaMedicaRepository();
            CargarPacientes();
        }



        // Cargar todos los pacientes
        private void CargarPacientes()
        {
            dgvPacientes.DataSource = pacienteRepo.ObtenerTodos();
        }



        // Buscar dinámicamente
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                CargarPacientes();
                return;
            }

            var lista = pacienteRepo.ObtenerTodos()
                .Where(p =>
                    $"{p.Nombre} {p.Apellido}".ToLower().Contains(texto.ToLower()) ||
                    p.Id.ToString() == texto)
                .ToList();

            dgvPacientes.DataSource = lista;
        }


        // Seleccionar paciente
        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int pacienteId = Convert.ToInt32(dgvPacientes.Rows[e.RowIndex].Cells["Id"].Value);
                pacienteSeleccionado = pacienteRepo.ObtenerPorId(pacienteId);
                MostrarDetallePaciente(pacienteSeleccionado);
            }
        }


        // Mostrar detalle del paciente + ficha médica
        private void MostrarDetallePaciente(Paciente paciente)
        {
            if (paciente == null)
            {
                lblDetalle.Text = "No se encontró el paciente.";
                return;
            }

            var ficha = fichaRepo.ObtenerPorPacienteId(paciente.Id);

            lblDetalle.Text =
                            $"📋 DATOS DEL PACIENTE\n\n" +
                            $"Nombre: {paciente.Nombre} {paciente.Apellido}\n" +
                            $"DNI: {paciente.DNI}\n" +
                            $"Teléfono: {paciente.Telefono}\n\n" +
                            $"🩺 FICHA MÉDICA\n\n" +
                            (ficha != null
                                ? $"Historial de Consultas:\n{(ficha.HistorialConsultas != null ? string.Join("\n- ", ficha.HistorialConsultas) : "Sin registros")}\n\n" +
                                  $"Diagnósticos:\n{(ficha.Diagnosticos != null ? string.Join("\n- ", ficha.Diagnosticos) : "Sin registros")}\n\n" +
                                  $"Prescripciones:\n{(ficha.Prescripciones != null ? string.Join("\n- ", ficha.Prescripciones) : "Sin registros")}\n\n" +
                                  $"Observaciones:\n{(string.IsNullOrWhiteSpace(ficha.Observaciones) ? "Sin observaciones." : ficha.Observaciones)}"
                                : "Sin ficha médica registrada.");

        }


        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (pacienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un paciente para imprimir el reporte.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF Files|*.pdf";
            saveDialog.FileName = $"Reporte_{pacienteSeleccionado.Apellido}_{pacienteSeleccionado.Nombre}.pdf";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                GenerarPdf(saveDialog.FileName);
                MessageBox.Show("Reporte generado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void GenerarPdf(string ruta)
        {
            var ficha = fichaRepo.ObtenerPorPacienteId(pacienteSeleccionado.Id);

            Document doc = new Document(PageSize.A4, 50, 50, 80, 50);
            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(ruta, FileMode.Create));
            doc.Open();

            // ==========================
            // 🏥 ENCABEZADO DEL REPORTE
            // ==========================
            PdfPTable header = new PdfPTable(2);
            header.WidthPercentage = 100;
            header.SetWidths(new float[] { 1f, 3f });

            // 🔹 Logo (opcional)
            try
            {
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
                if (File.Exists(logoPath))
                {
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                    logo.ScaleAbsolute(60, 60);
                    PdfPCell logoCell = new PdfPCell(logo);
                    logoCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    logoCell.HorizontalAlignment = Element.ALIGN_LEFT;
                    header.AddCell(logoCell);
                }
                else
                {
                    PdfPCell empty = new PdfPCell(new Phrase(""));
                    empty.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    header.AddCell(empty);
                }
            }
            catch { }

            // 🔹 Información de la clínica
            PdfPCell clinicInfo = new PdfPCell(new Phrase(
                "CLÍNICA SAN JORGE\nSistema de Gestión Hospitalaria\nDirección: Av. Salud 1234 - Buenos Aires\nTel: (011) 4567-8900",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)
            ));
            clinicInfo.Border = iTextSharp.text.Rectangle.NO_BORDER;
            clinicInfo.HorizontalAlignment = Element.ALIGN_RIGHT;
            header.AddCell(clinicInfo);

            doc.Add(header);

            doc.Add(new Paragraph("\n"));

            // ==========================
            // 🧾 TÍTULO PRINCIPAL
            // ==========================
            Paragraph titulo = new Paragraph(
                $"REPORTE MÉDICO DEL PACIENTE",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
            )
            { Alignment = Element.ALIGN_CENTER };

            doc.Add(titulo);
            doc.Add(new Paragraph($"Fecha de emisión: {DateTime.Now:dd/MM/yyyy}",
                FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.GRAY))
            { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph("\n\n"));

            // ==========================
            // 📋 DATOS DEL PACIENTE
            // ==========================
            PdfPTable tablaPaciente = new PdfPTable(2);
            tablaPaciente.WidthPercentage = 100;
            tablaPaciente.SpacingBefore = 10f;
            tablaPaciente.SpacingAfter = 20f;

            void AddRow(string label, string value)
            {
                PdfPCell cell1 = new PdfPCell(new Phrase(label, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)));
                PdfPCell cell2 = new PdfPCell(new Phrase(value, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                cell1.Border = iTextSharp.text.Rectangle.NO_BORDER;
                cell2.Border = iTextSharp.text.Rectangle.NO_BORDER;
                tablaPaciente.AddCell(cell1);
                tablaPaciente.AddCell(cell2);
            }

            AddRow("Nombre:", $"{pacienteSeleccionado.Nombre} {pacienteSeleccionado.Apellido}");
            AddRow("DNI:", pacienteSeleccionado.DNI.ToString());
            AddRow("Teléfono:", pacienteSeleccionado.Telefono ?? "No registrado");
            AddRow("ID de Paciente:", pacienteSeleccionado.Id.ToString());

            doc.Add(tablaPaciente);

            // ==========================
            // 🩺 FICHA MÉDICA
            // ==========================
            Paragraph subtitulo = new Paragraph("FICHA MÉDICA", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13));
            doc.Add(subtitulo);
            doc.Add(new Paragraph("\n"));

            if (ficha != null)
            {
                PdfPTable tablaFicha = new PdfPTable(2);
                tablaFicha.WidthPercentage = 100;
                tablaFicha.SpacingBefore = 10f;

                string historial = ficha.HistorialConsultas != null ? string.Join(", ", ficha.HistorialConsultas) : "Sin registros";
                string diagnosticos = ficha.Diagnosticos != null ? string.Join(", ", ficha.Diagnosticos) : "Sin registros";
                string prescripciones = ficha.Prescripciones != null ? string.Join(", ", ficha.Prescripciones) : "Sin registros";
                string observaciones = !string.IsNullOrWhiteSpace(ficha.Observaciones) ? ficha.Observaciones : "Sin observaciones.";

                AddRowFicha("Historial de Consultas:", historial);
                AddRowFicha("Diagnósticos:", diagnosticos);
                AddRowFicha("Prescripciones:", prescripciones);
                AddRowFicha("Observaciones:", observaciones);

                doc.Add(tablaFicha);

                void AddRowFicha(string label, string value)
                {
                    PdfPCell cell1 = new PdfPCell(new Phrase(label, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)));
                    PdfPCell cell2 = new PdfPCell(new Phrase(value, FontFactory.GetFont(FontFactory.HELVETICA, 10)));
                    cell1.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    cell2.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    tablaFicha.AddCell(cell1);
                    tablaFicha.AddCell(cell2);
                }
            }
            else
            {
                doc.Add(new Paragraph("No se encontró ficha médica registrada para este paciente."));
            }

            // ==========================
            // ✅ PIE DE PÁGINA
            // ==========================
            doc.Add(new Paragraph("\n\n"));
            Paragraph pie = new Paragraph("_____________________________________\nFirma del profesional",
                FontFactory.GetFont(FontFactory.HELVETICA, 10))
            { Alignment = Element.ALIGN_CENTER };
            doc.Add(pie);

            doc.Close();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (pacienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione un paciente para exportar el reporte.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Archivos Excel (*.xlsx)|*.xlsx";
            saveDialog.FileName = $"Reporte_{pacienteSeleccionado.Apellido}_{pacienteSeleccionado.Nombre}.xlsx";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                ExportarExcel(saveDialog.FileName);
                MessageBox.Show("Reporte exportado correctamente a Excel.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ExportarExcel(string ruta)
        {
            var ficha = fichaRepo.ObtenerPorPacienteId(pacienteSeleccionado.Id);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Reporte Paciente");

                // 🧾 Encabezado
                ws.Cell("A1").Value = "CLÍNICA SAN JORGE";
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 16;

                ws.Cell("A2").Value = "Sistema de Gestión Hospitalaria";
                ws.Cell("A2").Style.Font.Italic = true;

                ws.Cell("A4").Value = "REPORTE MÉDICO DEL PACIENTE";
                ws.Cell("A4").Style.Font.Bold = true;
                ws.Cell("A4").Style.Font.FontSize = 14;

                ws.Cell("A5").Value = $"Fecha de emisión: {DateTime.Now:dd/MM/yyyy}";
                ws.Cell("A5").Style.Font.FontColor = XLColor.Gray;

                // ======================
                // 📋 DATOS DEL PACIENTE
                // ======================
                ws.Cell("A7").Value = "DATOS DEL PACIENTE";
                ws.Cell("A7").Style.Font.Bold = true;
                ws.Cell("A7").Style.Fill.BackgroundColor = XLColor.LightGray;

                ws.Cell("A8").Value = "Nombre completo:";
                ws.Cell("B8").Value = $"{pacienteSeleccionado.Nombre} {pacienteSeleccionado.Apellido}";

                ws.Cell("A9").Value = "DNI:";
                ws.Cell("B9").Value = pacienteSeleccionado.DNI.ToString();

                ws.Cell("A10").Value = "Teléfono:";
                ws.Cell("B10").Value = pacienteSeleccionado.Telefono ?? "No registrado";

                ws.Cell("A11").Value = "ID Paciente:";
                ws.Cell("B11").Value = pacienteSeleccionado.Id.ToString();

                // ======================
                // 🩺 FICHA MÉDICA
                // ======================
                ws.Cell("A13").Value = "FICHA MÉDICA";
                ws.Cell("A13").Style.Font.Bold = true;
                ws.Cell("A13").Style.Fill.BackgroundColor = XLColor.LightGray;

                if (ficha != null)
                {
                    ws.Cell("A14").Value = "Historial Consultas:";
                    ws.Cell("B14").Value = ConvertirAString(ficha.HistorialConsultas);

                    ws.Cell("A15").Value = "Diagnósticos:";
                    ws.Cell("B15").Value = ConvertirAString(ficha.Diagnosticos);

                    ws.Cell("A16").Value = "Prescripciones:";
                    ws.Cell("B16").Value = ConvertirAString(ficha.Prescripciones);

                    ws.Cell("A17").Value = "Observaciones:";
                    ws.Cell("B17").Value = ConvertirAString(ficha.Observaciones);

                }
                else
                {
                    ws.Cell("A14").Value = "Sin ficha médica registrada.";
                }

                // Ajustar columnas
                ws.Columns().AdjustToContents();

                wb.SaveAs(ruta);
            }

        }

        string ConvertirAString(object valor)
        {
            if (valor == null) return "—";
            if (valor is IEnumerable<string> lista) return string.Join(", ", lista);
            return valor.ToString();
        }

    }
}
