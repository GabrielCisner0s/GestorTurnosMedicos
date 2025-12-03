using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using GestionHospital.Models;

namespace GestionHospital.Data
{
    public class TurnoRepository
    {
        private readonly string connectionString = "Data Source=Hospital.db;";
      

        // ✅ Insertar nuevo turno
        public void Insertar(Turno turno)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO Turnos (PacienteId, MedicoId, FechaHora, Motivo)
                    VALUES (@pacienteId, @medicoId, @fechaHora, @motivo);
                ";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@pacienteId", turno.PacienteId);
                    cmd.Parameters.AddWithValue("@medicoId", turno.MedicoId);
                    cmd.Parameters.AddWithValue("@fechaHora", turno.FechaHora.ToString("yyyy-MM-dd HH:mm"));
                    cmd.Parameters.AddWithValue("@motivo", turno.Motivo ?? string.Empty);
  
                    cmd.ExecuteNonQuery();
                }
            }
        }

      

        // ✅ Obtener todos los turnos
        public List<Turno> ObtenerTodos()
        {
            var turnos = new List<Turno>();

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Turnos;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var turno = new Turno
                            {
                                Id = reader.GetInt32(0),
                                PacienteId = reader.GetInt32(1),
                                MedicoId = reader.GetInt32(2),
                                FechaHora = DateTime.Parse(reader.GetString(3)),
                                Motivo = reader.IsDBNull(4) ? "" : reader.GetString(4)
                            };

                            turnos.Add(turno);
                        }
                    }
                }
            }

            return turnos;
        }

        // ✅ Obtener turno por ID
        public Turno ObtenerPorId(int id)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Turnos WHERE Id = @id;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Turno
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                                MedicoId = reader.GetInt32(reader.GetOrdinal("MedicoId")),
                                FechaHora = DateTime.Parse(reader.GetString(reader.GetOrdinal("FechaHora"))),
                                Motivo = reader.GetString(reader.GetOrdinal("Motivo"))
                            };
                        }
                    }
                }
            }

            return null;

        }

       

        // ✅ Actualizar estado o información del turno
        public void Actualizar(Turno turno)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE Turnos
                    SET FechaHora = @fechaHora,
                        Motivo = @motivo
                    WHERE Id = @id;
                ";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@fechaHora", turno.FechaHora.ToString("yyyy-MM-dd HH:mm"));
                    cmd.Parameters.AddWithValue("@motivo", turno.Motivo);
                    cmd.Parameters.AddWithValue("@id", turno.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ✅ Eliminar turno por Id
        public void Eliminar(int id)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Turnos WHERE Id = @id;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
