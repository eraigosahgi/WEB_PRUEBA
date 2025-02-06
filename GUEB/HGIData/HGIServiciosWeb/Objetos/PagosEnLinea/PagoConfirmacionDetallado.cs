using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PagoConfirmacionDetallado
    {
        public Tercero ClientePago { get; set; }
        public DocumentoPagos ReciboCaja { get; set; }
        public PagoElectronicoConfirmacion EncabezadoPago { get; set; }
        public DocumentoDetallePago DocumentoPago { get; set; }
    }
}
