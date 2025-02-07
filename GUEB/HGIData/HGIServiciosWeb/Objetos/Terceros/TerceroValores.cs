using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroValores
    {
        public int EdadMesMayor { get; set; }
        public int EdadAnoMayor { get; set; }
        public int DiaMayor { get; set; }
        public double CarteraMorosa { get; set; }
        public int NumeroFacturas { get; set; }
        public int NumeroProductos { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int DiasAntiguedad { get; set; }
        public double CupoAsignado { get; set; }
        public double CupoDisponible { get; set; }
        public decimal ValorTotalCartera { get; set; }
        public decimal ValorTotalCompras { get; set; }
        public decimal ValorTotalPagos { get; set; }
        public decimal ValorTotalDevoluciones { get; set; }
        public double FrecuenciaCompra { get; set; }
        public Nullable<DateTime> FechaUltimaCompra { get; set; }
        public int DiasUltimaCompra { get; set; }
        public decimal ValorCompraMaxima { get; set; }
        public decimal ValorCompraNeta { get; set; }
        public int NumeroCompras { get; set; }
        public decimal NumeroDevoluciones { get; set; }
        public decimal PromedioPorcentajeDescuento { get; set; }
        public string NumeroIdentificacion { get; set; }
        public int PuntosDisponibles { get; set; }
        public int PuntosRedimidos { get; set; }
        public int PuntosVencidos { get; set; }
        public int CantidadCasos { get; set; }


    }
}
