using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Capa_Datos;
using Capa_Acceso_Datos.Config;

namespace Capa_Acceso_Datos.Clases
{
    public class ClaseUsuarios
    {
        private Conexion _conexion = new Conexion();

        public List<UsuarioDTO> ObtenerTodos()
        {
            var listaUsuario = new List<UsuarioDTO>();
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string cadena = "SELECT UsuarioId, Nombre, NombreUsuario, Contrasenia, Correo, Estado FROM Usuarios WHERE Estado = 1";
                using (SqlCommand cmd = new SqlCommand(cadena, cn))
                {
                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            UsuarioDTO usuarioDTO = new UsuarioDTO
                            {
                                UsuarioId = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                NombreUsuario = lector.GetString(2),
                                Contrasenia = lector.GetString(3),
                                Correo = lector.GetString(4),
                                Estado = lector.GetBoolean(5)
                            };
                            listaUsuario.Add(usuarioDTO);
                        }
                    }
                }
            }
            return listaUsuario;
        }

        public UsuarioDTO ObtenerPorId(int usuarioId)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string cadena = "SELECT UsuarioId, Nombre, NombreUsuario, Contrasenia, Correo, Estado FROM Usuarios WHERE UsuarioId = @UsuarioId";
                using (SqlCommand cmd = new SqlCommand(cadena, cn))
                {
                    cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new UsuarioDTO
                            {
                                UsuarioId = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                NombreUsuario = lector.GetString(2),
                                Contrasenia = lector.GetString(3),
                                Correo = lector.GetString(4),
                                Estado = lector.GetBoolean(5)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Crear(UsuarioDTO usuario)
        {
            try
            {
                using (SqlConnection cn = _conexion.AbrirConexion())
                {
                    string cadena = "INSERT INTO Usuarios (Nombre, NombreUsuario, Contrasenia, Correo, Estado) VALUES (@Nombre, @NombreUsuario, @Contrasenia, @Correo, @Estado)";
                    using (SqlCommand cmd = new SqlCommand(cadena, cn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                        cmd.Parameters.AddWithValue("@Contrasenia", usuario.Contrasenia);
                        cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                        cmd.Parameters.AddWithValue("@Estado", usuario.Estado);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool Actualizar(UsuarioDTO usuario)
        {
            try
            {
                using (SqlConnection cn = _conexion.AbrirConexion())
                {
                    string cadena = "UPDATE Usuarios SET Nombre = @Nombre, NombreUsuario = @NombreUsuario, Contrasenia = @Contrasenia, Correo = @Correo, Estado = @Estado WHERE UsuarioId = @UsuarioId";
                    using (SqlCommand cmd = new SqlCommand(cadena, cn))
                    {
                        cmd.Parameters.AddWithValue("@UsuarioId", usuario.UsuarioId);
                        cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                        cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                        cmd.Parameters.AddWithValue("@Contrasenia", usuario.Contrasenia);
                        cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                        cmd.Parameters.AddWithValue("@Estado", usuario.Estado);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool Eliminar(int usuarioId)
        {
            try
            {
                using (SqlConnection cn = _conexion.AbrirConexion())
                {
                    string cadena = "UPDATE Usuarios SET Estado = 0 WHERE UsuarioId = @UsuarioId";
                    using (SqlCommand cmd = new SqlCommand(cadena, cn))
                    {
                        cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public List<UsuarioDTO> todos()
        {
            return ObtenerTodos();
        }
    }
}

