using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Unidad
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="_unidad" type="TblUnidades">objeto de base de datos</param>
		/// <returns type="Unidad">objeto de servicios</returns>
		public static Unidad Convertir(TblUnidades objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblUnidades", "Unidad"));

                Unidad retorno = new Unidad();
                retorno.Codigo = objeto_bd.StrIdUnidad;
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
        /// <param name="Unidad" type="TerceroParametro1">objeto de servicios</param>
        /// <returns type="TblUnidades">objeto de base de datos</returns>
        public TblUnidades Convertir(Unidad objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Unidad"));

               // objeto_ws.Validar();

                TblUnidades retorno = new TblUnidades();
                retorno.StrIdUnidad = objeto_ws.Codigo;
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
