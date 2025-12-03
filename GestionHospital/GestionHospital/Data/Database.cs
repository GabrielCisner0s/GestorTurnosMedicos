using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHospital.Data
{
    public static class Database
    {
        private static string dbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Hospital.db");
        private static string connectionString = $"Data Source={dbFile};";

        // Devuelve una conexión lista para usar
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }



        // Inicializa la base de datos y crea la tabla si no existe
        public static void Inicializar()
        {
            // Crea el archivo si no existe
            if (!File.Exists(dbFile))
            {
                using (File.Create(dbFile)) { }
            }

            using (var conn = GetConnection())
            {
                conn.Open();

                // Lista de sentencias SQL para crear tablas
                var tablas = new List<string>
        {
            @"
            CREATE TABLE IF NOT EXISTS Pacientes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Apellido TEXT NOT NULL,
                Dni TEXT NOT NULL,
                Telefono INTEGER,
                Edad INTEGER,
                Genero TEXT NOT NULL,
                Domicilio TEXT,
                FechaNacimiento DATE
            );",

            @"
            CREATE TABLE IF NOT EXISTS FichaMedica (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PacienteId INTEGER NOT NULL UNIQUE,
                HistorialConsultas TEXT,
                Diagnosticos TEXT,
                Prescripciones TEXT,
                Observaciones TEXT,
                FOREIGN KEY (PacienteId) REFERENCES Pacientes(Id) ON DELETE CASCADE
            );",

            @"
            CREATE TABLE IF NOT EXISTS Medicos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Apellido TEXT NOT NULL,
                Dni TEXT NOT NULL,
                Telefono TEXT NOT NULL,
                Email TEXT,
                Edad INTEGER NOT NULL,
                Genero TEXT NOT NULL,
                Domicilio TEXT NOT NULL,
                FechaNacimiento DATE NOT NULL,
                Especialidad TEXT NOT NULL,
                MatriculaProfesional TEXT NOT NULL
            );",

            @"
            CREATE TABLE IF NOT EXISTS Turnos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PacienteId INTEGER NOT NULL,
                MedicoId INTEGER NOT NULL,
                FechaHora TEXT NOT NULL,
                Motivo TEXT NOT NULL,
                FOREIGN KEY (PacienteId) REFERENCES Pacientes(Id) ON DELETE CASCADE,
                FOREIGN KEY (MedicoId) REFERENCES Medicos(Id) ON DELETE CASCADE
            );",

            @"
            CREATE TABLE IF NOT EXISTS Usuario (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                NombreUsuario TEXT NOT NULL UNIQUE,
                Contraseña TEXT NOT NULL,
                Rol TEXT NOT NULL CHECK (Rol IN ('administrador', 'medico', 'paciente')),
                NombreCompleto TEXT
            );"
        };

                // Recorre y ejecuta cada creación de tabla
                foreach (var sql in tablas)
                {
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

    }
}
