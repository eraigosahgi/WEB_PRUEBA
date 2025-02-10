using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class TipoEvento
    {
        public string CodigoTipoEvento { get; set; }
        public string Descripcion { get; set; }
        public short Estado { get; set; }
        public short Visibilidad { get; set; }
        public List<ActividadesTipoEvento> Actividades { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="tipos_evento" type="TblTiposEvento">objeto de base de datos</param>
        /// <returns type="TipoEvento">objeto de servicios</returns>
        public TipoEvento Convertir(TblTiposEvento objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblTiposEvento"));

                TipoEvento retorno = new TipoEvento();

                retorno.CodigoTipoEvento = objeto_bd.StrIdTipo;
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
        /// <param name="objeto_ws" type="TipoEvento">objeto de servicios</param>
        /// <returns type="TblTiposEvento">objeto de base de datos</returns>
        public TblTiposEvento Convertir(TipoEvento objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TipoEvento"));

               // objeto_ws.Validar();

                TblTiposEvento retorno = new TblTiposEvento();

                retorno.StrIdTipo = objeto_ws.CodigoTipoEvento;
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
