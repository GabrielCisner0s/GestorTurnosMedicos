using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHospital.Models
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string Telefono { get; set; }
        public int Edad { get; set; }                    // Edad actual del paciente
        public string Genero { get; set; }               // "Masculino", "Femenino", "Otro"
        public string Domicilio { get; set; }            // Dirección del paciente
        public DateTime FechaNacimiento { get; set; }    // Fecha de nacimiento

        // Relación uno a uno con FichaMedica
        public int? FichaMedicaId { get; set; }     // Puede ser null si aún no tiene ficha
        public FichaMedica FichaMedica { get; set; }

        public Paciente() { }
        public Paciente(string nombre, string apellido, string dni, string telefono,
                        int edad, string genero, string domicilio, DateTime fechaNacimiento)
        {
            Nombre = nombre;
            Apellido = apellido;
            DNI = dni;
            Telefono = telefono;
            Edad = edad;
            Genero = genero;
            Domicilio = domicilio;
            FechaNacimiento = fechaNacimiento;
        }

        public override string ToString()
        {
            return $"{Nombre} {Apellido} - Edad: {Edad} - DNI: {DNI} - Tel: {Telefono}";
        }
    }
}
