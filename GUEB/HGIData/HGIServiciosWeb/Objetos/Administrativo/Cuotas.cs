using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Cuotas
    {
       
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public short Cuota { get; set; }
        public DateTime FechaVence { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Valor { get; set; }
        public decimal Interes { get; set; }
        public decimal Capital { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

    }
}
