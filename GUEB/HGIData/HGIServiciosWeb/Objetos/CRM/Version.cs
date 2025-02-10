using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Versiones
    {
        public string CodigoVersion { get; set; }
        public string Descripcion { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de base de datos</param>
        /// <returns></returns>
        public Versiones Convertir(TblVersiones objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblVersiones"));

                Versiones retorno = new Versiones();

                retorno.CodigoVersion = objeto_bd.StrIdVersion;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;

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
        /// <param name="objeto_ws">objeto de base de datos</param>
        /// <returns></returns>
        public TblVersiones Convertir(Versiones objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Version"));

                TblVersiones retorno = new TblVersiones();

                retorno.StrIdVersion = objeto_ws.CodigoVersion;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntEstado = objeto_ws.Estado;
                retorno.IntVisibilidad = objeto_ws.Visibilidad;
                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
