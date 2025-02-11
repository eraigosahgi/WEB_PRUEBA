using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Ubicacion
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public int Estado { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblUbicaciones">objeto de base de datos</param>
        /// <returns type="Ubicacion">objeto de servicios</returns>
        //public Ubicacion Convertir(TblUbicaciones objeto_bd)
        //      {
        //          try
        //          {
        //              if (objeto_bd == null)
        //                  throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblUbicaciones", "Ubicacion"));

        //              Ubicacion retorno = new Ubicacion(
        //                  objeto_bd.StrIdUbicacion,
        //                  objeto_bd.IntEstado,
        //                  objeto_bd.StrDescripcion);

        //              return retorno;
        //          }
        //          catch (Exception excepcion)
        //          {
        //              throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //          }
        //      }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Ubicacion">objeto de servicios</param>
        /// <returns type="TblUbicaciones">objeto de base de datos</returns>
        public TblUbicaciones Convertir(Ubicacion objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Ubicacion", "Ubicacion"));

                //objeto_ws.Validar();

                TblUbicaciones retorno = new TblUbicaciones();
                retorno.StrIdUbicacion = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntEstado = objeto_ws.Estado;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
