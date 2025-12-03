using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHospital.Models
{
    public class Medico
    {
        public int Id { get; set; }

        // Datos personales
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public string Telefono { get; set; }
        public string? Email { get; set; }          
        public int Edad { get; set; }            
        public string Genero { get; set; }         
        public string Domicilio { get; set; }     
        public DateTime FechaNacimiento { get; set; } 

        // Datos profesionales
        public string Especialidad { get; set; }
        public string MatriculaProfesional { get; set; }

        public Medico() { }

        public Medico(int id, string nombre, string apellido, string dni, string telefono, string? email,
                      int edad, string genero, string domicilio, DateTime fechaNacimiento,
                      string especialidad, string matriculaProfesional)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Telefono = telefono;
            Email = email;
            Edad = edad;
            Genero = genero;
            Domicilio = domicilio;
            FechaNacimiento = fechaNacimiento;
            Especialidad = especialidad;
            MatriculaProfesional = matriculaProfesional;
        }

        // Método para mostrar los datos del médico en un string
        public override string ToString() => $"{Nombre} {Apellido} - {Especialidad}";
    }
}
