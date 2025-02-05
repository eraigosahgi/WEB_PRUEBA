using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Calendario
    {
        public int CodigoEmpresa { get; set; }
        public short Anyo { get; set; }
        public short Periodo { get; set; }
        public short Aplicativo { get; set; }
        public short PeriodoCerrado { get; set; }
    }
}
