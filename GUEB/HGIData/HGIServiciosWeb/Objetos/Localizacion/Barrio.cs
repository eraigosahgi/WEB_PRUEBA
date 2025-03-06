using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Barrio
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblUbicaciones">objeto de base de datos</param>
		/// <returns type="Ubicacion">objeto de servicios</returns>
		public static Barrio Convertir(TblBarrios objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblBarrios"));

                Barrio retorno = new Barrio();
                retorno.Codigo = objeto_bd.StrIdBarrio;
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
        /// <param name="objeto_ws" type="Ubicacion">objeto de servicios</param>
        /// <returns type="TblUbicaciones">objeto de base de datos</returns>
        public TblBarrios Convertir(Barrio objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Barrio", "Barrio"));

                TblBarrios retorno = new TblBarrios();
                retorno.StrIdBarrio = objeto_ws.Codigo;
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
