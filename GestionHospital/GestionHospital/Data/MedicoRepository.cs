using GestionHospital.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHospital.Data
{
    public class MedicoRepository
    {


        //metodo insertar
        public void Insertar(Medico medico){

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Medicos 
                       (Nombre, Apellido, Dni, Telefono, Email, Edad, Genero, Domicilio, FechaNacimiento, Especialidad, MatriculaProfesional)
                       VALUES 
                       (@nombre, @apellido, @dni, @telefono, @email, @edad, @genero, @domicilio, @fechaNac, @especialidad, @matricula);";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@nombre", medico.Nombre);
                    cmd.Parameters.AddWithValue("@apellido", medico.Apellido);
                    cmd.Parameters.AddWithValue("@dni", medico.Dni);
                    cmd.Parameters.AddWithValue("@telefono", medico.Telefono);
                    cmd.Parameters.AddWithValue("@email", medico.Email ?? "");
                    cmd.Parameters.AddWithValue("@edad", medico.Edad);
                    cmd.Parameters.AddWithValue("@genero", medico.Genero ?? "");
                    cmd.Parameters.AddWithValue("@domicilio", medico.Domicilio ?? "");
                    cmd.Parameters.AddWithValue("@fechaNac", medico.FechaNacimiento.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@especialidad", medico.Especialidad ?? "");
                    cmd.Parameters.AddWithValue("@matricula", medico.MatriculaProfesional ?? "");

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al insertar médico: " + ex.Message);
                    }
                }

            }
        
        }

        // ✅ Obtener todos los médicos
        public List<Medico> ObtenerTodos()
        {
            var lista = new List<Medico>();

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Medicos;";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Medico
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Dni = reader["Dni"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Email = reader["Email"].ToString(),
                                Edad = Convert.ToInt32(reader["Edad"]),
                                Genero = reader["Genero"].ToString(),
                                Domicilio = reader["Domicilio"].ToString(),
                                FechaNacimiento = DateTime.Parse(reader["FechaNacimiento"].ToString()),
                                Especialidad = reader["Especialidad"].ToString(),
                                MatriculaProfesional = reader["MatriculaProfesional"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }


        // ✅ Actualizar médico por DNI
        public void Actualizar(Medico medico)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE Medicos SET 
                        Nombre = @Nombre,
                        Apellido = @Apellido,
                        Dni = @Dni,
                        Telefono = @Telefono,
                        Email = @Email,
                        Edad = @Edad,
                        Genero = @Genero,
                        Domicilio = @Domicilio,
                        FechaNacimiento = @FechaNacimiento,
                        Especialidad = @Especialidad,
                        MatriculaProfesional = @MatriculaProfesional
                    WHERE Id = @Id;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@Nombre", medico.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", medico.Apellido);
                    cmd.Parameters.AddWithValue("@Dni", medico.Dni);
                    cmd.Parameters.AddWithValue("@Telefono", medico.Telefono ?? "");
                    cmd.Parameters.AddWithValue("@Email", medico.Email ?? "");
                    cmd.Parameters.AddWithValue("@Edad", medico.Edad);
                    cmd.Parameters.AddWithValue("@Genero", medico.Genero ?? "");
                    cmd.Parameters.AddWithValue("@Domicilio", medico.Domicilio ?? "");
                    cmd.Parameters.AddWithValue("@FechaNacimiento", medico.FechaNacimiento.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Especialidad", medico.Especialidad);
                    cmd.Parameters.AddWithValue("@MatriculaProfesional", medico.MatriculaProfesional);
                    cmd.Parameters.AddWithValue("@Id", medico.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ✅ Eliminar médico por DNI
        public void Eliminar(string id)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                // Primero eliminar los turnos asociados
                string sqlEliminarTurnos = "DELETE FROM Turnos WHERE MedicoId = @id;";
                using (var cmdTurnos = conn.CreateCommand())
                {
                    cmdTurnos.CommandText = sqlEliminarTurnos;
                    cmdTurnos.Parameters.AddWithValue("@id", id);
                    cmdTurnos.ExecuteNonQuery();
                }



                string sql = "DELETE FROM Medicos WHERE Id = @i" +
                    "" +
                    "d";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }



        // ✅ Obtener médico por DNI
        public Medico ObtenerPorDni(string dni)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Medicos WHERE Dni = @dni;";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@dni", dni);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Medico
                            {
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Dni = reader["Dni"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Especialidad = reader["Especialidad"].ToString(),
                                MatriculaProfesional = reader["MatriculaProfesional"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        public Medico ObtenerPorId(int id)
        {
            var medico = (Medico?)null;
            

            // Intentamos primero con la tabla "Medico", si falla por no existir la tabla, probamos "Medicos"
            var posiblesTablas = new[] { "Medico", "Medicos" };

            foreach (var tabla in posiblesTablas)
            {
                try
                {
                    using (var conn = Database.GetConnection())
                    {
                        conn.Open();
                        string sql = "SELECT * FROM Medicos WHERE Id = @Id;";

                        using (var cmd = new SqliteCommand(sql,conn))
                        {
                            cmd.CommandText = sql;
                            cmd.Parameters.AddWithValue("@Id", id);

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    medico = new Medico
                                    {
                                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                                        Apellido = reader.GetString(reader.GetOrdinal("Apellido")),
                                        Dni = reader.GetString(reader.GetOrdinal("Dni")),
                                        Telefono = reader["Telefono"]?.ToString() ?? "",
                                        Email = reader["Email"]?.ToString() ?? "",
                                        Edad = reader["Edad"] != DBNull.Value ? Convert.ToInt32(reader["Edad"]) : 0,
                                        Genero = reader["Genero"]?.ToString() ?? "",
                                        Domicilio = reader["Domicilio"]?.ToString() ?? "",
                                        FechaNacimiento = reader["FechaNacimiento"] != DBNull.Value
                                        ? DateTime.Parse(reader["FechaNacimiento"].ToString()!)
                                        : DateTime.MinValue,
                                        Especialidad = reader["Especialidad"]?.ToString() ?? "",
                                        MatriculaProfesional = reader["MatriculaProfesional"]?.ToString() ?? ""
                                    };

                                    return medico;
                                }
                            }
                        }
                    }
                }
                catch (SqliteException ex)
                {
                    // Si el error indica que la tabla no existe, seguimos al siguiente nombre de tabla.
                    // Para otros errores, relanzamos (opcionalmente podrías loguearlo).
                    if (ex.SqliteErrorCode == 1 && ex.Message.Contains("no such table", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    throw;
                }
            }

            // Si no se encontró en ninguna tabla, devolvemos null
            return null;
        }
    }
}
