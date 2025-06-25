using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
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
        public string TipoContratoTexto
        {
            get
            {
                switch (TipoContrato)
                {
                    case 1: return "Indefinido";
                    case 2: return "Fijo";
                    case 3: return "Terminación/Obra";
                    default: return "";
                }
            }
        }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblEmpleadosContratos">objeto de base de datos</param>
		/// <returns type="LiquidacionDefinitiva">objeto de servicios</returns>
		public LiquidacionDefinitiva Convertir(TblEmpleadosContratos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblEmpleadosContratos", "LiquidacionDefinitiva"));

                LiquidacionDefinitiva retorno = new LiquidacionDefinitiva()
                {
                    BaseLiquidacion = objeto_bd.IntBaseLiquidacion,
                    Codigo = objeto_bd.StrEmpleado,
                    Contrato = objeto_bd.IntContrato,
                    DiasLaborados = objeto_bd.IntdiasLaborados,
                    Estado = objeto_bd.IntEstado,
                    FechaIngreso = objeto_bd.datFecIngreso,
                    FechaRetiro = objeto_bd.DatFecRetiro, // (objeto_bd.DatFecRetiro.HasValue) ? (objeto_bd.DatFecRetiro.Value) : ,
                    LiquidacionAuxilioTransporte = objeto_bd.IntLiqAuxTransporte,
                    LiquidacionCesantias = objeto_bd.IntLiqCesantias,
                    LiquidacionCesantiasAnoAnterior = objeto_bd.IntLiqCesantiasAnt,
                    LiquidacionDeducciones = objeto_bd.IntLiqDeducciones,
                    LiquidacionIndemnizacion = objeto_bd.IntLiqIndemnizacion,
                    LiquidacionInteresesCesantias = objeto_bd.IntLiqIntCesantias,
                    LiquidacionInteresesCesantiasAnoAnterior = objeto_bd.IntLiqIntCesantiasAnt,
                    LiquidacionOtrosPagos = objeto_bd.IntLiqOtrosPagos,
                    LiquidacionPago = objeto_bd.IntLiqPago,
                    LiquidacionPrima = objeto_bd.IntLiqPrima,
                    LiquidacionSalariosPorPagar = objeto_bd.IntLiqSalariosXPagar,
                    LiquidacionUltimaNomina = objeto_bd.DatLiqUltimaNomina,
                    LiquidacionVacaciones = objeto_bd.IntLiqVacaciones,
                    MotivoRetiro = objeto_bd.StrMotivoRetiro,
                    OtrasDeducciones = objeto_bd.StrDeducciones,
                    OtrosPagos = objeto_bd.StrOtrosPagos,
                    SalarioActual = objeto_bd.IntSalarioActual,
                    SalarioHora = objeto_bd.IntSalarioHora,
                    StrLiquidacionCesantias = objeto_bd.StrLiqCesantias,
                    StrLiquidacionCesantiasAnoAnterior = objeto_bd.StrLiqCesantiasAnt,
                    StrLiquidacionIndemnizacion = objeto_bd.StrLiqIndemnizacion,
                    StrLiquidacionInteresesCesantias = objeto_bd.StrLiqIntCesantias,
                    StrLiquidacionInteresesCesantiasAnoAnterior = objeto_bd.StrLiqIntCesantiasAnt,
                    StrLiquidacionPrima = objeto_bd.StrLiqPrima,
                    StrLiquidacionVacaciones = objeto_bd.StrLiqVacaciones,
                    TipoContrato = objeto_bd.IntTipoContrato,
                    TipoCotizante = objeto_bd.StrTipoCotizante,
                    VenceContrato = objeto_bd.DatVenceContrato
                };

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a un objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="LiquidacionDefinitiva">objeto de servicio</param>
        /// <returns type="TblEmpleadosContratos">objeto de base de datos</returns>
        public TblEmpleadosContratos Convertir(LiquidacionDefinitiva objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "LiquidacionDefinitiva", "LiquidacionDefinitiva"));

                TblEmpleadosContratos retorno = new TblEmpleadosContratos();

                objeto_ws.BaseLiquidacion = retorno.IntBaseLiquidacion;
                objeto_ws.Codigo = retorno.StrEmpleado;
                objeto_ws.Contrato = retorno.IntContrato;
                objeto_ws.DiasLaborados = retorno.IntdiasLaborados;
                objeto_ws.Estado = retorno.IntEstado;
                objeto_ws.FechaIngreso = retorno.datFecIngreso;
                objeto_ws.FechaRetiro = retorno.DatFecRetiro;
                objeto_ws.LiquidacionAuxilioTransporte = retorno.IntLiqAuxTransporte;
                objeto_ws.LiquidacionCesantias = retorno.IntLiqCesantias;
                objeto_ws.LiquidacionCesantiasAnoAnterior = retorno.IntLiqCesantiasAnt;
                objeto_ws.LiquidacionDeducciones = retorno.IntLiqDeducciones;
                objeto_ws.LiquidacionIndemnizacion = retorno.IntLiqIndemnizacion;
                objeto_ws.LiquidacionInteresesCesantias = retorno.IntLiqIntCesantias;
                objeto_ws.LiquidacionInteresesCesantiasAnoAnterior = retorno.IntLiqIntCesantiasAnt;
                objeto_ws.LiquidacionOtrosPagos = retorno.IntLiqOtrosPagos;
                objeto_ws.LiquidacionPago = retorno.IntLiqPago;
                objeto_ws.LiquidacionPrima = retorno.IntLiqPrima;
                objeto_ws.LiquidacionSalariosPorPagar = retorno.IntLiqSalariosXPagar;
                objeto_ws.LiquidacionUltimaNomina = retorno.DatLiqUltimaNomina;
                objeto_ws.LiquidacionVacaciones = retorno.IntLiqVacaciones;
                objeto_ws.MotivoRetiro = retorno.StrMotivoRetiro;
                objeto_ws.OtrasDeducciones = retorno.StrDeducciones;
                objeto_ws.OtrosPagos = retorno.StrOtrosPagos;
                objeto_ws.SalarioActual = retorno.IntSalarioActual;
                objeto_ws.SalarioHora = retorno.IntSalarioHora;
                objeto_ws.StrLiquidacionCesantias = retorno.StrLiqCesantias;
                objeto_ws.StrLiquidacionCesantiasAnoAnterior = retorno.StrLiqCesantiasAnt;
                objeto_ws.StrLiquidacionIndemnizacion = retorno.StrLiqIndemnizacion;
                objeto_ws.StrLiquidacionInteresesCesantias = retorno.StrLiqIntCesantias;
                objeto_ws.StrLiquidacionInteresesCesantiasAnoAnterior = retorno.StrLiqIntCesantiasAnt;
                objeto_ws.StrLiquidacionPrima = retorno.StrLiqPrima;
                objeto_ws.StrLiquidacionVacaciones = retorno.StrLiqVacaciones;
                objeto_ws.TipoContrato = retorno.IntTipoContrato;
                objeto_ws.TipoCotizante = retorno.StrTipoCotizante;
                objeto_ws.VenceContrato = retorno.DatVenceContrato;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
