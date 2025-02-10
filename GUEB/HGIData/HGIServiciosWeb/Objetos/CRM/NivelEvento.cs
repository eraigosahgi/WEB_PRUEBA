using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class NivelEvento
    {
        public short CodigoNivel { get; set; }
        public string Descripcion { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="NivelEvento">objeto de base de datos</param>
        /// <returns></returns>
        public NivelEvento Convertir(TblNivelEvento objeto_bd)
        {
            try
            {
                NivelEvento retorno = new NivelEvento();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblNivelEvento"));

                retorno.CodigoNivel = objeto_bd.IntIdNivel;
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
        /// <returns type="TblNivelEvento">objeto de base de datos</returns>
        public TblNivelEvento Convertir(NivelEvento objeto_ws)
        {
            try
            {
                TblNivelEvento retorno = new TblNivelEvento();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "niveles"));

                retorno.IntIdNivel = objeto_ws.CodigoNivel;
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
