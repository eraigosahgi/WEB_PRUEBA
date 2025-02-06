using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoCategoria
    {
        public string CodigoProducto { get; set; }
        public string CodigoCategoria { get; set; }
        public System.Nullable<bool> Estado { get; set; }
        public Error Error { get; set; }
    }
}
