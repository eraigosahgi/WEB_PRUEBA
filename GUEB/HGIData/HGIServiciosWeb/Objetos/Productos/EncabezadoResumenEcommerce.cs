using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
     public class EncabezadoResumenEcommerce
    {
        public int CantidadProductos { get; set; }
        public List<Categoria> CategoriasProductos { get; set; }
        public List<Parametro1Producto> Parametros1Productos { get; set; }
    }
}
