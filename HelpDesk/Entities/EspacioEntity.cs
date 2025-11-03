
using HelpDesk.Enums;

namespace HelpDesk.Entities
{
    public class EspacioEntity
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public Empresa Empresa { get; set; }
    }
}