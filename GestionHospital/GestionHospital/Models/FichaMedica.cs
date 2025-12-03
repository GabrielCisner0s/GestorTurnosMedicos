using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHospital.Models
{


    public class FichaMedica
    {
        public int Id { get; set; }                // Clave primaria
        public int PacienteId { get; set; }        // Clave foránea
        public Paciente Paciente { get; set; }     // Relación inversa

        public List<string> HistorialConsultas { get; set; } = new List<string>();
        public List<string> Diagnosticos { get; set; } = new List<string>();
        public List<string> Prescripciones { get; set; } = new List<string>();
        public string Observaciones { get; set; }

        public FichaMedica() { }
        public FichaMedica(int pacienteId)
        {
            PacienteId= pacienteId;
        }
    }
}
