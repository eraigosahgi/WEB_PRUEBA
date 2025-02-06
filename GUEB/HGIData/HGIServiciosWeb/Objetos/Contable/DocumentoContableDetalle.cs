using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoContableDetalle
    {
        public short Empresa { get; set; }
        public string IdComprobante { get; set; }
        public int Documento { get; set; }
        public int Id { get; set; }
        public string CuentaPCGA { get; set; }
        public string CuentaNIIF { get; set; }
        public string Referencia { get; set; }
        public string Tercero { get; set; }
        public string Tercero2 { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string Activo { get; set; }
        public System.Nullable<System.DateTime> Fecha { get; set; }
        public string Detalle { get; set; }
        public System.Nullable<decimal> SaldoAnterior { get; set; }
        public decimal Debito { get; set; }
        public decimal Credito { get; set; }
        public decimal Base { get; set; }
        public decimal Base2 { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }

    }
}
