using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Zona
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblZonas">objeto de base de datos</param>
        /// <returns type="Zona">objeto de servicios</returns>
        //public Zona Convertir(TblZonas objeto_bd)
        //{
        //    try
        //    {
        //        if (objeto_bd == null)
        //            throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblZonas"));

        //        Zona retorno = new Zona(
        //            objeto_bd.StrIdZona,
        //            objeto_bd.StrDescripcion);

        //        return retorno;
        //    }
        //    catch (Exception excepcion)
        //    {
        //        throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //    }
        //}

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Zona">objeto de servicios</param>
        /// <returns type="TblZonas">objeto de base de datos</returns>
        public TblZonas Convertir(Zona objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Zona"));

                //objeto_ws.Validar();

                TblZonas retorno = new TblZonas();
                retorno.StrIdZona = objeto_ws.Codigo;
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
