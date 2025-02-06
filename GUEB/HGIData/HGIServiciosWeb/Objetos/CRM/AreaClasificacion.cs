using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class AreaClasificacion
    {
        public string CodigoArea { get; set; }
        public short Tipo { get; set; }
        public short Codigo { get; set; }
        public string Nombre { get; set; }
        public int Color { get; set; }
        public string ColorHexadecimal { get; set; }
        public string ColorRgba { get; set; }
    }
}
