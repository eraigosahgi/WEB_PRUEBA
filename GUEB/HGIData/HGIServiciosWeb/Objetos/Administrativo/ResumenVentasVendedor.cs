using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ResumenVentasVendedor
    {
        public string CodigoVendedor { get; set; }
        public string NombreVendedor { get; set; }
        public int CantidadDocumentos { get; set; }
        public decimal SubtotalVentasAcumuladas { get; set; }
        public decimal DescuentoVentasAcumuladas { get; set; }
        public decimal IvaVentasAcumuladas { get; set; }
        public decimal TotalVentasAcumuladas { get; set; }
    }
}
