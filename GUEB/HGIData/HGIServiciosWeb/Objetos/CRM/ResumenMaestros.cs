using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ResumenMaestros
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Mail { get; set; }
        public int IdentificadorMestro { get; set; }
        public string DescripcionIdentificador { get; set; }
        public Guid IdSeguridad { get; set; }
    }
}
