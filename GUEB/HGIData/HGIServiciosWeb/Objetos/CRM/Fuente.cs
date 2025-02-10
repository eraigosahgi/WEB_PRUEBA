using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Fuente
    {
        public string CodigoFuente { get; set; }
        public string Descripcion { get; set; }

        public Fuente Convertir(TblFuentes objeto_bd)
        {
            try
            {
                Fuente retorno = new Fuente();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblFuentes"));
                retorno.Descripcion = objeto_bd.Descripcion;
                retorno.CodigoFuente = objeto_bd.IdFuente;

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
        /// <param name="_objeto_serv" type="FuenteBD">objeto de servicios</param>
        /// <returns type="TblFuentes">objeto de base de datos</returns>
        public TblFuentes Convertir(Fuente objeto_ws)
        {
            try
            {
                TblFuentes retorno = new TblFuentes();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Fuentes"));

                retorno.IdFuente = objeto_ws.CodigoFuente;
                retorno.Descripcion = objeto_ws.Descripcion;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
