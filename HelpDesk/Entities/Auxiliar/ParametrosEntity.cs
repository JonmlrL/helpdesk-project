
namespace HelpDesk.Entities.Auxiliar
{
    public class ParametrosEntity
    {
        public SistemaEntity Sistema { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Valor { get; set; } = string.Empty;
    }
}