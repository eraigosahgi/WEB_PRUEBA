using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadCasos /*: ActividadCasosBase*/
    {
       
            public string Actividad { get; set; }
            public string Atendio { get; set; }
            public string EstadoEvento { get; set; }
            public short Nivel { get; set; }
            public string TipoEvento { get; set; }
            public Error Error { get; set; }
            public string Transaccion { get; set; }
            public int Documento { get; set; }

        /// <summary>
        /// convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="Actividad">objeto de base de datos</param>
        /// <returns></returns>
        public  ActividadCasos Convertir(TblDetalleEventos objeto_bd)
        {
            try
            {
                ActividadCasos retorno = new ActividadCasos();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "ActividadCasos", "TblDetalleEventos"));

                retorno.Actividad = objeto_bd.StrActividad;
                retorno.Atendio = objeto_bd.StrAtendio;
                //retorno.Detalle = objeto_bd.StrDetalle;
                retorno.EstadoEvento = (!string.IsNullOrWhiteSpace(objeto_bd.IntEstadoEvento)) ? objeto_bd.IntEstadoEvento : string.Empty;
                //retorno.Evento = objeto_bd.IntEvento;
                //retorno.Fecha = objeto_bd.DatFecha;
                //retorno.FechaFinal = (objeto_bd.DatFechaF.HasValue) ? objeto_bd.DatFechaF.Value : Convert.ToDateTime(null);
                //retorno.Id = objeto_bd.IntId;
                retorno.Nivel = (objeto_bd.IntNivel.HasValue) ? objeto_bd.IntNivel.Value : (short)0;
                retorno.TipoEvento = objeto_bd.StrTipoEvento;
                //retorno.Empresa = objeto_bd.IntEmpresa;
                retorno.Documento = objeto_bd.IntDocumento;
                retorno.Transaccion = objeto_bd.IntTransaccion;
                //retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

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
        /// <returns type="TblActividades">objeto de base de datos</returns>
        public TblDetalleEventos Convertir(ActividadCasos objeto_ws)
        {
            try
            {
                TblDetalleEventos retorno = new TblDetalleEventos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "ActiviadCasos"));

                retorno.StrActividad = objeto_ws.Actividad;
                retorno.StrAtendio = objeto_ws.Atendio;
                //retorno.StrDetalle = objeto_ws.Detalle;
                retorno.IntEstadoEvento = objeto_ws.EstadoEvento;
                //retorno.IntEvento = objeto_ws.Evento;
                //retorno.DatFecha = objeto_ws.Fecha;
                //retorno.DatFechaF = objeto_ws.FechaFinal;
                //retorno.IntId = objeto_ws.Id;
                retorno.IntNivel = objeto_ws.Nivel;
                retorno.StrTipoEvento = objeto_ws.TipoEvento;
                //retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntTransaccion = objeto_ws.Transaccion;
                //retorno.IdCita = objeto_ws.IdCita;
                //retorno.IdSeguridad = objeto_ws.IdSeguridad;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
