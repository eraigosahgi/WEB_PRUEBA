using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Servicio
{
    public class Ctrl_Llamadas : BaseObject<cdr>
    {
        #region Constructores 

        public Ctrl_Llamadas(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web 
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista por origen, Destino, Contexto y código de llamada.
        /// </summary>
        /// <param name="origen">origen</param>
        /// <param name="destino">destino</param>
        /// <param name="contexto">contexto</param>
        /// <param name="identificador">identificador</param>
        /// <returns>Lista por origen, Destino, Contexto y código de llamada</returns>
        public List<cdr> Obtener(string origen, string destino, string contexto, string identificador)
        {
            try
            {
                var llamadas = (from llamada in context.cdr
                               where (llamada.src.Equals(origen) || origen.Equals("*"))
                               && (llamada.dst.Equals(destino) || destino.Equals("*"))
                               && (llamada.dcontext.Equals(contexto) || contexto.Equals("*"))
                               && (llamada.clid.Contains(identificador) || identificador.Equals("*"))
                                orderby llamada.calldate ascending
                                select llamada).ToList();

                return llamadas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista por origen, Destino, Contexto, código de llamada y fecha.
        /// </summary>
        /// <param name="origen">origen</param>
        /// <param name="destino">destino</param>
        /// <param name="contexto">contexto</param>
        /// <param name="identificador">identificador</param>
        /// <returns>Lista por origen, Destino, Contexto, código de llamada y fecha</returns>
        public List<cdr> ObtenerPorFecha(string origen, string destino, string contexto, string identificador, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                var llamadas = (from llamada in context.cdr
                               where (llamada.src.Equals(origen) || origen.Equals("*"))
                               && (llamada.dst.Equals(destino) || destino.Equals("*"))
                               && (llamada.dcontext.Equals(contexto) || contexto.Equals("*"))
                               && (llamada.clid.Equals(identificador) || identificador.Equals("*"))
                               && (llamada.calldate >= fecha_inicio && llamada.calldate <= fecha_fin)
                                orderby llamada.calldate ascending
                                select llamada).ToList();

                return llamadas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion 

    }
}
