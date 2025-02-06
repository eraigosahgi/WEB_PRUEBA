using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadesTipoEvento
    {
        public string TipoEvento { get; set; }
        public string Actividad { get; set; }
        public Nullable<int> Orden { get; set; }
        public string DescripcionActividad { get; set; }
        public string DescripcionEvento { get; set; }
    }
}
