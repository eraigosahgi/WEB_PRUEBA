using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Concepto
    {
        public string IdConcepto { get; set; }
        public string Descripcion { get; set; }
        public decimal Recargo { get; set; }
        public short TipoConcepto { get; set; }
        public short FormaLiquida { get; set; }
        public int ValorBase { get; set; }
        public decimal Valor { get; set; }
        public string TipoConceptoTexto { get; set; }
        public string FormaLiquidaTexto { get; set; }
        public Error Error { get; set; }

    }
}
