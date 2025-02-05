using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Oportunidades
    {
        public string Cargo { get; set; }
        public string Usuario { get; set; }
        public string ProveedorActual { get; set; }
        public string CodigoFuente { get; set; }
        public string CodigoVendedor { get; set; }
        public string Parametro1 { get; set; }
        public string Parametro2 { get; set; }
        public string ProveedorCompetidor { get; set; }
        public string CodigoEstado { get; set; }
        public string CodigoCausa { get; set; }
        public string Resultado { get; set; }
        public List<Agenda> Actividades { get; set; }
        public string CodigoTercero { get; set; }
    }
}
