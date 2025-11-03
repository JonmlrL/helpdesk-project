
using HelpDesk.Enums;
using System;

namespace HelpDesk.Entities
{
    public class AsignacionEntity
    {

        public int Id { get; set; }

        public Estatus Estatus { get; set; }

        public EstatusEquipo Tipo { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public DateTime FechaFin { get; set; }

        public UserEntity User { get; set; }

        public EspacioEntity Espacio { get; set; }

        public EquipoEntity Equipo { get; set; }

        public SolicitudEntity SolicitudEntity { get; set; }

    }
}