using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Estaciones
    {
        public string Nombre { get; set; }
        public string PIN { get; set; }
        public DateTime Fecha { get; set; }
        public int Estado { get; set; }

        /// <summary>
		/// Convierte un objeto de servicios a objeto de base de datos
		/// </summary>
		/// <param name="objeto_bd">objeto de servicios</param>
		/// <returns>objeto de base de datos</returns>
		public Estaciones Convertir(TblEstacionesLic objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblEstaciones"));

                Estaciones retorno = new Estaciones();

                retorno.Estado = (objeto_bd.IntEstado.HasValue) ? objeto_bd.IntEstado.Value : 0;
                retorno.Fecha = objeto_bd.DatFecha.Value;
                retorno.Nombre = objeto_bd.StrNombre;
                retorno.PIN = objeto_bd.StrPIN;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="objeto_ws" type="AreaBD">objeto de servicios</param>
        /// <returns type="TblEventos">objeto de base de datos</returns>
        public TblEstacionesLic Convertir(Estaciones objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Estaciones"));

                TblEstacionesLic retorno = new TblEstacionesLic();

                retorno.IntEstado = objeto_ws.Estado;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.StrNombre = objeto_ws.Nombre;
                retorno.StrPIN = objeto_ws.PIN;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
