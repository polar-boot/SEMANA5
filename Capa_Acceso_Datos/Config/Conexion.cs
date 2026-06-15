using System;
using System.Data.SqlClient;

namespace Capa_Acceso_Datos.Config
{
    class Conexion
    {
        //sqlconnecction    Sirve para abrir o cerar la conexion a la base de datos
        private readonly string cadenaConexion =
            "Server=GABB;Database=Cuarto_MaySep2025;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection AbrirConexion() {

            SqlConnection nuevaConexion = new SqlConnection(cadenaConexion);
            if (nuevaConexion.State == System.Data.ConnectionState.Closed)
            {
                nuevaConexion.Open();
            }
            return nuevaConexion;
        }
    }
}