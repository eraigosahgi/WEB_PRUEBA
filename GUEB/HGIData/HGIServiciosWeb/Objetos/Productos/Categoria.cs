using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Categoria
    {
        public string IdCategoria { get; set; }
        public string Descripcion { get; set; }
        public string IdCategoriaPadre { get; set; }
        public bool Estado { get; set; }
        public bool Menu { get; set; }


    }
}
