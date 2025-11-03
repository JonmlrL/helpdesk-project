using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Entities
{
    public class TipoUsuarioEntity
    {
        public int ID { get; set; }

        public string Descripcion { get; set; } = string.Empty;
    }
}