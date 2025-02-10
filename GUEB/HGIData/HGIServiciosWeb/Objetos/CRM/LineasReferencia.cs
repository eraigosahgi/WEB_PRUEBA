using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.CRM
{
    public class LineasReferencia
    {
        public string CodigoLineaReferencia { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="LineasReferenciaBD">objeto de base de datos</param>
        /// <returns></returns>
        public LineasReferencia Convertir(TblReferenciaLinea objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblReferenciaLinea"));

                LineasReferencia retorno = new LineasReferencia();

                retorno.CodigoLineaReferencia = objeto_bd.StrIdReferenciaLinea;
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
        /// <returns type="TblReferenciaLinea">objeto de base de datos</returns>
        public TblReferenciaLinea Convertir(LineasReferencia objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Lineas"));

                TblReferenciaLinea retorno = new TblReferenciaLinea();

                retorno.StrIdReferenciaLinea = objeto_ws.CodigoLineaReferencia;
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
