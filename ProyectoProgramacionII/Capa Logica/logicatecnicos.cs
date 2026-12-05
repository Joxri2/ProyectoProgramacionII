using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_Logica
{
    public class logicatecnicos
    {
        //Agregar un técnico a la base de datos
        public static int Agregartecnicos(int tecnicoid, string nombre, string especialidad)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Insertar un nuevo técnico en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_agregartecnico", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@tecnicoid", tecnicoid));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@especialidad", especialidad));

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

        // Eliminar un técnico de la base de datos
        public static int Eliminartecnicos(int tecnicoid)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Eliminar un técnico de la base de datos
                    SqlCommand cmd = new SqlCommand("sp_eliminartecnico", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar el parámetro a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@tecnicoid", tecnicoid));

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

        // Actualizar un técnico en la base de datos
        public static int Actualizartecnicos(int tecnicoid, string nombre, string especialidad)
        {
            int retorno = 0;
            SqlConnection Conn = new SqlConnection();
            try
            {
                using (Conn = Capa_Logica.DBcon.obtenerConexion())
                {
                    // Actualizar un técnico en la base de datos
                    SqlCommand cmd = new SqlCommand("sp_modificartecnico", Conn)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    // Agregar los parámetros a la consulta SQL
                    cmd.Parameters.Add(new SqlParameter("@tecnicoid", tecnicoid));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@especialidad", especialidad));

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