using GestionHospital.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionHospital.Data
{
    public class PacienteRepository
    {
        // Método insertar
        public void Insertar(Paciente p)
        {


            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Pacientes 
                               (Nombre, Apellido, DNI, Telefono, Edad, Genero, Domicilio, FechaNacimiento)
                               VALUES (@n, @a, @d, @t, @e, @g, @dom, @f);
                               SELECT last_insert_rowid();";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@n", p.Nombre);
                    cmd.Parameters.AddWithValue("@a", p.Apellido);
                    cmd.Parameters.AddWithValue("@d", p.DNI);
                    cmd.Parameters.AddWithValue("@t", p.Telefono);
                    cmd.Parameters.AddWithValue("@e", p.Edad);
                    cmd.Parameters.AddWithValue("@g", p.Genero ?? "");
                    cmd.Parameters.AddWithValue("@dom", p.Domicilio ?? "");
                    cmd.Parameters.AddWithValue("@f", p.FechaNacimiento.ToString("yyyy-MM-dd"));


                    try
                    {
                        long id = (long)cmd.ExecuteScalar(); // ✅ Ejecuta una sola vez
                        p.Id = (int)id;                      // ✅ Guarda el ID en el objeto
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al insertar paciente: " + ex.Message);
                    }
                }
            }
        }

        // Método obtener todos los pacientes
        public List<Paciente> ObtenerTodos()
        {
            List<Paciente> lista = new List<Paciente>();

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Pacientes";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var paciente = new Paciente
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                DNI = reader["DNI"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Edad = Convert.ToInt32(reader["Edad"]),
                                Genero = reader["Genero"].ToString(),
                                Domicilio = reader["Domicilio"].ToString(),
                                FechaNacimiento = DateTime.Parse(reader["FechaNacimiento"].ToString())
                            };

                            
                            if (reader["Id"] != DBNull.Value)
                                paciente.Id = Convert.ToInt32(reader["Id"]);
                           
                            lista.Add(paciente);
                        }
                    }
                }
            }

            return lista;
        }

        // Método actualizar
        public void Actualizar(int id, Paciente p)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE Pacientes 
                               SET Nombre=@n, Apellido=@a, DNI=@d, Telefono=@t, Edad=@e, 
                                   Genero=@g, Domicilio=@dom, FechaNacimiento=@f
                               WHERE Id=@id";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@n", p.Nombre);
                    cmd.Parameters.AddWithValue("@a", p.Apellido);
                    cmd.Parameters.AddWithValue("@d", p.DNI);
                    cmd.Parameters.AddWithValue("@t", p.Telefono);
                    cmd.Parameters.AddWithValue("@e", p.Edad);
                    cmd.Parameters.AddWithValue("@g", p.Genero ?? "");
                    cmd.Parameters.AddWithValue("@dom", p.Domicilio ?? "");
                    cmd.Parameters.AddWithValue("@f", p.FechaNacimiento.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Método eliminar
        public void Eliminar(int id)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                // Primero eliminar dependencias
                string sqlTurnos = "DELETE FROM Turnos WHERE PacienteId = @id;";
                string sqlFicha = "DELETE FROM FichaMedica WHERE PacienteId = @id;";

                using (var cmdTurnos = conn.CreateCommand())
                {
                    cmdTurnos.CommandText = sqlTurnos;
                    cmdTurnos.Parameters.AddWithValue("@id", id);
                    cmdTurnos.ExecuteNonQuery();
                }

                using (var cmdFicha = conn.CreateCommand())
                {
                    cmdFicha.CommandText = sqlFicha;
                    cmdFicha.Parameters.AddWithValue("@id", id);
                    cmdFicha.ExecuteNonQuery();
                }

                // Ahora sí eliminar el paciente
                string sql = "DELETE FROM Pacientes WHERE Id = @id;";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // (Opcional) Buscar pacientes por nombre
        public List<Paciente> BuscarPorNombre(string texto)
        {
            List<Paciente> lista = new List<Paciente>();

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Pacientes WHERE Nombre LIKE @texto OR Apellido LIKE @texto";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@texto", $"%{texto}%");

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var paciente = new Paciente
                            { 

                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                DNI = reader["DNI"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Edad = Convert.ToInt32(reader["Edad"]),
                                Genero = reader["Genero"].ToString(),
                                Domicilio = reader["Domicilio"].ToString(),
                                FechaNacimiento = DateTime.Parse(reader["FechaNacimiento"].ToString())
                            };
                            
                            lista.Add(paciente);
                        }
                    }
                }
            }

            return lista;
        }



        // ✅ Obtener un paciente por Id
        public Paciente ObtenerPorId(int id)
        {
            Paciente paciente=null;

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Pacientes WHERE Id = @id";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            paciente= new Paciente
                            { 
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                DNI = reader["DNI"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Edad = Convert.ToInt32(reader["Edad"]),
                                Genero = reader["Genero"].ToString(),
                                Domicilio = reader["Domicilio"].ToString(),
                                FechaNacimiento = DateTime.Parse(reader["FechaNacimiento"].ToString())
                            };
                          
                        }
                    }
                }
            }
            return paciente;
        }
    }
}