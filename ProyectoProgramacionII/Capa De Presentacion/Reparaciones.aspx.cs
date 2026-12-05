using ProyectoProgramacionII.Capa_De_Datos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoProgramacionII.Capa_De_Presentacion
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        // Método para llenar el GridView con los datos de la tabla "reparaciones"
        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM reparaciones", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    gvReparaciones.DataSource = rdr;
                    gvReparaciones.DataBind();
                }
            }
        }

        // Método para manejar el evento de clic del botón "Agregar"
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdReparacion.Text, out int IdReparacion))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de reparación válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtIdReparacion.Text) || string.IsNullOrWhiteSpace(txtIdEquipo.Text) || string.IsNullOrWhiteSpace(txtFechaSolicitud.Text) || string.IsNullOrWhiteSpace(txtEstado.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtIdEquipo.Text, out int IdEquipo))
            {
                // Mostrar un mensaje de error si el ID del equipo no es un número válido
                lblError.Text = "Por favor, ingrese un ID de equipo válido.";
                return;
            }
     

                // Validar y convertir el texto del cuadro de fecha a un objeto DateTime real
                if (!DateTime.TryParse(txtFechaSolicitud.Text, out DateTime fechaSolicitud))
                {
                    lblError.Text = "Por favor, ingrese una fecha válida.";
                    return;
                }

                if (Capa_Logica.logicareparaciones.AgregarReparacion(IdReparacion, IdEquipo, fechaSolicitud, txtEstado.Text) > 0)
                {
                    LlenarGrid();
                    lblError.Text = "Reparación agregada correctamente.";
                }
                else
                {
                    lblError.Text = "Verifique que el ID del Equipo exista.";
                }
            
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtIdReparacion.Text) || string.IsNullOrWhiteSpace(txtIdEquipo.Text) || string.IsNullOrWhiteSpace(txtFechaSolicitud.Text) || string.IsNullOrWhiteSpace(txtEstado.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtIdReparacion.Text, out int IdReparacion))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de reparación válido.";
                return;
            }

            if (!int.TryParse(txtIdEquipo.Text, out int IdEquipo))
            {
                // Mostrar un mensaje de error si el ID del equipo no es un número válido
                lblError.Text = "Por favor, ingrese un ID de equipo válido.";
                return;
            }

            // Validar y convertir el texto del cuadro de fecha a un objeto DateTime real
            if (!DateTime.TryParse(txtFechaSolicitud.Text, out DateTime fechaSolicitud))
            {
                lblError.Text = "Por favor, ingrese una fecha válida.";
                return;
            }

            // Ejecutar la actualización
            if (Capa_Logica.logicareparaciones.ActualizarReparacion(IdReparacion, IdEquipo, fechaSolicitud, txtEstado.Text) > 0)
            {
                LlenarGrid();
                lblError.Text = "Reparación actualizada correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID del Equipo y el ID de la reparación existan.";
            }
        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdReparacion.Text, out int IdReparacion))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de reparación válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtIdReparacion.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (Capa_Logica.logicareparaciones.EliminarReparacion(IdReparacion) > 0)
            {
                LlenarGrid();
                lblError.Text = "Reparación eliminada correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID de la reparación exista y no esté vinculado a otros registros.";
            }
        }
    }
}