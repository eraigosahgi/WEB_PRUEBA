using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Llamada
    {
        public DateTime FechaLlamada { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string ContextoDestino { get; set; }
        public string Canal { get; set; }
        public int Duracion { get; set; }
        public string Disposicion { get; set; }
        public string Identificador { get; set; }
    }
}
