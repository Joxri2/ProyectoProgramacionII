using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class Tecnicos
    {
        // Atributos
        // ID del técnico
        private int tecnicoid;

        public int Tecnicoid
        {
            get { return tecnicoid; }
            set { tecnicoid = value; }
        }

        // Nombre del técnico
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        //Especialidad del técnico
        private string especialidad;

        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }
    }
}