using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class Equipos
    {
        //Atributos
        //ID del equipo
        private int equipoid;
        public int Equipoid
        {
            get { return equipoid; }
            set { equipoid = value; }
        }
        //Tipo de equipo
        private string tipoequipo;
        public string Tipoequipo
        {
            get { return tipoequipo; }
            set { tipoequipo = value; }
        }

        //Modelo del equipo
        private string modelo;
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        //Id del usuario al que pertenece el equipo
        public Equipos(int usuarioid)
        {
            Usuarios usuario = new Usuarios();
            usuario.Usuarioid = usuarioid;
        }
    }
}