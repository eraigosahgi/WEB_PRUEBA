using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Contrato
    {
        public string Empleado { get; set; }
        public short ContratoEmpleado { get; set; }
        public short TipoContrato { get; set; }
        public string TipoCotizante { get; set; }
        public DateTime FechaIngreso { get; set; }
        public System.Nullable<System.DateTime> VenceContrato { get; set; }
        public decimal SalarioActual { get; set; }
        public System.Nullable<System.DateTime> FechaRetiro { get; set; }
        public string MotivoRetiro { get; set; }
        public short Estado { get; set; }
        public string TipoContratoTexto { get; set; }

    }
}
