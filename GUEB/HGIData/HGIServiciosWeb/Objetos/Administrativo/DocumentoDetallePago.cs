using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoDetallePago
    {
        public int IdDocumentoPago { get; set; }
        public short CodigoEmpresa { get; set; }
        public string CodigoTransaccion { get; set; }
        public int NumeroDocumento { get; set; }
        public short CodigoFormaPago { get; set; }
        public string DescripcionFormaPago { get; set; }
        public string CodigoBanco { get; set; }
        public string DescripcionBanco { get; set; }
        public string DocumentoReferencia { get; set; }
        public string CodigoTransaccionReferencia { get; set; }
        public int Puntos { get; set; }
        public decimal Valor { get; set; }
        public Error Error { get; set; }
        public System.Guid IdSeguridad { get; set; }
    }
}
