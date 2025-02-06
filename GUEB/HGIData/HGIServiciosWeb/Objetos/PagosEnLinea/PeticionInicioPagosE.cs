using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PeticionInicioPagosE
    {
        public string CodigoCompania { get; set; }
        public int CodigoEmpresa { get; set; }
        public string CodigoBanco { get; set; }
        public string CodigoTercero { get; set; }
        public string RutaProdencia { get; set; }
        public string RutaServicios { get; set; }
        public List<PagoElectronicoDocumentos> DetallePago { get; set; }

    }
}
