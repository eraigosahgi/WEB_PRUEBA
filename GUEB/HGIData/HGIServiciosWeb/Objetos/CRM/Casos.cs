using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class Casos
    {
        public string CodigoTercero { get; set; }
        public string UsuarioRecibio { get; set; }
        public string UsuarioAtendio { get; set; }
        public string CodigoReferencia { get; set; }
        public string CodigoDiagnostico { get; set; }
        public string TipoEventoInicial { get; set; }
        public string UsuarioCerro { get; set; }
        public string CodigoCausa { get; set; }
        public string CodigoArea { get; set; }
        public string TipoEvento { get; set; }
        public short CodigoNivel { get; set; }
        public string CodigoEstado { get; set; }
        public string CodigoVersion { get; set; }
        public List<ActividadCasos> DetalleCaso { get; set; }
        public string Oportunidad { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public string DescripcionEstado { get; set; }
        public string DescripcionTipoEvento { get; set; }

        /// <summary>
		/// Convierte un objeto de servicios a objeto de base de datos
		/// </summary>
		/// <param name="caso">objeto de servicios</param>
		/// <returns>objeto de base de datos</returns>
		//public Casos Convertir(TblEventos objeto_bd)
  //      {
  //          try
  //          {
  //              Casos retorno = new Casos();
  //              if (objeto_bd == null)
  //                  throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "casos", "TblEventos"));

  //              //retorno.Codigo = objeto_bd.IntIdEvento;
  //              //retorno.Accion = (objeto_bd.IntAccion.HasValue) ? objeto_bd.IntAccion.Value : (short)0;
  //              //retorno.Actualizado = objeto_bd.IntActualizado;
  //              retorno.CodigoArea = objeto_bd.StrArea;
  //              retorno.UsuarioAtendio = objeto_bd.StrAtendio;
  //              retorno.CodigoCausa = objeto_bd.StrCausa;
  //              //retorno.Descripcion = objeto_bd.StrDescripcion;
  //              retorno.CodigoDiagnostico = objeto_bd.StrDiagnostico;
  //              //retorno.Empresa = (Convert.ToBoolean(objeto_bd.IntEmpresa)) ? objeto_bd.IntEmpresa : (short)0;
  //              retorno.CodigoEstado = (!string.IsNullOrWhiteSpace(objeto_bd.IntEstado)) ? objeto_bd.IntEstado : string.Empty;
  //              //retorno.Fecha = objeto_bd.DatFecha.Value;
  //              //retorno.FechaProyectada2 = objeto_bd.DatFecha2;
  //              //retorno.FechaCerro = objeto_bd.DatFechaCerro;
  //              //retorno.FechaDiagnostico = objeto_bd.DatFechaDiagnostico;
  //              //retorno.FechaProyectada = objeto_bd.DatFechaProy;
  //              //retorno.FechaSolucion = objeto_bd.DatFechaSol;
  //              //retorno.FechaUltimaActividad = objeto_bd.DatFechaUltAct;
  //              retorno.CodigoNivel = (objeto_bd.IntNivel.HasValue) ? objeto_bd.IntNivel.Value : (short)0;
  //              //retorno.Prioridad = (objeto_bd.IntPrioridad.HasValue) ? objeto_bd.IntPrioridad.Value : (short)0;
  //              retorno.UsuarioRecibio = objeto_bd.StrRecibio;
  //              retorno.CodigoReferencia = objeto_bd.StrReferencia;
  //              //retorno.RequiereAccion = (objeto_bd.IntReqAccion.HasValue) ? objeto_bd.IntReqAccion.Value : (short)0;
  //              //retorno.Satisfaccion = (objeto_bd.IntSatisfaccion.HasValue) ? objeto_bd.IntSatisfaccion.Value : (short)0;
  //              //retorno.Solicito = objeto_bd.StrSolicito;
  //              //retorno.Solucion = objeto_bd.StrSolucion;
  //              retorno.CodigoTercero = objeto_bd.StrTercero;
  //              //retorno.Tiempo = objeto_bd.StrTiempo;
  //              retorno.TipoEvento = objeto_bd.StrTipoEvento;
  //              retorno.TipoEventoInicial = objeto_bd.StrTipoEventoI;
  //              retorno.UsuarioCerro = objeto_bd.StrUsuarioCerro;
  //              //retorno.Valor = objeto_bd.IntValor;
  //              retorno.CodigoVersion = objeto_bd.StrVersion;
  //              retorno.Oportunidad = objeto_bd.Oportunidad;
  //              retorno.Documento = objeto_bd.IntDocumento;
  //              retorno.Transaccion = objeto_bd.IntTransaccion;
  //              //retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

  //              if (objeto_bd.TblDetalleEventos.Any())
  //                  retorno.DetalleCaso = (from caso_detalle in objeto_bd.TblDetalleEventos select ActividadCasosBD.Convertir(caso_detalle)).ToList();

  //              return retorno;
  //          }
  //          catch (Exception excepcion)
  //          {
  //              throw new ApplicationException(excepcion.Message, excepcion.InnerException);
  //          }
  //      }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="_objeto_serv" type="AreaBD">objeto de servicios</param>
        /// <returns type="TblEventos">objeto de base de datos</returns>
        public TblEventos Convertir(Casos objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Casos"));

                TblEventos retorno = new TblEventos();

                //retorno.IntIdEvento = objeto_ws.Codigo;
                //retorno.IntAccion = objeto_ws.Accion;
                //retorno.IntActualizado = objeto_ws.Actualizado;
                retorno.StrArea = objeto_ws.CodigoArea;
                retorno.StrAtendio = objeto_ws.UsuarioAtendio;
                retorno.StrCausa = objeto_ws.CodigoCausa;
                //retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrDiagnostico = objeto_ws.CodigoDiagnostico;
                //retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.IntEstado = objeto_ws.CodigoEstado;
                //retorno.DatFecha = objeto_ws.Fecha;
                //retorno.DatFecha2 = objeto_ws.FechaProyectada2;
                //retorno.DatFechaCerro = objeto_ws.FechaCerro;
                //retorno.DatFechaDiagnostico = objeto_ws.FechaDiagnostico;
                //retorno.DatFechaProy = objeto_ws.FechaProyectada;
                //retorno.DatFechaSol = objeto_ws.FechaSolucion;
                //retorno.DatFechaUltAct = objeto_ws.FechaUltimaActividad;
                retorno.IntNivel = objeto_ws.CodigoNivel;
                //retorno.IntPrioridad = objeto_ws.Prioridad;
                retorno.StrRecibio = objeto_ws.UsuarioRecibio;
                retorno.StrReferencia = objeto_ws.CodigoReferencia;
                //retorno.IntReqAccion = objeto_ws.RequiereAccion;
                //retorno.IntSatisfaccion = objeto_ws.Satisfaccion;
                //retorno.StrSolicito = objeto_ws.Solicito;
                //retorno.StrSolucion = objeto_ws.Solucion;
                retorno.StrTercero = objeto_ws.CodigoTercero;
                //retorno.StrTiempo = objeto_ws.Tiempo;
                retorno.StrTipoEvento = objeto_ws.TipoEvento;
                retorno.StrTipoEventoI = objeto_ws.TipoEventoInicial;
                retorno.StrUsuarioCerro = (string.IsNullOrWhiteSpace(objeto_ws.UsuarioCerro)) ? null : objeto_ws.UsuarioCerro;
                //retorno.IntValor = objeto_ws.Valor;
                retorno.StrVersion = objeto_ws.CodigoVersion;
                retorno.Oportunidad = objeto_ws.Oportunidad;
                retorno.IntDocumento = objeto_ws.Documento;
                retorno.IntTransaccion = objeto_ws.Transaccion;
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
