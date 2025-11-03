using System;

namespace HelpDesk.Entities
{
    public class InventarioEntity
    {
        public TipoEquipoEntity Equipo { get; set; }

        public string Username { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public DateTime FechaUpdate { get;} = DateTime.Now;
    }
}