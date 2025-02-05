using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public  class PagoDetallado
    {
        public Empresa Empresa { get; set; }
        public Tercero Tercero { get; set; }
        public PagoDetallado() { }
    }
}
