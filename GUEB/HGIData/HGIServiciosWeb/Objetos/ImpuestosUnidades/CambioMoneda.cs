using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class CambioMoneda
    {
        public string Codigo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Cambio { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="obj" type "TblCambioMonedas">objeto de base de datos</param>
        /// <returns type "moneda">objeto de servicio</returns>
        public static CambioMoneda Convertir(TblCambioMonedas objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblCambioMonedas"));

                CambioMoneda retorno = new CambioMoneda();
                retorno.Cambio = (objeto_bd.IntCambio.HasValue) ? objeto_bd.IntCambio.Value : 0;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.Codigo = objeto_bd.StrMoneda;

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
        /// <param name="obj" type="CambioMoneda">objeto de servicios</param>
        /// <returns type="moneda">objeto de base de datos</returns>
        public static TblCambioMonedas Convertir(CambioMoneda objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "CambioMoneda"));

                TblCambioMonedas retorno = new TblCambioMonedas();
                retorno.StrMoneda = objeto_ws.Codigo;
                retorno.IntCambio = objeto_ws.Cambio;
                retorno.DatFecha = objeto_ws.Fecha;

                return retorno;
            }
            catch (Exception excepcion)
            {

                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
