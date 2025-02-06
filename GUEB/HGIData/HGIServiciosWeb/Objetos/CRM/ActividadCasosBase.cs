using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadCasosBase
    {

        public short Empresa { get; set; }
        public int Evento { get; set; }
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? FechaFinal { get; set; }
        public string Detalle { get; set; }
        public string TransaccionDocumento { get; set; }
        public int DocumentoCaso { get; set; }
        public int IdCita { get; set; }
        public Guid IdSeguridad { get; set; }
    }
}
