using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroContacto
    {
        public string Celular { get; set; }
        public Nullable<DateTime> FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string IdContacto { get; set; }
        public string IdTercero { get; set; }
        public string ParentescoCodigo { get; set; }
        public string ParentescoDescripcion { get; set; }

    }
}
