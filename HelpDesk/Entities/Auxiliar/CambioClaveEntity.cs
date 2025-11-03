

namespace HelpDesk.Entities.Auxiliar
{
    public class CambioClaveEntity
    {
        public string ClaveActual { get; set; } = string.Empty;

        public string ClaveNueva { get; set; } = string.Empty;

        public string ClaveRepetir { get; set; } = string.Empty;

        public UserEntity User { get; set; }
    }
}