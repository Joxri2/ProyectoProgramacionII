using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicareparaciones
    {
        //Agregar un equipo a la base de datos
        public static int AgregarReparacion(int idreparacion, int idEquipo, DateTime fechasolicitud, string Estado)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Insertar un nuevo equipo en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_agregarreparacion", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idReparacion", idreparacion));
                    cmd.Parameters.Add(new SqlParameter("@idEquipo", idEquipo));
                    cmd.Parameters.Add(new SqlParameter("@fechasolicitud", fechasolicitud));
                    cmd.Parameters.Add(new SqlParameter("@Estado", Estado));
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
        public static int EliminarReparacion(int idReparacion)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Eliminar un equipo de la base de datos
                    SqlCommand cmd = new SqlCommand("sp_eliminarreparacion", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar el parámetro a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idReparacion", idReparacion));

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

        // Actualizar un reparacion en la base de datos
        public static int ActualizarReparacion(int idReparacion, int IdEquipo, DateTime fechasolicitud, string estado)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Actualizar un equipo en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_actualizarreparacion", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idReparacion", idReparacion));
                    cmd.Parameters.Add(new SqlParameter("@IdEquipo", IdEquipo));
                    cmd.Parameters.Add(new SqlParameter("@fechasolicitud", fechasolicitud));
                    cmd.Parameters.Add(new SqlParameter("@Estado", estado));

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
