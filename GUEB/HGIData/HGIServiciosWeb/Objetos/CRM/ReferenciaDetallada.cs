using HGIData.HGIServiciosWeb.Objetos.CRM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ReferenciaDetallada : ReferenciaBase
    {
        public MarcaReferencia MarcaReferencia { get; set; }
        public LineasReferencia LineaReferencia { get; set; }
        public Tercero Tercero { get; set; }
    }
}
