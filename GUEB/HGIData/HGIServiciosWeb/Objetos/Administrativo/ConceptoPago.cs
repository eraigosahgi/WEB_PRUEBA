using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ConceptoPago
    {
        public string IdConcepto { get; set; }
        public string Descripcion { get; set; }
        public short TipoConcepto { get; set; }
        public string CuentaNIIF { get; set; }
        public string CuentaPCGA { get; set; }
        public int Operacion { get; set; }
        public short Cartera { get; set; }
        public int Comision { get; set; }
    }
}
