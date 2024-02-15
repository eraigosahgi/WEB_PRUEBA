using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.Objetos
{
    public class Recaudos
    {
        public decimal Cantidad { get; set; }
        public string DenominacionCod { get; set; }
        public int DetReg { get; set; }
        public string Documento { get; set; }
        public DateTime Fecha { get; set; }
        public int FormaPagoCod { get; set; }
        public string FormaPagoDes { get; set; }
        public int IdRegCaja { get; set; }
        public string Observaciones { get; set; }
        public int Tipo { get; set; }
        public string Usuario { get; set; }
        public string UsuarioNombre { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorUnitario { get; set; }

    }
}
