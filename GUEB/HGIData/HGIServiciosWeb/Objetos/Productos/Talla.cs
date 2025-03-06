using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Talla
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de tipo TblTallas</param>
        /// <returns></returns>
        public static Talla Convertir(TblTallas objeto_bd)
        {
            try
            {
                Talla retorno = new Talla();
                retorno.Codigo = objeto_bd.StrIdTalla;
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
        /// <param name="_objeto">Objeto tipo talla</param>
        /// <returns>TblTallas</returns>
        public TblTallas Convertir(Talla objeto_ws)

        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Talla", "TblTallas"));

                TblTallas retorno = new TblTallas();

                retorno.StrIdTalla = objeto_ws.Codigo;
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
