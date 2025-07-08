using HGICtrlAdministrativo.SeguimientoGPS;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.SeguimientoGps
{
    public class SeguimientoGpsApiController : ApiController
    {

        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.SmartSeguimientoGps };

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/SeguimientoGps/Crear")]
        public HttpResponseMessage Crear(List<HGIData.HGIServiciosWeb.SeguimientoGps> seguimientos)
        {
            try
            {
                if (seguimientos == null)
                    throw new ArgumentException("La petición se encuentra vacía.");
                if (seguimientos.Count() == 0)
                    throw new ArgumentException(string.Format("No se encontraron datos."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_SeguimientoGps ctrl_SeguimientoGps = new Ctrl_SeguimientoGps(auth);
                List<HGIData.HGIServiciosWeb.SeguimientoGps> lista_seguimientos = ctrl_SeguimientoGps.Crear(seguimientos);

                return Request.CreateResponse(HttpStatusCode.OK, lista_seguimientos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpDelete]
        [Route("Api/SeguimientoGps/Eliminar")]
        public HttpResponseMessage Eliminar(string numero_seguimiento, string usuario, string transaccion, string numero_documento, string nit_tercero, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código de usuario de búsqueda es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_SeguimientoGps ctrl_SeguimientoGps = new Ctrl_SeguimientoGps(auth);
                List<HGIData.HGIServiciosWeb.SeguimientoGps> lista_seguimientos = ctrl_SeguimientoGps.Eliminar(numero_seguimiento, usuario, transaccion, numero_documento, nit_tercero, fecha_inicio, fecha_fin);

                return Request.CreateResponse(HttpStatusCode.OK, lista_seguimientos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/SeguimientoGps/Obtener")]
        public HttpResponseMessage Obtener(string usuario, string transaccion, string numero_documento, string nit_tercero, DateTime fecha_inicio, DateTime fecha_fin, string accion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es Obligatorio.");

                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("La Transacción es Obligatoria.");

                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es Obligatorio.");

                if (string.IsNullOrWhiteSpace(nit_tercero))
                    throw new Exception("El NIT del Tercero es Obligatorio.");

                if (fecha_inicio == null)
                    throw new Exception("La Fecha de Inicio es Obligatoria.");

                if (fecha_fin == null)
                    throw new Exception("La Fecha de Fin es Obligatoria.");

                if (fecha_inicio > fecha_fin)
                    throw new Exception("La Fecha de Inicio debe ser menor o igual que la Fecha de Fin.");

                if (string.IsNullOrWhiteSpace(accion))
                    throw new Exception("La Acción es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_SeguimientoGps ctrl_SeguimientoGps = new Ctrl_SeguimientoGps(auth);
                List<TblSeguimientoGps> lista_seguimientos = ctrl_SeguimientoGps.ConsultarLista(usuario, transaccion, numero_documento, nit_tercero, fecha_inicio, fecha_fin, accion);

                List<SeguimientoGpsConsulta> lista_gps = (from seguimiento in lista_seguimientos select ctrl_SeguimientoGps.Convertir(seguimiento)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_gps);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/SeguimientoGps/ObtenerDetallado")]
        public HttpResponseMessage ObtenerDetallado(string usuario, string transaccion, string numero_documento, string nit_tercero, DateTime fecha_inicio, DateTime fecha_fin, string accion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Usuario es Obligatorio.");

                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("La Transacción es Obligatoria.");

                if (string.IsNullOrWhiteSpace(numero_documento))
                    throw new Exception("El Número de Documento es Obligatorio.");

                if (string.IsNullOrWhiteSpace(nit_tercero))
                    throw new Exception("El NIT del Tercero es Obligatorio.");

                if (fecha_inicio == null)
                    throw new Exception("La Fecha de Inicio es Obligatoria.");

                if (fecha_fin == null)
                    throw new Exception("La Fecha de Fin es Obligatoria.");

                if (fecha_inicio > fecha_fin)
                    throw new Exception("La Fecha de Inicio debe ser menor o igual que la Fecha de Fin.");

                if (string.IsNullOrWhiteSpace(accion))
                    throw new Exception("La Acción es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_SeguimientoGps ctrl_SeguimientoGps = new Ctrl_SeguimientoGps(auth);
                List<TblSeguimientoGps> lista_seguimientos = ctrl_SeguimientoGps.ConsultarLista(usuario, transaccion, numero_documento, nit_tercero, fecha_inicio, fecha_fin, accion);

                List<SeguimientoGpsDetallado> lista_gps = (from seguimiento in lista_seguimientos select ctrl_SeguimientoGps.Convertir(seguimiento, true)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_gps);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        #endregion

    }
}
