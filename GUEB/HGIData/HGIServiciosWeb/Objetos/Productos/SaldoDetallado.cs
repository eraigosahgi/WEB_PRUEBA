using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class SaldoDetallado : Saldo
    {
        public string NombreProducto { get; set; }
        public string NombreBodega { get; set; }
        public System.Nullable<decimal> CostoTotal { get; set; }
        public string CodigoUbicacion { get; set; }
        public string NombreUbicacion { get; set; }
        public System.Nullable<DateTime> FechaVencimiento { get; set; }
        public System.Nullable<DateTime> FechaProducto { get; set; }
        public string CodigoProveedor { get; set; }
        public string NombreProveedor { get; set; }
        public string RegistroInvima { get; set; }
        public string CodigoLinea { get; set; }
        public string NombreLinea { get; set; }
        public decimal DtoMaximoLinea { get; set; }
        public decimal PrecioProducto { get; set; }

    }
}
