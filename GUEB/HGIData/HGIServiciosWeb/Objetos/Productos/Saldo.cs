using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Saldo
    {
        public short CodigoEmpresa { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoBodega { get; set; }
        public string Lote { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Costo { get; set; }
        public int Anyo { get; set; }
        public int Periodo { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public string SKU { get; set; }
        public string EAN { get; set; }
        public string TallaDescripcion { get; set; }
        public string ColorDescripcion { get; set; }
        public DateTime VencimientoLote { get; set; }

    }
}
