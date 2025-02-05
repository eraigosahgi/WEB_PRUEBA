using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PagoForma
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public int Registro { get; set; }
        public short FormaPago { get; set; }
        public string Banco { get; set; }
        public string DocumentoReferencia { get; set; }
        public decimal Valor { get; set; }
        public int Naturaleza { get; set; }
        public Error Error { get; set; }
        public string DescripcionFormaPago { get; set; }
        public System.Guid IdSeguridad { get; set; }

    }
}
