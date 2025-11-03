using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Entities
{
    public class SolicitudSistemaEntity : SolicitudEntity
    {
        public List<ActividadEntity> Actividades { get; set; }
        public SistemaEntity Sistema { get; set; }
    }
}