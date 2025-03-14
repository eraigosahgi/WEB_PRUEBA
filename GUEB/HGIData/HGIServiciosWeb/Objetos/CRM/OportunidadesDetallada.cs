using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class OportunidadesDetallada : Oportunidades
    {
        public List<AgendaDetallada> Agenda { get; set; }
        public Competidores ProveedorActualOportunidad { get; set; }
        public Competidores CompetidorActualOportunidad { get; set; }
        public Usuario UsuarioOportunidad { get; set; }
        public Estado Estado { get; set; }
        public TerceroCargo CargoTercero { get; set; }
        public Vendedor VendedorOportunidad { get; set; }
        public Fuente Fuente { get; set; }
        public Resultado ResultadoOportunidad { get; set; }
        public Causa Causa { get; set; }
        public TerceroParametro1 Parametro1Oportunidad { get; set; }
        public TerceroParametro2 Parametro2Oportunidad { get; set; }
        public Tercero Tercero { get; set; }
    }
}
