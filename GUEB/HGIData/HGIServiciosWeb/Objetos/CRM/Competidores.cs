using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
  public class Competidores
    {
        public string CodigoCompetidor { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a servicios
        /// </summary>
        /// <param name="objeto_bd">objeto de base de datos</param>
        /// <returns>objeto de servicios</returns>
        public Competidores Convertir(TblCompetidores objeto_bd)
        {
            try
            {
                Competidores retorno = new Competidores();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblCompetidores"));

                retorno.CodigoCompetidor = objeto_bd.IdCompetidor;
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
        /// <param name="_objeto_serv" type="compoetidoresBD">objeto de servicios</param>
        /// <returns type="TblCompetidores">objeto de base de datos</returns>
        public TblCompetidores Convertir(Competidores objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Competidor"));

                TblCompetidores retorno = new TblCompetidores();

                retorno.IdCompetidor = objeto_ws.CodigoCompetidor;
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
