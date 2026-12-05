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
    public partial class Equipos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        //Conexion a la base de datos y llenado del GridView
        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM equipos", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    gvEquipos.DataSource = rdr;
                    gvEquipos.DataBind();
                }
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(txtIdEquipo.Text, out int IdEquipo))
            {
                // Mostrar un mensaje de error si el ID del equipo no es un número válido
                lblError2.Text = "Por favor, ingrese un ID de equipo válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtIdEquipo.Text) || string.IsNullOrWhiteSpace(txtTipoEquipo.Text) || string.IsNullOrWhiteSpace(txtModeloEquipo.Text) || string.IsNullOrWhiteSpace(txtIdUsuario.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError2.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtIdUsuario.Text, out int IdUsuario))
            {
                // Mostrar un mensaje de error si el ID del usuario no es un número válido
                lblError2.Text = "Por favor, ingrese un ID de usuario válido.";
                return;
            }

            // Se llena el GridView después de agregar el usuario

            if (Capa_Logica.logicaequipos.AgregarEquipo(IdEquipo, txtTipoEquipo.Text, txtModeloEquipo.Text, IdUsuario) > 0)
            {
                LlenarGrid();
                lblError2.Text = "Equipo agregado correctamente.";
            }
            else
            {
                lblError2.Text = "Verifique que el ID del Usuario exista.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(txtIdEquipo.Text, out int IdEquipo))
            {
                // Mostrar un mensaje de error si el ID del equipo no es un número válido
                lblError2.Text = "Por favor, ingrese un ID de equipo válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtIdEquipo.Text) || string.IsNullOrWhiteSpace(txtTipoEquipo.Text) || string.IsNullOrWhiteSpace(txtModeloEquipo.Text) || string.IsNullOrWhiteSpace(txtIdUsuario.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError2.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (!int.TryParse(txtIdUsuario.Text, out int IdUsuario))
            {
                // Mostrar un mensaje de error si el ID del usuario no es un número válido
                lblError2.Text = "Por favor, ingrese un ID de usuario válido.";
                return;
            }

            // Se llena el GridView después de actualizar el equipo

            if (Capa_Logica.logicaequipos.ActualizarEquipo(IdEquipo, txtTipoEquipo.Text, txtModeloEquipo.Text, IdUsuario) > 0)
            {
                LlenarGrid();
                lblError2.Text = "Equipo actualizado correctamente.";
            }
            else
            {
                lblError2.Text = "Verifique que el ID del equipo y del usuario existan.";
            }
        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos

            if (string.IsNullOrWhiteSpace(txtIdEquipo.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError2.Text = "Por favor, complete el campo ID del Equipo.";
                return;
            }

            // Validar que el ID del equipo sea un número válido
            if (!int.TryParse(txtIdEquipo.Text, out int IdEquipo))
            {
                // Mostrar un mensaje de error si el ID del equipo no es un número válido
                lblError2.Text = "Por favor, ingrese un ID de equipo válido.";
                return;
            } 

            // Se llena el GridView después de eliminar el equipo
            if (Capa_Logica.logicaequipos.EliminarEquipo(IdEquipo) > 0)
            {
                LlenarGrid();
                lblError2.Text = "Equipo eliminado correctamente.";
            }
            else
            {
                lblError2.Text = "Verifique que el ID del equipo exista y no esté vinculado a otros registros.";
            }
        }
    }
}