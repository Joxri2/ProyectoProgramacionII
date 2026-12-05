using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class Usuarios
    {
        //Atributos
        //ID del usuario
        private int usuarioid;
        public int Usuarioid
        {
            get { return usuarioid; }
            set { usuarioid = value; }
        }
        //Nombre del usuario
        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        //Correo del usuario
        private string correoelectronico;
        public string Correoelectronico
        {
            get { return correoelectronico; }
            set { correoelectronico = value; }
        }
        //Teléfono del usuario
        private string telefono;
        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }
    }
}