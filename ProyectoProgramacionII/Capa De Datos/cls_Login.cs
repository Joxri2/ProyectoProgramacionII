using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class cls_Login
    {
        //Atributos
        //ID del login
        public int Id { get; set; }
        //Usuario para entrar al sistema
        public static string usuario { get; set; }


        //Clave del usuario
        public static string clave { get; set; }

        public static string GetUsuario()
        {
            return "Bienvenido, " + usuario;
        }

        public static void SetUsuario(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("El valor no puede ser nulo o vacío.", nameof(value));
            }
            usuario = value;
        }
    }
}