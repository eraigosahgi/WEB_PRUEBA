using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ClasesDocumento
    {
        public string CodigoClase { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de base de datos</param>
        /// <returns></returns>
        public ClasesDocumento Convertir(TblClasesDoc objeto_bd)
        {
            try
            {
                ClasesDocumento retorno = new ClasesDocumento();
                if (objeto_bd == null)
                    return new ClasesDocumento();

                retorno.CodigoClase = objeto_bd.StrIdClaseDoc;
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
        /// <returns type="TblClasesDoc">objeto de base de datos</returns>
        public TblClasesDoc Convertir(ClasesDocumento objeto_ws)
        {
            try
            {
                TblClasesDoc retorno = new TblClasesDoc();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "ClasesDocumento"));

                retorno.StrIdClaseDoc = objeto_ws.CodigoClase;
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
