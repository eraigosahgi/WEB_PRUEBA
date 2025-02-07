using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AplicativosBase
    {
        public int CodigoAplicativo { get; set; }
        public int Empresa { get; set; }
        public string Codigo { get; set; }
        public int NumeroCompanias { get; set; }
        public int NumeroEmpresas { get; set; }
        public int NumeroEstaciones { get; set; }
        public int NumeroAccesos { get; set; }
        public System.Nullable<System.DateTime> FechaRegistro { get; set; }
        public System.Nullable<System.DateTime> FechaRetiro { get; set; }
        public int Sesion { get; set; }
        public int Tipo { get; set; }
        public int Estado { get; set; }
        public string Ip { get; set; }
        public string Serial { get; set; }

    }
}
