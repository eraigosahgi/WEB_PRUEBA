using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadCasos
    {
       
            public string Actividad { get; set; }
            public string Atendio { get; set; }
            public string EstadoEvento { get; set; }
            public short Nivel { get; set; }
            public string TipoEvento { get; set; }
            public Error Error { get; set; }
            public string Transaccion { get; set; }
            public int Documento { get; set; }
        

    }
}
