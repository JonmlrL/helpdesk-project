using HelpDesk.Enums;


namespace HelpDesk.Entities
{
    public class EquipoEntity
    {
        public string Serial { get; set; } = string.Empty;

        public TipoEquipoEntity TipoEquipo { get; set; }

        public UserEntity User { get; set; } 

        public string Comentarios { get; set; } = string.Empty;

        public EstatusEquipo Estatus { get; set; }

        public string Modelo { get; set; } = string.Empty;

    }
}