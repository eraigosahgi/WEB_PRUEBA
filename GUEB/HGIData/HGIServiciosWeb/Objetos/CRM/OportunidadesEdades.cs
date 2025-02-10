using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class OportunidadesEdades
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblOportunidadesEdades">objeto de base de datos</param>
        /// <returns type="OportunidadesEdades">objeto de servicios</returns>
        public OportunidadesEdades Convertir(TblOportunidadesEdades objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblOportunidadesEdades"));

                OportunidadesEdades retorno = new OportunidadesEdades();

                retorno.Codigo = objeto_bd.StrIdOportunidadesEdades;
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
        /// <param name="_objeto_serv" type="OportunidadesEdades">objeto de servicios</param>
        /// <returns type="TblOportunidadesEdades">objeto de base de datos</returns>
        public TblOportunidadesEdades Convertir(OportunidadesEdades objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TblOportunidadesEdades"));

                TblOportunidadesEdades retorno = new TblOportunidadesEdades();

                retorno.StrIdOportunidadesEdades = objeto_ws.Codigo;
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
