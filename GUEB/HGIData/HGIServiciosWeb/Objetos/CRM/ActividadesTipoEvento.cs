using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadesTipoEvento
    {
        public string TipoEvento { get; set; }
        public string Actividad { get; set; }
        public Nullable<int> Orden { get; set; }
        public string DescripcionActividad { get; set; }
        public string DescripcionEvento { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblActividadTipoEvento">objeto de base de datos</param>
		/// <returns type="ActividadesTipoEvento">objeto de servicios</returns>
		public ActividadesTipoEvento Convertir(TblActividadTipoEvento objeto_bd)
        {
            try
            {
                ActividadesTipoEvento retorno = new ActividadesTipoEvento();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TblActividadTipoEvento"));

                retorno.Actividad = objeto_bd.StrActividad;
                retorno.TipoEvento = objeto_bd.StrTipoEvento;
                retorno.Orden = objeto_bd.IntOrden;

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
        /// <param name="_objeto_serv" type="TipoEvento">objeto de servicios</param>
        /// <returns type="TblTiposEvento">objeto de base de datos</returns>
        public TblActividadTipoEvento Convertir(ActividadesTipoEvento objeto_ws)
        {
            try
            {
                TblActividadTipoEvento retorno = new TblActividadTipoEvento();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "actividades"));

                retorno.StrActividad = objeto_ws.Actividad;
                retorno.StrTipoEvento = objeto_ws.TipoEvento;
                retorno.IntOrden = objeto_ws.Orden;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
