using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ContratoTerceroDetallado : ContratoTerceroBase
    {
        public Tercero Tercero { get; set; }
        public Referencia ReferenciaTercero { get; set; }
    }
}
