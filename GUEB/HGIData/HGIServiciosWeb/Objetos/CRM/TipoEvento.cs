using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class TipoEvento
    {
        public string CodigoTipoEvento { get; set; }
        public string Descripcion { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }
        public List<ActividadesTipoEvento> Actividades { get; set; }
    }
}
