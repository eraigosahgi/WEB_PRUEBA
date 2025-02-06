using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DetalleCertificadoRetencion
    {
        public short Empresa { get; set; }
        public string Tercero { get; set; }
        public decimal Valor { get; set; }
        public decimal Base1 { get; set; }
        public decimal Base2 { get; set; }
        public string Modo { get; set; }
        public string Cuenta { get; set; }
        public string Descripcion { get; set; }

    }
}
