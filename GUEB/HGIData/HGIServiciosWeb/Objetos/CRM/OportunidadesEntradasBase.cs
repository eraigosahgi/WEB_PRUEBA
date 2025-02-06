using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class OportunidadesEntradasBase
    {
        public int Codigo { get; set; }
        public int Sexo { get; set; }
        public Nullable<int> ArticuloPara { get; set; }
        public DateTime Fecha { get; set; }
    }
}
