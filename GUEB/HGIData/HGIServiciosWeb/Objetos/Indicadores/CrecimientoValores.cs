using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CrecimientoValores
    {
        public int Anyo { get; set; }
        public int Mes { get; set; }
        public decimal Valor { get; set; }
        public decimal CrecimientoIndicador { get; set; }
        public decimal CrecimientoPorcentual { get; set; }
        public string NombreMes { get; set; }
        public string NombreCrecimiento { get; set; }
    }
}
