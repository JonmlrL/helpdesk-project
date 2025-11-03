
using HelpDesk.Enums;

namespace HelpDesk.Entities
{
    public class UserEntity
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string CodEmpleado { get; set; } = string.Empty;

        public string TipoUsuario { get; set; }

        public Estatus Estatus { get; set; }

        public string Correo { get; set; } = string.Empty;
    }
}