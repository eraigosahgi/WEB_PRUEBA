using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Color
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de tipo TblColores</param>
        /// <returns></returns>
        public static Color Convertir(TblColores objeto_bd)
        {
            try
            {
                Color retorno = new Color();
                retorno.Codigo = objeto_bd.StrIdColor;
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
        /// <param name="objeto_ws">Objeto tipo Color</param>
        /// <returns>TblColores</returns>
        public TblColores Convertir(Color objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Color", "TblColores"));

                TblColores retorno = new TblColores();

                retorno.StrIdColor = objeto_ws.Codigo;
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
