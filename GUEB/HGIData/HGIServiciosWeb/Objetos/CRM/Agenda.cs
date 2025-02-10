using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Agenda
    {
        public string Usuario { get; set; }
        public string CodigoTercero { get; set; }
        public string CodigoOportunidad { get; set; }
        public string CodigoActividad { get; set; }
        public short CodigoEstado { get; set; }
        public int CodigoClasificacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public string ColorRgbaEstado { get; set; }
        public string ColorRgbaClasificacion { get; set; }
        public Error Error { get; set; }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="agendas" type="TblCitas">objeto de base de datos</param>
		/// <returns type="Agenda">objeto de servicios</returns>
		public Agenda Convertir(TblCitas objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    return new Agenda();

                Agenda retorno = new Agenda();

                //retorno.CodigoAgenda = objeto_ws.IdCita;
                retorno.Usuario = objeto_ws.StrUsuario;
                retorno.CodigoTercero = objeto_ws.StrTercero;
                retorno.CodigoOportunidad = objeto_ws.Oportunidad;
                retorno.CodigoActividad = objeto_ws.StrActividad;
                //retorno.FechaInicio = (objeto_ws.DatInicio.HasValue) ? objeto_ws.DatInicio.Value : Convert.ToDateTime(null);
                //retorno.FechaFinal = (objeto_ws.DatFinal.HasValue) ? objeto_ws.DatFinal.Value : Convert.ToDateTime(null);
                retorno.CodigoEstado = objeto_ws.IntEstado.Value;
                retorno.CodigoClasificacion = (objeto_ws.IntClasificacion.HasValue) ? objeto_ws.IntClasificacion.Value : 0;
                //retorno.TodoDia = (objeto_ws.BitTodoDia.HasValue) ? objeto_ws.BitTodoDia.Value : false;
                //retorno.Recordar = (objeto_ws.BitRecordar.HasValue) ? objeto_ws.BitRecordar.Value : false;
                //retorno.Observaciones = objeto_ws.StrObservaciones;
                retorno.UsuarioCreacion = objeto_ws.StrUsuarioCreo;
                //retorno.FechaCreacion = objeto_ws.DatFechaCreo;
                //retorno.Agendar = (objeto_ws.BitAgendar.HasValue) ? objeto_ws.BitAgendar.Value : false;
                //retorno.IdEvento = (objeto_ws.IntEvento == null) ? 0 : objeto_ws.IntEvento.Value;
                //retorno.Vinculado = objeto_ws.StrVinculado;
                //retorno.CodigoProducto = objeto_ws.StrProducto;
                //retorno.IdSeguridad = (objeto_ws.IdSeguridad != null) ? objeto_ws.IdSeguridad : Guid.Empty;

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
        /// <param name="objeto_ws" type="Agenda">objeto de servicios</param>
        /// <returns type="TblCitas">objeto de base de datos</returns>
        public TblCitas Convertir(Agenda objeto_ws)
        {
            try
            {
                TblCitas retorno = new TblCitas();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Agenda"));

                //retorno.IdCita = objeto_ws.CodigoAgenda;
                retorno.StrUsuario = objeto_ws.Usuario;
                retorno.StrTercero = objeto_ws.CodigoTercero;
                retorno.Oportunidad = objeto_ws.CodigoOportunidad;
                retorno.StrActividad = objeto_ws.CodigoActividad;
                //retorno.DatInicio = objeto_ws.FechaInicio;
                //retorno.DatFinal = objeto_ws.FechaFinal;
                retorno.IntEstado = objeto_ws.CodigoEstado;
                retorno.IntClasificacion = objeto_ws.CodigoClasificacion;
                //retorno.BitTodoDia = objeto_ws.TodoDia;
                //retorno.BitRecordar = objeto_ws.Recordar;
                //retorno.StrObservaciones = objeto_ws.Observaciones;
                retorno.StrUsuarioCreo = objeto_ws.UsuarioCreacion;
                //retorno.DatFechaCreo = objeto_ws.FechaCreacion;
                //retorno.BitAgendar = objeto_ws.Agendar;
                //retorno.StrVinculado = (!string.IsNullOrWhiteSpace(objeto_ws.Vinculado)) ? objeto_ws.Vinculado : "0";
                //retorno.StrProducto = (!string.IsNullOrWhiteSpace(objeto_ws.CodigoProducto)) ? objeto_ws.CodigoProducto : "0";
                //retorno.IntEvento = objeto_ws.IdEvento;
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
