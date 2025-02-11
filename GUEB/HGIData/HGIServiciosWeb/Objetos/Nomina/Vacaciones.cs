using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Vacaciones
    {
        public short Contrato { get; set; }
        public short Periodo { get; set; }
        public short Secuencia { get; set; }
        public System.Nullable<System.DateTime> FechaInicialPeriodo { get; set; }
        public System.Nullable<System.DateTime> FechaFinalPeriodo { get; set; }
        public short DiasCausados { get; set; }
        public short DiasTotalesLiquidados { get; set; }
        public short DiasTotalesPendientes { get; set; }
        public short DiasDisfrutados { get; set; }
        public short DiasCompensados { get; set; }
        public System.Nullable<System.DateTime> FechaInicialDisfrutadas { get; set; }
        public System.Nullable<System.DateTime> FechaFinalDisfrutadas { get; set; }
        public decimal Valor { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblVacaciones">objeto de base de datos</param>
		/// <returns type="Vacaciones">objeto de servicios</returns>
		public Vacaciones Convertir(TblVacaciones objeto_bd, bool objeto_completo = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblVacaciones"));

                Vacaciones retorno = new Vacaciones();

                retorno.Contrato = objeto_bd.IntContrato;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.FechaInicialPeriodo = objeto_bd.DatFechaInicial;
                retorno.FechaFinalPeriodo = objeto_bd.DatFechaFinal;
                retorno.DiasCausados = objeto_bd.IntDiasCausados;
                retorno.DiasTotalesLiquidados = objeto_bd.IntDiasLiquidados;
                retorno.DiasTotalesPendientes = objeto_bd.IntDiasPendientes;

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
        /// <param name="objeto_ws" type="Vacaciones">objeto de servicios</param>
        /// <returns type="TblVacaciones">objeto de base de datos</returns>
        public TblVacaciones Convertir(Vacaciones objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Vacaciones"));

                TblVacaciones retorno = new TblVacaciones();

                retorno.IntContrato = objeto_ws.Contrato;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.DatFechaInicial = objeto_ws.FechaInicialPeriodo;
                retorno.DatFechaFinal = objeto_ws.FechaFinalPeriodo;
                retorno.IntDiasCausados = objeto_ws.DiasCausados;
                retorno.IntDiasLiquidados = objeto_ws.DiasTotalesLiquidados;
                retorno.IntDiasPendientes = objeto_ws.DiasTotalesPendientes;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
