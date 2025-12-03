using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHospital.Models
{
    public class Turno
    {
        public int Id { get; set; }                 // Clave primaria (autoincremental)
        public int PacienteId { get; set; }         // Relación con Paciente
        public int MedicoId { get; set; }           // Relación con Medico
        public DateTime FechaHora { get; set; }     // Fecha y hora del turno
        public string Motivo { get; set; }          // Motivo o descripción del turno



        // Constructor vacío (requerido por el repositorio)
        public Turno() { }

        // Constructor principal
        public Turno(int pacienteId, int medicoId, DateTime fechaHora, string motivo)
        {
            PacienteId = pacienteId;
            MedicoId = medicoId;
            FechaHora = fechaHora;
            Motivo = motivo;
        }

        public override string ToString()
        {
            return $"{FechaHora:dd/MM/yyyy HH:mm} - {Motivo})";
        }
    }
}
