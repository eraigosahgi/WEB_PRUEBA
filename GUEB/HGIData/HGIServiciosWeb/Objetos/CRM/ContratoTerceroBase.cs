using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ContratoTerceroBase
    {
        public int Empresa { get; set; }
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }
        public int Documento { get; set; }
        public string Comentario { get; set; }
        public int Cantidad { get; set; }
        public decimal Porcentaje { get; set; }
        public bool Renovacion { get; set; }
    }
}
