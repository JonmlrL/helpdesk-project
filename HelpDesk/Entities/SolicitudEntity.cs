using HelpDesk.Enums;
using System;
using System.Collections.Generic;

namespace HelpDesk.Entities
{
    public class SolicitudEntity
    {
        public int Id { get; set; }

        public DateTime FechaSolicitud { get; set; } = DateTime.Now;

        public EstatusSolicitud Estatus { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public DateTime FechaSolucion { get; set; }

        public int Calificacion { get; set; }

        public string Comentarios { get; set; } = string.Empty;

        public string Detalle { get; set; } = string.Empty;

        public DateTime FechaFin { get; set; }

        public UserEntity Usuario { get; set; }

        public TipoSolicitud Tipo { get; set; }

        public AdjuntoEntity Adjunto { get; set; }
    }
}