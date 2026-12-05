using ProyectoProgramacionII.Capa_De_Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoProgramacionII.Capa_De_Presentacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si viene de "Cerrar sesión" se limpia la sesión y los campos
            if (Request.QueryString["salir"] != null)
            {
                Session.Clear();
                Session.Abandon();
                cls_Login.usuario = string.Empty;
                cls_Login.clave = string.Empty;

                txtUsuario.Text = string.Empty;
                txtClave.Text = string.Empty;
            }
            else if (!IsPostBack)
            {
                txtUsuario.Text = string.Empty;
                txtClave.Text = string.Empty;
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            if (Capa_Logica.logicalogin.Validar(txtUsuario.Text, txtClave.Text) == 1)
            {
                Session["usuario"] = txtUsuario.Text;
                Response.Redirect("Menu.aspx");
            }
            else
            {
                lblError.Text = "Usuario o contraseña incorrectos.";
            }
        }
    }
}