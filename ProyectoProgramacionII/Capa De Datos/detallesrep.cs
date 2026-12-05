using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoProgramacionII.Capa_De_Datos
{
    public class detallesrep
    {
        // Atributos
        private int idDetalle;

        public int IdDetalle
        {
            get { return idDetalle; }
            set { idDetalle = value; }
        }

        // ID de la reparación asociada al detalle
        public detallesrep(int reparacionId)
        {
            Reparaciones detreparacion = new Reparaciones(reparacionId);
            detreparacion.IdReparacion = reparacionId;
        }

        // Descripción del detalle de la reparación
        private string descripcion;

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        //Fecha de inicio
        private DateTime fechaInicio;

        public DateTime FechaInicio
        {
            get { return fechaInicio; }
            set { fechaInicio = value; }
        }

        //Fecha de fin
        private DateTime fechaFin;

        public DateTime FechaFin
        {
            get { return fechaFin; }
            set { fechaFin = value; }
        }

    }
}