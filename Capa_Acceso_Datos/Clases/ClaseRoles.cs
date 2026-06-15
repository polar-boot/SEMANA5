using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Capa_Datos;
using Capa_Acceso_Datos.Config;

namespace Capa_Acceso_Datos.Clases
{
    public class ClaseRoles
    {
        private Conexion _conexion = new Conexion();

        public List<RolDTO> ObtenerTodos()
        {
            var listaRoles = new List<RolDTO>();
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string cadena = "SELECT RolId, Nombre, Descripcion, Estado FROM Roles WHERE Estado = 1";
                using (SqlCommand cmd = new SqlCommand(cadena, cn))
                {
                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            RolDTO rolDTO = new RolDTO
                            {
                                RolId = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Descripcion = lector.IsDBNull(2) ? string.Empty : lector.GetString(2),
                                Estado = lector.GetBoolean(3)
                            };
                            listaRoles.Add(rolDTO);
                        }
                    }
                }
            }
            return listaRoles;
        }

        public RolDTO ObtenerPorId(int rolId)
        {
            using (SqlConnection cn = _conexion.AbrirConexion())
            {
                string cadena = "SELECT RolId, Nombre, Descripcion, Estado FROM Roles WHERE RolId = @RolId";
                using (SqlCommand cmd = new SqlCommand(cadena, cn))
                {
                    cmd.Parameters.AddWithValue("@RolId", rolId);
                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return new RolDTO
                            {
                                RolId = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Descripcion = lector.IsDBNull(2) ? string.Empty : lector.GetString(2),
                                Estado = lector.GetBoolean(3)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Crear(RolDTO rol)
        {
            try
            {
                using (SqlConnection cn = _conexion.AbrirConexion())
                {
                    string cadena = "INSERT INTO Roles (Nombre, Descripcion, Estado) VALUES (@Nombre, @Descripcion, @Estado)";
                    using (SqlCommand cmd = new SqlCommand(cadena, cn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", rol.Descripcion ?? "");
                        cmd.Parameters.AddWithValue("@Estado", rol.Estado);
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

        public bool Actualizar(RolDTO rol)
        {
            try
            {
                using (SqlConnection cn = _conexion.AbrirConexion())
                {
                    string cadena = "UPDATE Roles SET Nombre = @Nombre, Descripcion = @Descripcion, Estado = @Estado WHERE RolId = @RolId";
                    using (SqlCommand cmd = new SqlCommand(cadena, cn))
                    {
                        cmd.Parameters.AddWithValue("@RolId", rol.RolId);
                        cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", rol.Descripcion ?? "");
                        cmd.Parameters.AddWithValue("@Estado", rol.Estado);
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

        public bool Eliminar(int rolId)
        {
            try
            {
                using (SqlConnection cn = _conexion.AbrirConexion())
                {
                    string cadena = "UPDATE Roles SET Estado = 0 WHERE RolId = @RolId";
                    using (SqlCommand cmd = new SqlCommand(cadena, cn))
                    {
                        cmd.Parameters.AddWithValue("@RolId", rolId);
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
    }
}
