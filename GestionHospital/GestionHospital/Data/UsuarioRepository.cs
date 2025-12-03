using GestionHospital.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace GestionHospital.Data
{
    public class UsuarioRepository
    {

        public Usuario ObtenerPorCredenciales(string nombreUsuario, string contraseña)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Usuario WHERE NombreUsuario=@user AND Contraseña=@pass";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", nombreUsuario);
                    cmd.Parameters.AddWithValue("@pass", contraseña);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                NombreUsuario = reader["NombreUsuario"].ToString(),
                                Contraseña = reader["Contraseña"].ToString(),
                                Rol = reader["Rol"].ToString(),
                                NombreCompleto = reader["NombreCompleto"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
   

    // 🔹 Nuevo método para insertar usuarios
        public void Insertar(Usuario usuario)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Usuario (NombreUsuario, Contraseña, Rol, NombreCompleto)
                               VALUES (@nombreUsuario, @contraseña, @rol, @nombreCompleto);";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nombreUsuario", usuario.NombreUsuario);
                    cmd.Parameters.AddWithValue("@contraseña", usuario.Contraseña);
                    cmd.Parameters.AddWithValue("@rol", usuario.Rol);
                    cmd.Parameters.AddWithValue("@nombreCompleto", usuario.NombreCompleto);

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqliteException ex)
                    {
                        if (ex.SqliteErrorCode == 19) // UNIQUE constraint failed
                            throw new Exception("El nombre de usuario ya existe. Elija otro.");
                        else
                            throw;
                    }
                }
            }
        }
    }
}
