using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicausuario
    {

        //Agregar un usuario a la base de datos
        public static int Agregarusuarios(int usuarioid, string nombre, string correo, string telefono)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Insertar un nuevo usuario en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_agregarusuario", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@usuarioid", usuarioid));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@correo", correo));
                    cmd.Parameters.Add(new SqlParameter("@telefono", telefono));

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                retorno = 0;
            }
            finally
            {
                Conn.Close();
            }

            return retorno;
        }

        // Eliminar un usuario de la base de datos
        public static int Eliminarusuarios(string idusuario)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Eliminar un usuario de la base de datos
                    SqlCommand cmd = new SqlCommand("sp_eliminarusuarios", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar el parámetro a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idusuario", idusuario));

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                retorno = 0;
            }
            finally
            {
                Conn.Close();
            }

            return retorno;
        }

        // Actualizar un usuario en la base de datos
        public static int Actualizarusuarios(int usuarioid, string nombre, string correo, string telefono)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Actualizar un usuario en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_modificarusuarios", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@usuarioid", usuarioid));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@correo", correo));
                    cmd.Parameters.Add(new SqlParameter("@telefono", telefono));

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                retorno = 0;
            }
            finally
            {
                Conn.Close();
            }

            return retorno;
        }
    }
}