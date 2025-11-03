using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Entities
{
    public class ProblemaFrecuenteEntity
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Solucion { get; set; } = string.Empty;

    }
}