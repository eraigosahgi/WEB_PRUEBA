using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class RetencionFuente
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public int Base { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal PorcentajePn { get; set; }
        public int BaseIca { get; set; }
        public decimal PorcentajeIca { get; set; }
    }
}
