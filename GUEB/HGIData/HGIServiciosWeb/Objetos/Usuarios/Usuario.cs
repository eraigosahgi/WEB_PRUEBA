using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Usuario
    {
        public string UsuarioNombre { get; set; }
        public string Nombre { get; set; }
        public string Clave { get; set; }
        public short Estado { get; set; }
        public string CodigoArea { get; set; }
        public string NombreArea { get; set; }
        public string CodigoVendedor { get; set; }
        public string NombreVendedor { get; set; }
        public string Correo { get; set; }
        public string CodigoPerfil { get; set; }
        public string NombrePerfil { get; set; }
        public int TiempoSeguimientoGps { get; set; }
        public short UsuarioExterno { get; set; }
        public System.Guid IdSeguridad { get; set; }
        public DateTime FechaSeguridad { get; set; }
        public short MuestraUsuarios { get; set; }
        public string TerceroSmart { get; set; }
        public System.Guid IdToken { get; set; }
        public DateTime FechaToken { get; set; }
        public string RutaInicioSmart { get; set; }
        public Error Error { get; set; }
        public short ClicsConsulta { get; set; }
        public string Dato1 { get; set; }
        public int ListaPrecio { get; set; }
        public short TipoLecturaTicket { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblUsuarios">objeto de base de datos</param>
		/// <returns type="UsuarioValidacion">objeto de servicios</returns>
		public Usuario Convertir(TblUsuarios objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblUsuarios"));

                Usuario retorno = new Usuario();
                    //(objeto_bd.StrIdUsuario.FormatString(), objeto_bd.StrNombre.FormatString(), objeto_bd.StrClave.FormatString());
                retorno.UsuarioNombre = objeto_bd.StrIdUsuario;
                retorno.Nombre = objeto_bd.StrNombre;
                retorno.Clave = objeto_bd.StrClave;
                retorno.Estado = objeto_bd.IntEstadoUsuario;
                retorno.CodigoArea = objeto_bd.StrArea;
                retorno.TiempoSeguimientoGps = objeto_bd.IntTiempo;
                retorno.UsuarioExterno = objeto_bd.IntUsuarioExterno;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.FechaSeguridad = (objeto_bd.DatFechaSeguridad.HasValue) ? objeto_bd.DatFechaSeguridad.Value : new DateTime(1900, 1, 1);
                retorno.Correo = objeto_bd.StrMail;
                retorno.MuestraUsuarios = objeto_bd.OtrosUsuarios;
                retorno.TerceroSmart = objeto_bd.StrTerceroSmart;
                retorno.IdToken = (objeto_bd.IdToken.HasValue) ? objeto_bd.IdToken.Value : Guid.Empty;
                retorno.FechaToken = (objeto_bd.DatFechaToken.HasValue) ? objeto_bd.DatFechaToken.Value : new DateTime(1900, 1, 1);
                retorno.ClicsConsulta = objeto_bd.IntClick;
                retorno.TipoLecturaTicket = objeto_bd.IntTipoLecturaTicket;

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
        /// <param name="usuario_serv" type="UsuarioValidacion">objeto de servicios</param>
        /// <returns type="TblUsuarios">objeto de base de datos</returns>
        public  TblUsuarios Convertir(Usuario objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "UsuarioValidacion"));

               // objeto_ws.Validar();

                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "UsuarioValidacion"));

                TblUsuarios retorno = new TblUsuarios();
                retorno.StrIdUsuario = objeto_ws.UsuarioNombre.FormatString();
                retorno.StrNombre = objeto_ws.Nombre.FormatString();
                retorno.StrClave = objeto_ws.Clave;
                retorno.IntEstadoUsuario = objeto_ws.Estado;
                retorno.StrArea = objeto_ws.CodigoArea;
                retorno.IntTiempo = objeto_ws.TiempoSeguimientoGps;
                retorno.IntUsuarioExterno = objeto_ws.UsuarioExterno;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.DatFechaSeguridad = objeto_ws.FechaSeguridad;
                retorno.StrMail = objeto_ws.Correo;
                retorno.OtrosUsuarios = objeto_ws.MuestraUsuarios;
                retorno.StrTerceroSmart = objeto_ws.TerceroSmart;
                retorno.IdToken = objeto_ws.IdToken;
                retorno.DatFechaToken = objeto_ws.FechaToken;
                retorno.IntClick = objeto_ws.ClicsConsulta;
                retorno.IntTipoLecturaTicket = objeto_ws.TipoLecturaTicket;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
