using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class FormaPago
    {
        public short Codigo { get; set; }
        public string Descripcion { get; set; }
        public System.Nullable<short> FormaPagoGrupo { get; set; }
    }
}
