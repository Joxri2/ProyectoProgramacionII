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
    public partial class DetallesReparacion : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM detallesreparacion", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    gvDetallesReparacion.DataSource = rdr;
                    gvDetallesReparacion.DataBind();
                }
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
      
            if (!int.TryParse(txtDetalleID.Text, out int DetalleID))
            {
                // Mostrar un mensaje de error si el ID de la detalle no es un número válido
                lblError.Text = "Por favor, ingrese un ID de Detalle válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtDetalleID.Text) || string.IsNullOrWhiteSpace(txtReparacionID.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text) || string.IsNullOrWhiteSpace(txtFechaInicio.Text) || string.IsNullOrWhiteSpace(txtFechaFinal.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtReparacionID.Text, out int IdReparacion))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de Reparación válido.";
                return;
            }


            // Validar y convertir el texto del cuadro de fecha a un objeto DateTime real
            if (!DateTime.TryParse(txtFechaInicio.Text, out DateTime fechaInicio))
            {
                lblError.Text = "Por favor, ingrese una fecha de inicio válida.";
                return;
            }

            if (!DateTime.TryParse(txtFechaFinal.Text, out DateTime fechaFin))
            {
                lblError.Text = "Por favor, ingrese una fecha de finalización válida.";
                return;
            }

            if (Capa_Logica.logicadetallesrep.AgregarDetalle(DetalleID, IdReparacion, txtDescripcion.Text, fechaInicio, fechaFin) > 0)
            {
                LlenarGrid();
                lblError.Text = "Detalle agregado correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID de la reparación exista.";
            }

        }
        

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtDetalleID.Text) || string.IsNullOrWhiteSpace(txtReparacionID.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text) || string.IsNullOrWhiteSpace(txtFechaInicio.Text) || string.IsNullOrWhiteSpace(txtFechaFinal.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtReparacionID.Text, out int IdReparacion))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de reparación válido.";
                return;
            }

            if (!int.TryParse(txtDetalleID.Text, out int DetalleID))
            {
                // Mostrar un mensaje de error si el ID del equipo no es un número válido
                lblError.Text = "Por favor, ingrese un ID de detalle válido.";
                return;
            }

            // Validar y convertir el texto del cuadro de fecha a un objeto DateTime real
            if (!DateTime.TryParse(txtFechaInicio.Text, out DateTime fechaInicio))
            {
                lblError.Text = "Por favor, ingrese una fecha de inicio válida.";
                return;
            }

            if (!DateTime.TryParse(txtFechaFinal.Text, out DateTime fechaFin))
            {
                lblError.Text = "Por favor, ingrese una fecha de finalización válida.";
                return;
            }

            // Ejecutar la actualización
            if (Capa_Logica.logicadetallesrep.ActualizarDetalle(DetalleID, IdReparacion, txtDescripcion.Text, fechaInicio, fechaFin) > 0)
            {
                LlenarGrid();
                lblError.Text = "Detalle actualizado correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID de la reparación y el ID del detalle existan.";
            }
        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDetalleID.Text, out int DetalleID))
            {
                // Mostrar un mensaje de error si el ID del detalle no es un número válido
                lblError.Text = "Por favor, ingrese un ID de detalle válido.";
                return;
            }
            // Ejecutar la eliminación
            if (Capa_Logica.logicadetallesrep.EliminarDetalle(DetalleID) > 0)
            {
                LlenarGrid();
                lblError.Text = "Detalle eliminado correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID del detalle exista y no esté vinculado a otros registros.";
            }

        }
    }
}