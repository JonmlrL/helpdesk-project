

namespace HelpDesk.Entities
{
    public class SolicitudEquipoEntity : SolicitudEntity
    {
        public AsignacionEntity Asignacion { get; set; }

        public UserEntity UsuarioAsig { get; set; }
    }
}