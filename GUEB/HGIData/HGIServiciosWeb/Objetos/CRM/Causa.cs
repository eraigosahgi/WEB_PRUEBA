using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Causa
    {
        public string CodigoCausa { get; set; }
        public string Descripcion { get; set; }
        public int Tipo { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }
    }
}
