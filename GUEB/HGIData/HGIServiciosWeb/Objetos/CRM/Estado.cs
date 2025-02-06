using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Estado
    {
        public string CodigoEstado { get; set; }
        public string Descripcion { get; set; }
        public short Habilitado { get; set; }
        public short Visibilidad { get; set; }
        public short Editar { get; set; }
    }
}
