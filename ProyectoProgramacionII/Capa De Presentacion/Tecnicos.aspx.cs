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
    public partial class Tecnicos : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM tecnicos", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    gvTecnicos.DataSource = rdr;
                    gvTecnicos.DataBind();
                }
            }
        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            // Validar que el ID del Técnico sea un número válido

            if (!int.TryParse(txtIdTecnico.Text, out int IdTecnico))
            {
                // Mostrar un mensaje de error si el ID del técnico no es un número válido
                lblError3.Text = "Por favor, ingrese un ID de técnico válido.";
                return;
            }


            if (string.IsNullOrWhiteSpace(txtIdTecnico.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError3.Text = "Por favor, complete todos los campos.";
                return;
            }

            // Se llena el GridView después de borrar el técnico
            if (Capa_Logica.logicatecnicos.Eliminartecnicos(IdTecnico) > 0)
            {
                LlenarGrid();
                lblError3.Text = "Técnico borrado correctamente.";
            }
            else
            {
                lblError3.Text = "Verifique que el ID del técnico exista y no esté vinculado a otros registros.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que el ID del técnico sea un número válido
            if (!int.TryParse(txtIdTecnico.Text, out int IdTecnico))
            {
                // Mostrar un mensaje de error si el ID del técnico no es un número válido
                lblError3.Text = "Por favor, ingrese un ID de técnico válido.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIdTecnico.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError3.Text = "Por favor, complete todos los campos.";
                return;
            }

            // Se llena el GridView después de modificar el técnico
            if (Capa_Logica.logicatecnicos.Actualizartecnicos(IdTecnico, txtNombre.Text, txtEspecialidad.Text) > 0)
            {
                LlenarGrid();
                lblError3.Text = "Técnico modificado correctamente.";
            }
            else
            {
                lblError3.Text = "Verifique que el ID del técnico exista.";
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar que el ID del técnico sea un número válido
            if (!int.TryParse(txtIdTecnico.Text, out int IdTecnico))
            {
                // Mostrar un mensaje de error si el ID del técnico no es un número válido
                lblError3.Text = "Por favor, ingrese un ID de técnico válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtIdTecnico.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError3.Text = "Por favor, complete todos los campos.";
                return;
            }
            // Se llena el GridView después de agregar el usuario

            if (Capa_Logica.logicatecnicos.Agregartecnicos(IdTecnico, txtNombre.Text, txtEspecialidad.Text) > 0)
            {
                LlenarGrid();
                lblError3.Text = "Técnico agregado correctamente.";
            }
        }

        protected void gvTecnicos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}