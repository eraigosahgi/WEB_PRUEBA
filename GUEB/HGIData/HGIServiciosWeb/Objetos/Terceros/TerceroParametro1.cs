using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class TerceroParametro1
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblTerParametro1">objeto de base de datos</param>
		/// <returns type="objeto_bd">objeto de servicios</returns>
		public TerceroParametro1 Convertir(TblTerParametro1 objeto_bd, string titulo)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TerceroParametro1"));

                TerceroParametro1 retorno = new TerceroParametro1();
                retorno.Codigo = objeto_bd.StrIdParametro;
                retorno.Descripcion = objeto_bd.StrDescripcion;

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
        /// <param name="objeto_ws" type="TerceroParametro1">objeto de servicios</param>
        /// <returns type="objeto_ws">objeto de base de datos</returns>
        public TblTerParametro1 Convertir(TerceroParametro1 objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TerceroParametro1"));

                //objeto_ws.Validar();

                TblTerParametro1 retorno = new TblTerParametro1();
                retorno.StrIdParametro = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
