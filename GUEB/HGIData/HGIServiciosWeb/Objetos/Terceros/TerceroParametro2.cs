using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class TerceroParametro2
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblTerParametro2">objeto de base de datos</param>
		/// <returns type="objeto_bd">objeto de servicios</returns>
		public TerceroParametro2 Convertir(TblTerParametro2 objeto_bd, string titulo)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TerceroParametro2"));

                TerceroParametro2 retorno = new TerceroParametro2();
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
        /// <param name="objeto_ws" type="TerceroParametro2">objeto de servicios</param>
        /// <returns type="TblTerParametro2">objeto de base de datos</returns>
        public TblTerParametro2 Convertir(TerceroParametro2 objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TerceroParametro2"));

                //objeto_ws.Validar();

                TblTerParametro2 retorno = new TblTerParametro2();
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
