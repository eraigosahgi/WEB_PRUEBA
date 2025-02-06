using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Crecimiento
    {
        public string Nombre { get; set; }
        public List<CrecimientoValores> Valores { get; set; }
    }
}
