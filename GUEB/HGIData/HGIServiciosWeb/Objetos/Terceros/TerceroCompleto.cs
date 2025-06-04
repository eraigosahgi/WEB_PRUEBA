using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Terceros
{
    public class TerceroCompleto : Tercero
    {
        public Nullable<DateTime> FechaNac { get; set; }
        public string telefonoContacto { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string IdContacto { get; set; }
        public List<TerceroContacto> Contactos { get; set; }

        //Los convertir están en Ctrl_Terceros
    }
}
