using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicadetallesrep
    {
        //Agregar un detalle a la base de datos
        public static int AgregarDetalle(int detalleid, int idreparacion, string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Insertar un nuevo detalle en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_agregardetalles", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@detalleid", detalleid));
                    cmd.Parameters.Add(new SqlParameter("@idreparacion", idreparacion));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@fechaInicio", fechaInicio));
                    cmd.Parameters.Add(new SqlParameter("@fechaFin", fechaFin));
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

        // Eliminar un detalle de la base de datos
        public static int EliminarDetalle(int idDetalle)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Eliminar un detalle de la base de datos
                    SqlCommand cmd = new SqlCommand("sp_eliminardetalles", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar el parámetro a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idDetalle", idDetalle));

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

        // Actualizar un detalle de la base de datos
        public static int ActualizarDetalle(int idDetalle, int idReparacion, string descripcion, DateTime fechaInicio, DateTime fechaFin)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Actualizar un detalle en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_modificardetalles", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idReparacion", idReparacion));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@fechaInicio", fechaInicio));
                    cmd.Parameters.Add(new SqlParameter("@fechaFin", fechaFin));
                    cmd.Parameters.Add(new SqlParameter("@idDetalle", idDetalle));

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