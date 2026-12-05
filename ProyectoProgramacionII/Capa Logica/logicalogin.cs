using Microsoft.Win32;
using ProyectoProgramacionII.Capa_De_Datos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicalogin
    {
        public static int Validar(string usuario, string clave)
        {
            int resultado = 0;

            cls_Login.clave = clave;
            cls_Login.usuario = usuario;

            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            try
            {
                using (SqlConnection conexion = new SqlConnection(connectionString))
                using (SqlCommand comando = new SqlCommand("sp_login", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("@usuario", cls_Login.usuario);
                    comando.Parameters.AddWithValue("@clave", cls_Login.clave);

                    conexion.Open();
                    int cantidad = (int)comando.ExecuteScalar();

                    if (cantidad > 0)
                    {
                        cls_Login.SetUsuario(usuario);
                        resultado = 1;
                    }
                    else
                    {
                        resultado = 0;
                    }

                    return resultado;
                }
            }
            catch (Exception ex)
            {
                resultado = 0;
                // Manejar la excepción según sea necesario
                throw new Exception("Error al validar el usuario: " + ex.Message);
            }
        }
    }
}
