using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Linea
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public Decimal Porcentaje { get; set; }
        public short VendedorDetalle { get; set; }
    }
}
