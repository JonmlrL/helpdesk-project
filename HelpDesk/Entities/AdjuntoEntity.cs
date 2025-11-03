
using HelpDesk.Enums;

namespace HelpDesk.Entities
{
    public class AdjuntoEntity
    {
        public int Id { get; set; }

        public string Descripcion { get; set; } = string.Empty;
         
        public string NombreDoc { get; set; } = string.Empty;
    }
}