using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Recaudo
    {
        public short CodigoEmpresa { get; set; }
        public short Anyo { get; set; }
        public short Periodo { get; set; }
        public string TransaccionDocumento { get; set; }
        public int NumeroDocumento { get; set; }
        public string CodigoTercero { get; set; }
        public string CodigoLocal { get; set; }
        public string DescripcionLocal { get; set; }
        public string Cuota { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Edad { get; set; }
        public decimal ValorDetallePago { get; set; }
        public decimal InteresDocumento { get; set; }
        public string NombreTercero { get; set; }
        public string CodigoVendedor { get; set; }
        public string Vendedor { get; set; }
        public DateTime FechaPago { get; set; }
        public string TransaccionPago { get; set; }
        public int NumeroPago { get; set; }
        public string Detalle { get; set; }
        public string Concepto { get; set; }
        public string DescripcionConcepto { get; set; }
        public string CodigoClase { get; set; }
        public string DescripcionClase { get; set; }
    }
}
