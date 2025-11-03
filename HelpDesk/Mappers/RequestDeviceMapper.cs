using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class RequestDeviceMapper
    {

        public static SolicitudEquipoEntity TextToEntityDevice(string title, string detalle, string username, string comentarios)
        {
            return new SolicitudEquipoEntity()
            {
                Titulo = title,
                Estatus = EstatusSolicitud.PorAsignar,
                Detalle = detalle,
                Usuario = new UserEntity()
                {
                    Username = username,
                },
                Comentarios = comentarios,
                Tipo = TipoSolicitud.Físico,
            };
        }

        public static SolicitudEquipoEntity TextToEntityAssignment(string title, string detalle, string username, string tipo, string equipo)
        {
            return new SolicitudEquipoEntity()
            {
                Titulo = title,
                Estatus = EstatusSolicitud.PorAsignar,
                Detalle = detalle,
                Usuario = new UserEntity()
                {
                    Username = username,
                },
                Comentarios = tipo + " " + equipo,
                Tipo = TipoSolicitud.Equipo,
            };
        }
    }
}