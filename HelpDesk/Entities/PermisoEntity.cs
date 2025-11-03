

namespace HelpDesk.Entities
{
    public class PermisoEntity
    {

        public int Id { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public SistemaEntity Sistema { get; set; }
    }
}