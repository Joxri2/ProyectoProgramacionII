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
    public partial class usuarios : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM usuario", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    gvUsuarios.DataSource = rdr;
                    gvUsuarios.DataBind();
                }
            }
        }



        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar que el ID del usuario sea un número válido
            if (!int.TryParse(txtId.Text, out int IdUsuario))
            {
                // Mostrar un mensaje de error si el ID del usuario no es un número válido
                lblError.Text = "Por favor, ingrese un ID de usuario válido.";
                return;
            }

            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }
            // Se llena el GridView después de agregar el usuario

            if (Capa_Logica.logicausuario.Agregarusuarios(IdUsuario, txtNombre.Text, txtCorreo.Text, txtTelefono.Text) > 0)
            {
                LlenarGrid();
                lblError.Text = "Usuario agregado correctamente.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que el ID del usuario sea un número válido
            if (!int.TryParse(txtId.Text, out int IdUsuario))
            {
                // Mostrar un mensaje de error si el ID del usuario no es un número válido
                lblError.Text = "Por favor, ingrese un ID de usuario válido.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            // Se llena el GridView después de modificar el usuario
            if (Capa_Logica.logicausuario.Actualizarusuarios(IdUsuario, txtNombre.Text, txtCorreo.Text, txtTelefono.Text) > 0)
            {
                LlenarGrid();
                lblError.Text = "Usuario modificado correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID del usuario exista y no este vinculado a otros registros.";
            }
        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            // Validar que el ID del usuario sea un número válido

            if (!int.TryParse(txtId.Text, out int IdUsuario))
            {
                // Mostrar un mensaje de error si el ID del usuario no es un número válido
                lblError.Text = "Por favor, ingrese un ID de usuario válido.";
                return;
            }


            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                // Mostrar un mensaje de error si algún campo está vacío
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            // Se llena el GridView después de borrar el usuario
            if (Capa_Logica.logicausuario.Eliminarusuarios(txtId.Text) > 0)
            {
                LlenarGrid();
                lblError.Text = "Usuario borrado correctamente.";
            }
            else
            {
                lblError.Text = "Verifique que el ID del usuario exista y no esté vinculado a otros registros.";
            }
        }

        protected void gvUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}