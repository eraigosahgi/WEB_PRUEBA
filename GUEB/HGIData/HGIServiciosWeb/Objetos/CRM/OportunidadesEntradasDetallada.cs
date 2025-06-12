using HGIData.HGIServiciosWeb.Objetos.CRM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class OportunidadesEntradasDetallada : OportunidadesEntradasBase
    {
        public OportunidadesEdades Edad { get; set; }
        public LineasReferencia ReferenciaLinea { get; set; }
        public MarcaReferencia ReferenciaMarca { get; set; }
        public OportunidadesPresupuesto PresupuestoOportunidad { get; set; }
        public Vendedor Vendedor { get; set; }
        public Fuente Fuente { get; set; }
        public OportunidadesDetallada Oportunidad { get; set; }
        public Tercero Tercero { get; set; }
        public string ArticuloParaDescripcion { get; set; }
        public string SexoDescripcion { get; set; }
    }
}
