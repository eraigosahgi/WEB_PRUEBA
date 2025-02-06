using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Casos
    {
        public string CodigoTercero { get; set; }
        public string UsuarioRecibio { get; set; }
        public string UsuarioAtendio { get; set; }
        public string CodigoReferencia { get; set; }
        public string CodigoDiagnostico { get; set; }
        public string TipoEventoInicial { get; set; }
        public string UsuarioCerro { get; set; }
        public string CodigoCausa { get; set; }
        public string CodigoArea { get; set; }
        public string TipoEvento { get; set; }
        public short CodigoNivel { get; set; }
        public string CodigoEstado { get; set; }
        public string CodigoVersion { get; set; }
        public List<ActividadCasos> DetalleCaso { get; set; }
        public string Oportunidad { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public string DescripcionEstado { get; set; }
        public string DescripcionTipoEvento { get; set; }
    }
}
