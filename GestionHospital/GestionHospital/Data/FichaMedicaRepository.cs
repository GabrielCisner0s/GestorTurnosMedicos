using GestionHospital.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text.Json;


namespace GestionHospital.Data
{
    public class FichaMedicaRepository
    {
        // ✅ Insertar nueva ficha médica
        public void Insertar(FichaMedica ficha)
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO FichaMedica 
                        (PacienteId, HistorialConsultas, Diagnosticos, Prescripciones, Observaciones)
                       VALUES (@pacienteId, @historial, @diagnosticos, @prescripciones, @observaciones)";

                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pacienteId", ficha.PacienteId);
                        cmd.Parameters.AddWithValue("@historial", JsonSerializer.Serialize(ficha.HistorialConsultas));
                        cmd.Parameters.AddWithValue("@diagnosticos", JsonSerializer.Serialize(ficha.Diagnosticos));
                        cmd.Parameters.AddWithValue("@prescripciones", JsonSerializer.Serialize(ficha.Prescripciones));
                        cmd.Parameters.AddWithValue("@observaciones", ficha.Observaciones ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Error SQLite: {ex.Message}\nPacienteId={ficha.PacienteId}");
            }
        }


        //OBTENER POR ID
        public FichaMedica ObtenerPorId(int id)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM FichaMedica WHERE Id = @id";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new FichaMedica
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                PacienteId = reader.GetInt32(reader.GetOrdinal("PacienteId")),
                                HistorialConsultas = JsonSerializer.Deserialize<List<string>>(reader["HistorialConsultas"].ToString()),
                                Diagnosticos = JsonSerializer.Deserialize<List<string>>(reader["Diagnosticos"].ToString()),
                                Prescripciones = JsonSerializer.Deserialize<List<string>>(reader["Prescripciones"].ToString()),
                                Observaciones = reader["Observaciones"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }



        // ✅ Obtener ficha médica por ID de paciente
        public FichaMedica ObtenerPorPacienteId(int pacienteId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM FichaMedica WHERE PacienteId = @pid;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@pid", pacienteId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {

                            var idxId = reader.GetOrdinal("Id");
                            var idxPid = reader.GetOrdinal("PacienteId");
                            var idxHist = reader.GetOrdinal("HistorialConsultas");
                            var idxDiag = reader.GetOrdinal("Diagnosticos");
                            var idxPres = reader.GetOrdinal("Prescripciones");
                            var idxObs = reader.GetOrdinal("Observaciones");

                            var ficha = new FichaMedica
                            {
                                Id = reader.IsDBNull(idxId) ? 0 : reader.GetInt32(idxId),
                                PacienteId = reader.IsDBNull(idxPid) ? 0 : reader.GetInt32(idxPid),
                                HistorialConsultas = JsonSerializer.Deserialize<List<string>>(
                                reader.IsDBNull(idxHist) ? "[]" : reader.GetString(idxHist)
                                ),
                                Diagnosticos = JsonSerializer.Deserialize<List<string>>(
                                reader.IsDBNull(idxDiag) ? "[]" : reader.GetString(idxDiag)
                                ),
                                Prescripciones = JsonSerializer.Deserialize<List<string>>(
                                reader.IsDBNull(idxPres) ? "[]" : reader.GetString(idxPres)
                                ),
                                Observaciones = reader.IsDBNull(idxObs) ? null : reader.GetString(idxObs)
                            };

                            return ficha;
                        }
                    }
                }
            }

            return null;
        }

        // ✅ Actualizar ficha médica
        public void Actualizar(FichaMedica ficha)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"
                    UPDATE FichaMedica SET 
                        HistorialConsultas = @hc,
                        Diagnosticos = @dg,
                        Prescripciones = @pr,
                        Observaciones = @ob
                    WHERE PacienteId = @pid;
                ";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@pid", ficha.PacienteId);
                    cmd.Parameters.AddWithValue("@hc", JsonSerializer.Serialize(ficha.HistorialConsultas));
                    cmd.Parameters.AddWithValue("@dg", JsonSerializer.Serialize(ficha.Diagnosticos));
                    cmd.Parameters.AddWithValue("@pr", JsonSerializer.Serialize(ficha.Prescripciones));
                    cmd.Parameters.AddWithValue("@ob", ficha.Observaciones ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ✅ Eliminar ficha médica
        public void EliminarPorPacienteId(int pacienteId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM FichaMedica WHERE PacienteId = @pid;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@pid", pacienteId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}