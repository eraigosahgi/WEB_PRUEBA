using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class AgendaDetallada : AgendaBase
    {
        public Area Area { get; set; }
        public Tercero Tercero { get; set; }
        public Usuario Usuario { get; set; }
        public Usuario UsuarioCreacion { get; set; }
        public Oportunidades Oportunidad { get; set; }
        public Actividad Actividad { get; set; }
        public AreaClasificacion Clasificacion { get; set; }
        public AreaEstados Estado { get; set; }
    }
}
