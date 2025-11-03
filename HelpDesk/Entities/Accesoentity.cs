using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Entities
{
    public class AccesoEntity
    {
        public Estatus Acceso { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public UserEntity UsuarioRegisto { get; set; }

        public string TipoUsuario { get; set; } = string.Empty;

        public PermisoEntity Permiso { get; set; }
    }
}