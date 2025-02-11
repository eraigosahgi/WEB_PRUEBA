using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class VacacionesDetalle
    {
        public string CodigoEmpleado { get; set; }
        public short Contrato { get; set; }
        public short Periodo { get; set; }
        public int Secuencia { get; set; }
        public System.Nullable<System.DateTime> FechaInicialDisfrutadas { get; set; }
        public System.Nullable<System.DateTime> FechaFinalDisfrutadas { get; set; }
        public System.Nullable<System.DateTime> FechaRegreso { get; set; }
        public short DiasDisfrutados { get; set; }
        public short DiasCompensados { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorActual { get; set; }
        public decimal ValorAnterior { get; set; }
        public decimal ValorDisfrutados { get; set; }
        public decimal ValorCompensados { get; set; }
        public decimal ValorPrimaVacaciones { get; set; }
        public decimal ValorPeriodoDisfrutado1 { get; set; }
        public decimal ValorPeriodoDisfrutado2 { get; set; }
        public decimal ValorPeriodoDisfrutado3 { get; set; }
        public decimal ValorPeriodoCompensado1 { get; set; }
        public decimal ValorPeriodoCompensado2 { get; set; }
        public decimal ValorPeriodoCompensado3 { get; set; }
        public decimal Base { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblVacacionesDet">objeto de base de datos</param>
		/// <returns type="VacacionesDetalle">objeto de servicios</returns>
		public VacacionesDetalle Convertir(TblVacacionesDet objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblVacacionesDet"));

                VacacionesDetalle retorno = new VacacionesDetalle();

                retorno.CodigoEmpleado = objeto_bd.StrEmpleado;
                retorno.Contrato = objeto_bd.IntContrato;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.Secuencia = objeto_bd.IntSecuencia;
                retorno.FechaInicialDisfrutadas = objeto_bd.DatFechaInicialD;
                retorno.FechaFinalDisfrutadas = objeto_bd.DatFechaFinalD;
                retorno.FechaRegreso = objeto_bd.DatFechaRegreso;
                retorno.DiasDisfrutados = objeto_bd.IntDiasDisfrutados;
                retorno.DiasCompensados = objeto_bd.IntDiasCompensados;
                retorno.Valor = objeto_bd.IntValor;
                retorno.ValorActual = objeto_bd.IntValorAct;
                retorno.ValorAnterior = objeto_bd.IntValorAnt;
                retorno.ValorDisfrutados = objeto_bd.IntValorDis;
                retorno.ValorCompensados = objeto_bd.IntValorCom;
                retorno.ValorPrimaVacaciones = objeto_bd.IntValorPV;
                retorno.ValorPeriodoDisfrutado1 = objeto_bd.IntValorP1;
                retorno.ValorPeriodoDisfrutado2 = objeto_bd.IntValorP2;
                retorno.ValorPeriodoDisfrutado3 = objeto_bd.IntValorP3;
                retorno.ValorPeriodoCompensado1 = objeto_bd.IntValorPC1;
                retorno.ValorPeriodoCompensado2 = objeto_bd.IntValorPC2;
                retorno.ValorPeriodoCompensado3 = objeto_bd.IntValorPC3;
                retorno.Base = objeto_bd.IntBase;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="VacacionesDetalle">objeto de servicios</param>
        /// <returns type="TblVacacionesDet">objeto de base de datos</returns>
        public TblVacacionesDet Convertir(VacacionesDetalle objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "VacacionesDetalle"));

                TblVacacionesDet retorno = new TblVacacionesDet();

                retorno.StrEmpleado = objeto_ws.CodigoEmpleado;
                retorno.IntContrato = objeto_ws.Contrato;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.IntSecuencia = objeto_ws.Secuencia;
                retorno.DatFechaInicialD = objeto_ws.FechaInicialDisfrutadas;
                retorno.DatFechaFinalD = objeto_ws.FechaFinalDisfrutadas;
                retorno.DatFechaRegreso = objeto_ws.FechaRegreso;
                retorno.IntDiasDisfrutados = objeto_ws.DiasDisfrutados;
                retorno.IntDiasCompensados = objeto_ws.DiasCompensados;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntValorAct = objeto_ws.ValorActual;
                retorno.IntValorAnt = objeto_ws.ValorAnterior;
                retorno.IntValorDis = objeto_ws.ValorDisfrutados;
                retorno.IntValorCom = objeto_ws.ValorCompensados;
                retorno.IntValorPV = objeto_ws.ValorPrimaVacaciones;
                retorno.IntValorP1 = objeto_ws.ValorPeriodoDisfrutado1;
                retorno.IntValorP2 = objeto_ws.ValorPeriodoDisfrutado2;
                retorno.IntValorP3 = objeto_ws.ValorPeriodoDisfrutado3;
                retorno.IntValorPC1 = objeto_ws.ValorPeriodoCompensado1;
                retorno.IntValorPC2 = objeto_ws.ValorPeriodoCompensado2;
                retorno.IntValorPC3 = objeto_ws.ValorPeriodoCompensado3;
                retorno.IntBase = objeto_ws.Base;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
