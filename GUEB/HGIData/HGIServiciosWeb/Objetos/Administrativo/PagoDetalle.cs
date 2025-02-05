using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public  class PagoDetalle
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public int Registro { get; set; }
        public string TransaccionCartera { get; set; }
        public int DocumentoCartera { get; set; }
        public string Cuota { get; set; }
        public string Concepto { get; set; }
        public string Grupo { get; set; }
        public string TipoCartera { get; set; }
        public decimal Pago { get; set; }
        public string DocumentoReferencia { get; set; }
        public string Tercero { get; set; }
        public string Tercero2 { get; set; }
        public int Naturaleza { get; set; }
        public string CuentaNIIF { get; set; }
        public string CuentaPCGA { get; set; }
        public decimal Base { get; set; }
        public decimal Base2 { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string Detalle { get; set; }
        public Error Error { get; set; }
        public bool Autocompletar { get; set; }
        public string DescripcionConceptoPago { get; set; }
        public string Local { get; set; }
        public System.Guid IdSeguridad { get; set; }
    }
}
