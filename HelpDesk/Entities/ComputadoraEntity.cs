using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Entities
{
    public class ComputadoraEntity : EquipoEntity
    {
        public string SO { get; set; } = string.Empty;

        public string CPU { get; set; } = string.Empty;

        public double VelocidadCPU { get; set; }

        public int MemoriaRam { get; set; }

        public string HDD { get; set; } = string.Empty;

        public int SDD { get; set; }

        public string FechaCompra { get; set; } = string.Empty;

        public string Office { get; set; } = string.Empty;

        public int MSProject { get; set; }

        public int MSVisio { get; set; } 

        public TipoComputadora Tipo { get; set; }


    }
}