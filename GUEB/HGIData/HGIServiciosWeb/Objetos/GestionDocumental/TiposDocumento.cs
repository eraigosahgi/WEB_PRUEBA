using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TiposDocumento
    {
        public string CodigoTipo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
		/// convierte un objeto de base de datos a un objeto de servicios.
		/// </summary>
		/// <param name="objeto_ws">objeto de base de datos</param>
		/// <returns></returns>
		public TiposDocumento Convertir(TblTiposDoc objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    return new TiposDocumento();

                TiposDocumento retorno = new TiposDocumento();

                retorno.CodigoTipo = objeto_ws.StrIdTipoDoc;
                retorno.Descripcion = objeto_ws.StrDescripcion;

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
        /// <returns type="TblTiposDoc">objeto de base de datos</returns>
        public TblTiposDoc Convertir(TiposDocumento objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TiposDocumento"));

                TblTiposDoc retorno = new TblTiposDoc();

                retorno.StrIdTipoDoc = objeto_bd.CodigoTipo;
                retorno.StrDescripcion = objeto_bd.Descripcion;


                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
