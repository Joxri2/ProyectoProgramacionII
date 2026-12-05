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
    public partial class Asignaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        // Método para llenar el GridView con los datos de la tabla "asignaciones"
        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM asignaciones", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    gvAsignaciones.DataSource = rdr;
                    gvAsignaciones.DataBind();
                }
            }
        }
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtAsignacionID.Text) || string.IsNullOrWhiteSpace(txtReparacionID.Text) || string.IsNullOrWhiteSpace(txtTecnicoID.Text) || string.IsNullOrWhiteSpace(txtFechaAsignacion.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtAsignacionID.Text, out int AsignacionID))
            {
                // Mostrar un mensaje de error si el ID de la asignación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de asignación válido.";
                return;
            }

            if (!int.TryParse(txtReparacionID.Text, out int ReparacionID))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de reparación válido.";
                return;
            }

            if (!int.TryParse(txtTecnicoID.Text, out int TecnicoID))
            {
                // Mostrar un mensaje de error si el ID del técnico no es un número válido
                lblError.Text = "Por favor, ingrese un ID de técnico válido.";
                return;
            }


            // Validar y convertir el texto del cuadro de fecha a un objeto DateTime real
            if (!DateTime.TryParse(txtFechaAsignacion.Text, out DateTime fechaAsignacion))
            {
                lblError.Text = "Por favor, ingrese una fecha válida.";
                return;
            }

            if (Capa_Logica.logicaasignaciones.AgregarAsignacion(AsignacionID, ReparacionID, TecnicoID, fechaAsignacion) > 0)
            {
                LlenarGrid();
                lblError.Text = "Asignación agregada correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que todos los IDs existan.";
            }

        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtAsignacionID.Text) || string.IsNullOrWhiteSpace(txtReparacionID.Text) || string.IsNullOrWhiteSpace(txtTecnicoID.Text) || string.IsNullOrWhiteSpace(txtFechaAsignacion.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtAsignacionID.Text, out int AsignacionID))
            {
                // Mostrar un mensaje de error si el ID de la asignación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de asignación válido.";
                return;
            }

            if (!int.TryParse(txtReparacionID.Text, out int ReparacionID))
            {
                // Mostrar un mensaje de error si el ID de la reparación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de reparación válido.";
                return;
            }

            if (!int.TryParse(txtTecnicoID.Text, out int TecnicoID))
            {
                // Mostrar un mensaje de error si el ID del técnico no es un número válido
                lblError.Text = "Por favor, ingrese un ID de técnico válido.";
                return;
            }


            // Validar y convertir el texto del cuadro de fecha a un objeto DateTime real
            if (!DateTime.TryParse(txtFechaAsignacion.Text, out DateTime fechaAsignacion))
            {
                lblError.Text = "Por favor, ingrese una fecha válida.";
                return;
            }

            if (Capa_Logica.logicaasignaciones.ActualizarAsignacion(AsignacionID, ReparacionID, TecnicoID, fechaAsignacion) > 0)
            {
                LlenarGrid();
                lblError.Text = "Asignación actualizada correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que todos los IDs existan.";
            }

        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtAsignacionID.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete el campo de ID de asignación.";
                return;
            }

            if (!int.TryParse(txtAsignacionID.Text, out int AsignacionID))
            {
                // Mostrar un mensaje de error si el ID de la asignación no es un número válido
                lblError.Text = "Por favor, ingrese un ID de asignación válido.";
                return;
            }

            if (Capa_Logica.logicaasignaciones.EliminarAsignacion(AsignacionID) > 0)
            {
                LlenarGrid();
                lblError.Text = "Asignación eliminada correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID de asignación exista y no esté vinculado a otros registros.";
            }


        }
    }
}