using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CasosDetallada : CasosBase
    {
        public Tercero CodigoTercero { get; set; }
        public Usuario UsuarioRecibio { get; set; }
        public Usuario UsuarioAtendio { get; set; }
        public Referencia CodigoReferencia { get; set; }
        public TipoEvento CodigoTipoEventoInicial { get; set; }
        public Usuario UsuarioCerro { get; set; }
        public Causa CodigoCausa { get; set; }
        public Area CodigoArea { get; set; }
        public TipoEvento CodigoTipoEvento { get; set; }
        public NivelEvento CodigoNivel { get; set; }
        public Estado CodigoEstado { get; set; }
        public Versiones CodigoVersion { get; set; }
        public Diagnostico CodigoDiagnostico { get; set; }
        public List<ActividadCasosDatallada> ListaCasosDetalla { get; set; }
        public Oportunidades CodigoOportunidad { get; set; }

    }
}
