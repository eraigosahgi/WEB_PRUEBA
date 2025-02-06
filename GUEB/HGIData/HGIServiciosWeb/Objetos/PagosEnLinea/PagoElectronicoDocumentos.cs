using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PagoElectronicoDocumentos
    {
        public System.Guid IdRegistro { get; set; }
        public short Empresa { get; set; }
        public int Documento { get; set; }
        public string Transaccion { get; set; }
        public decimal ValorPago { get; set; }
        public string IdBanco { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

    }
}
