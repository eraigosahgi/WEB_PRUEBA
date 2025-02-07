using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Permiso
    {
        public string Aplicacion { get; set; }
        public string Opcion { get; set; }
        public bool Activado { get; set; }
        public bool Editar { get; set; }
        public bool Ingresar { get; set; }
        public bool Eliminar { get; set; }
        public bool Anular { get; set; }
        public bool Imprimir { get; set; }
        public bool Gestion { get; set; }

    }
}
