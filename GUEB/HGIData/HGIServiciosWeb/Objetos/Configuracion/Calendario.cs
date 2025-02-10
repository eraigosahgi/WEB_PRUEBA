using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Calendario
    {
        public int CodigoEmpresa { get; set; }
        public short Anyo { get; set; }
        public short Periodo { get; set; }
        public short Aplicativo { get; set; }
        public short PeriodoCerrado { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto_datos">objeto de base de datos</param>
		/// <returns type="Calendario">objeto de servicios</returns>
		public Calendario Convertir(TblCalendarioEstado objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblCalendarioEstado"));

                Calendario retorno = new Calendario();
                retorno.CodigoEmpresa = objeto_bd.IntEmpresa;
                retorno.Anyo = objeto_bd.IntAno;
                retorno.Periodo = objeto_bd.IntPeriodo;
                retorno.Aplicativo = objeto_bd.IntAplicativo;
                retorno.PeriodoCerrado = (objeto_bd.IntCerrado.HasValue) ? (objeto_bd.IntCerrado.Value) : (short)0;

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
        /// <param name="_objeto">objeto de servicios</param>
        /// <returns type="TblCalendarioEstado">objeto de base de datos</returns>
        public TblCalendarioEstado Convertir(Calendario objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Calendario"));

                //objeto_ws.Validar();

                TblCalendarioEstado retorno = new TblCalendarioEstado();
                retorno.IntEmpresa = objeto_ws.CodigoEmpresa;
                retorno.IntAno = objeto_ws.Anyo;
                retorno.IntPeriodo = objeto_ws.Periodo;
                retorno.IntAplicativo = objeto_ws.Aplicativo;
                retorno.IntCerrado = objeto_ws.PeriodoCerrado;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
