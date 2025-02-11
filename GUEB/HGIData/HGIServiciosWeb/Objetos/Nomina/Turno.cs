using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Turno
    {
        public int IdTurnos { get; set; }
        public string Descripcion { get; set; }
        public string HoraI { get; set; }
        public string HoraF { get; set; }
        public System.Nullable<decimal> HorasBase { get; set; }
        public System.Nullable<short> TrabajaFestivos { get; set; }
        public System.Nullable<short> CompensaFestivos { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_objeto" type="TblTurnos">objeto de base de datos</param>
		/// <returns type="turno">objeto de servicios</returns>
		public Turno Convertir(TblTurnos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblTurnos", "Turno"));

                Turno retorno = new Turno();
                retorno.IdTurnos = objeto_bd.IntIdTurno;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.HoraI = objeto_bd.IntHoraI;
                retorno.HoraF = objeto_bd.IntHoraF;
                retorno.HorasBase = objeto_bd.IntHorasBase;
                retorno.TrabajaFestivos = objeto_bd.IntTrabajaFestivos;
                retorno.CompensaFestivos = objeto_bd.IntCompensaFestivos;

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
        /// <param name="objeto_ws" type="Turno">objeto de servicios</param>
        /// <returns type="TblTurnos">objeto de base de datos</returns>
        public TblTurnos Convertir(Turno objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Turno", "Turno"));

                //objeto_ws.Validar();

                TblTurnos retorno = new TblTurnos();
                retorno.IntIdTurno = objeto_ws.IdTurnos;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntHoraI = objeto_ws.HoraI;
                retorno.IntHoraF = objeto_ws.HoraF;
                retorno.IntHorasBase = objeto_ws.HorasBase;
                retorno.IntTrabajaFestivos = objeto_ws.TrabajaFestivos;
                retorno.IntCompensaFestivos = objeto_ws.CompensaFestivos;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
