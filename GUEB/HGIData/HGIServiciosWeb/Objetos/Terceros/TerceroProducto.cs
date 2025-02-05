using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroProducto
    {
        public string Tercero { get; set; }
        public string CodigoLinea { get; set; }
        public string CodigoGrupo { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoVinculado { get; set; }
        public Decimal Precio { get; set; }
        public int ListaPrecio { get; set; }
        public Decimal Descuento { get; set; }
        public string CodigoMoneda { get; set; }
        public string RefTercero { get; set; }
        public int Orden { get; set; }
        public Error Error { get; set; }

        public TerceroProducto()
        {
        }

    }
}
