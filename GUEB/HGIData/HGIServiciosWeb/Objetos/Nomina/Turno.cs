using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Turno
    {
        public int IdTurnos { get; set; }
        public string Descripcion { get; set; }
        public string HoraI { get; set; }
        public string HoraF { get; set; }
        public System.Nullable<decimal> HorasBase { get; set; }
        public System.Nullable<short> TrabajaFestivos { get; set; }
        public System.Nullable<short> CompensaFestivos { get; set; }

    }
}
