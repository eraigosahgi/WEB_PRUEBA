using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class ActividadCasosDatallada : ActividadCasosBase
    {
        public Actividad Actividad { get; set; }
        public Usuario Atendio { get; set; }
        public Estado EstadoEvento { get; set; }
        public NivelEvento Nivel { get; set; }
        public TipoEvento TipoEvento { get; set; }
        public Transaccion Transaccion { get; set; }
        public Documento Documento { get; set; }
        public Agenda CodigoAgenda { get; set; }
        public AgendaDetallada CodigoAgendaDetallada { get; set; }
    }
}
