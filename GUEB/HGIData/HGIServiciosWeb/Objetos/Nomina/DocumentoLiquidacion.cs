using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoLiquidacion
    {
        public short Empresa { get; set; }
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public string CodigoEmpleado { get; set; }
        public int Contrato { get; set; }
        public decimal ValorDevengado { get; set; }
        public decimal ValorDeduccion { get; set; }
        public decimal ValorNeto { get; set; }
        public Empleado Empleado { get; set; }
        public List<Liquidacion> Liquidacion { get; set; }

    }
}
