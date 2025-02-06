using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class LiquidacionDefinitiva
    {
        public string Codigo { get; set; }
        public short Contrato { get; set; }
        public short TipoContrato { get; set; }
        public string TipoCotizante { get; set; }
        public System.DateTime FechaIngreso { get; set; }
        public System.Nullable<System.DateTime> VenceContrato { get; set; }
        public decimal SalarioActual { get; set; }
        public decimal SalarioHora { get; set; }
        public System.Nullable<System.DateTime> FechaRetiro { get; set; }
        public string MotivoRetiro { get; set; }
        public System.Nullable<System.DateTime> LiquidacionUltimaNomina { get; set; }
        public int LiquidacionAuxilioTransporte { get; set; }
        public decimal LiquidacionCesantias { get; set; }
        public decimal LiquidacionInteresesCesantias { get; set; }
        public decimal LiquidacionVacaciones { get; set; }
        public decimal LiquidacionPrima { get; set; }
        public decimal LiquidacionSalariosPorPagar { get; set; }
        public decimal LiquidacionIndemnizacion { get; set; }
        public decimal LiquidacionOtrosPagos { get; set; }
        public decimal LiquidacionDeducciones { get; set; }
        public decimal LiquidacionPago { get; set; }
        public int DiasLaborados { get; set; }
        public short Estado { get; set; }
        public int BaseLiquidacion { get; set; }
        public string StrLiquidacionCesantias { get; set; }
        public string StrLiquidacionInteresesCesantias { get; set; }
        public string StrLiquidacionVacaciones { get; set; }
        public string StrLiquidacionPrima { get; set; }
        public string StrLiquidacionIndemnizacion { get; set; }
        public decimal LiquidacionCesantiasAnoAnterior { get; set; }
        public decimal LiquidacionInteresesCesantiasAnoAnterior { get; set; }
        public string StrLiquidacionCesantiasAnoAnterior { get; set; }
        public string StrLiquidacionInteresesCesantiasAnoAnterior { get; set; }
        public string OtrosPagos { get; set; }
        public string OtrasDeducciones { get; set; }
        public string TipoContratoTexto { get; set; }
        public Error Error { get; set; }
    }
}
