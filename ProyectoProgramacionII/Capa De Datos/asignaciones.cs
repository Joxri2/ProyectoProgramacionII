using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class asignaciones
    {
        // Atributos
        private int idAsignacion;
        public int IdAsignacion
        {
            get { return idAsignacion; }
            set { idAsignacion = value; }
        }

        // ID de la reparación y del técnico asociados a la asignación
        public asignaciones(int ReparacionId, int TecnicoId)
        {
            Reparaciones reparacion = new Reparaciones(ReparacionId);
            reparacion.IdReparacion = ReparacionId;

            Tecnicos tecnico = new Tecnicos();
            tecnico.Tecnicoid = TecnicoId;
        }

        // Fecha de asignación
        private DateTime fechaAsignacion;
        public DateTime FechaAsignacion
        {
            get { return fechaAsignacion; }
            set { fechaAsignacion = value; }
        }
    }
}