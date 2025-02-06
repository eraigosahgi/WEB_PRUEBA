using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AgendaBase
    {
        public int CodigoAgenda { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public bool TodoDia { get; set; }
        public bool Recordar { get; set; }
        public string Observaciones { get; set; }
        public bool Agendar { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
        public int IdEvento { get; set; }
        public string Vinculado { get; set; }
        public string CodigoProducto { get; set; }
        public Guid IdSeguridad { get; set; }
    }
}
