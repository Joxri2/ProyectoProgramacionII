using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicaasignaciones
    {
        //Agregar una asignacion a la base de datos
        public static int AgregarAsignacion(int asignacionid, int reparacionid, int tecnicoid, DateTime fechaasignacion)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Insertar una nueva asignacion en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_agregarasignacion", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@asignacionid", asignacionid));
                    cmd.Parameters.Add(new SqlParameter("@reparacionid", reparacionid));
                    cmd.Parameters.Add(new SqlParameter("@tecnicoid", tecnicoid));
                    cmd.Parameters.Add(new SqlParameter("@fechaasignacion", fechaasignacion));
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

        public static int EliminarAsignacion(int idAsignacion)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Eliminar una asignacion de la base de datos
                    SqlCommand cmd = new SqlCommand("sp_eliminarasignacion", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar el parámetro a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@idAsignacion", idAsignacion));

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
        public static int ActualizarAsignacion(int asignacionid, int reparacionid, int tecnicoid, DateTime fechaasignacion)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Actualizar una asignacion en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_modificarasignacion", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@AsignacionID", asignacionid));
                    cmd.Parameters.Add(new SqlParameter("@ReparacionID", reparacionid));
                    cmd.Parameters.Add(new SqlParameter("@TecnicoID", tecnicoid));
                    cmd.Parameters.Add(new SqlParameter("@Fecha", fechaasignacion));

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
