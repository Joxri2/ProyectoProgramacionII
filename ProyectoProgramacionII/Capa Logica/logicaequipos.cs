using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicaequipos
    {
        //Agregar un equipo a la base de datos
        public static int AgregarEquipo(int idEquipo, string tipoEquipo, string modelo, int idUsuario)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Insertar un nuevo equipo en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_agregarequipo", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idEquipo", idEquipo));
                    cmd.Parameters.Add(new SqlParameter("@tipoEquipo", tipoEquipo));
                    cmd.Parameters.Add(new SqlParameter("@modelo", modelo));
                    cmd.Parameters.Add(new SqlParameter("@idUsuario", idUsuario));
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

        // Eliminar un equipo de la base de datos
        public static int EliminarEquipo(int idEquipo)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Eliminar un equipo de la base de datos
                    SqlCommand cmd = new SqlCommand("sp_eliminarequipo", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar el parámetro a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idEquipo", idEquipo));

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

        // Actualizar un equipo en la base de datos
        public static int ActualizarEquipo(int idEquipo, string tipoEquipo, string modelo, int idUsuario)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Actualizar un equipo en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_modificarequipo", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idEquipo", idEquipo));
                    cmd.Parameters.Add(new SqlParameter("@tipoEquipo", tipoEquipo));
                    cmd.Parameters.Add(new SqlParameter("@modelo", modelo));
                    cmd.Parameters.Add(new SqlParameter("@idUsuario", idUsuario));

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