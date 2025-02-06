using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public  class TiposClasificacionAnalisis
    {
        public int IdTipoClasificacion { get; set; }
        public int TipoAnalisis { get; set; }
        public decimal ValorIgual { get; set; }
        public decimal ValorDesde { get; set; }
        public decimal ValorHasta { get; set; }
        public decimal Calificacion { get; set; }

    }
}
