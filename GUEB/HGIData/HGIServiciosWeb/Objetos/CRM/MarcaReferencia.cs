using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class MarcaReferencia
    {
        public string CodigoMarcaReferencia { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="marcaReferencia">objeto de base de datos</param>
        /// <returns></returns>
        public MarcaReferencia Convertir(TblReferenciaMarca objeto_bd)
        {
            try
            {
                MarcaReferencia retorno = new MarcaReferencia();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblReferenciaMarca"));

                retorno.CodigoMarcaReferencia = objeto_bd.StrIdReferenciaMarca;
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
        /// <returns type="TblReferenciaMarca">objeto de base de datos</returns>
        public TblReferenciaMarca Convertir(MarcaReferencia objeto_ws)
        {
            try
            {
                TblReferenciaMarca retorno = new TblReferenciaMarca();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "MarcaReferencia"));

                retorno.StrIdReferenciaMarca = objeto_ws.CodigoMarcaReferencia;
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
