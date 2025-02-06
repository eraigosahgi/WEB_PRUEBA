using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class MaximoMinimo
    {
        public string Producto { get; set; }
        public string Bodega { get; set; }
        public decimal Maximo { get; set; }
        public decimal Minimo { get; set; }
        public string Ubicacion { get; set; }
        public Error Error { get; set; }

    }
}
