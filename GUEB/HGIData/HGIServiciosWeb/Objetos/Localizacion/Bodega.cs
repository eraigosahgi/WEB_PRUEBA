using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Bodega
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Responsable { get; set; }
        public string Tercero { get; set; }
        public System.Nullable<int> Estado { get; set; }
        public System.Nullable<int> ListaPrecio { get; set; }

    }
}
