using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class ReferenciaBase
    {
        public string CodigoReferencia { get; set; }
        public string Descripcion { get; set; }
        public string Modelo { get; set; }
        public string Serie { get; set; }
        public string Motor { get; set; }
        public string Chasis { get; set; }
        public string Capacidad { get; set; }
        public string Mastil { get; set; }
        public System.Nullable<System.DateTime> Fecha { get; set; }
        public string TipoCombustible { get; set; }
        public int Control { get; set; }
        public int ControlActual { get; set; }
        public System.Nullable<System.DateTime> Fecha1 { get; set; }
        public System.Nullable<System.DateTime> Fecha2 { get; set; }
        public System.Nullable<System.DateTime> Fecha3 { get; set; }
        public System.Nullable<System.DateTime> Fecha4 { get; set; }
    }
}
