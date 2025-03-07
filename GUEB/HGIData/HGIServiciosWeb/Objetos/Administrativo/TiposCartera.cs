using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TiposCartera
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="obj">Objeto</param>
        /// <returns>TblTiposCartera</returns>
        /// 
        public TblTiposCartera Convertir(TiposCartera objeto_ws)
        {
            try
            {
                TblTiposCartera retorno = new TblTiposCartera();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TiposCartera"));

                retorno.StrIdTipoCartera = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// Convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="obj">Objeto de tipo TblTiposCartera</param>
        /// <returns>TiposCartera</returns>
        /// 
        public static TiposCartera Convertir(TblTiposCartera objeto_ws)
        {
            try
            {

                TiposCartera retorno = new TiposCartera();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TblTiposCartera"));


                retorno.Codigo = objeto_ws.StrIdTipoCartera;
                retorno.Descripcion = objeto_ws.StrDescripcion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
