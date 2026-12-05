using ProyectoProgramacionII.Capa_De_Presentacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class Reparaciones
    {
        // Atributos
        private int idReparacion;

        public int IdReparacion
        {
            get { return idReparacion; }
            set { idReparacion = value; }
        }

        // ID del equipo asociado a la reparación
        public Reparaciones(int equipoId)
        {
            Equipos equipo = new Equipos(equipoId);
            equipo.Equipoid = equipoId;
        }

        // Fecha de solicitud de la reparación
        private DateTime fechaSolicitud;

        public DateTime FechaSolicitud
        {
            get { return fechaSolicitud; }
            set { fechaSolicitud = value; }
        }

        private string estado;

        public string Estado
        {
            get { return estado; }
            set { estado = value; }
        }
    }
}