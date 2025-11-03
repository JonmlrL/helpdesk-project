
using HelpDesk.Enums;
using System;

namespace HelpDesk.Entities
{
    public class ActividadEntity
    {
        public DateTime Fecha { get; set; } = DateTime.Now;

        public Estatus Estatus { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaCulminacion { get; set; } 

        public SolicitudEntity Solicitud { get; set; }

        public UserEntity Usuario { get; set; }

        public int TiempoCulminacion { get; set; }
    }
}