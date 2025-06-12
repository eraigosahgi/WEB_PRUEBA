using HGICtrlAdministrativo.Movimientos;
using HGICtrlCrm;
using HGICtrlCrm.Gestion_Comercial;
using HGICtrlCrm.Servicio;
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

namespace HGIWebApi.ApiControllers.Crm.Indicadores
{
    public class IndicadoresApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Smart_Indicadores };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/OportunidadesEntradas")]
        public HttpResponseMessage OportunidadesEntradas(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesEntradas ctrl_OportunidadesEntradas = new Ctrl_OportunidadesEntradas(auth);
                Crecimiento crecimiento_entrada = ctrl_OportunidadesEntradas.Indicadores(fecha_inicial, fecha_final, usuario, tercero, oportunidad);

                return Request.CreateResponse(HttpStatusCode.OK, crecimiento_entrada);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/Oportunidades")]
        public HttpResponseMessage Oportunidades(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                Crecimiento crecimiento_oportunidad = ctrl_Oportunidades.Indicadores(fecha_inicial, fecha_final, usuario, tercero, oportunidad);

                return Request.CreateResponse(HttpStatusCode.OK, crecimiento_oportunidad);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/SatisfaccionOportunidades")]
        public HttpResponseMessage SatisfaccionOportunidades(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Oportunidades ctrl_Oportunidades = new Ctrl_Oportunidades(auth);
                Porcentual porcentual_oportunidad = ctrl_Oportunidades.IndicadoresSatisafaccion(fecha_inicial, fecha_final, usuario, tercero, oportunidad);

                return Request.CreateResponse(HttpStatusCode.OK, porcentual_oportunidad);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/CasosPorTipo")]
        public HttpResponseMessage CasosPorTipo(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                Porcentual porcentual_casos = ctrl_Casos.IndicadoresPorTipo(fecha_inicial, fecha_final, usuario, tercero, oportunidad);

                return Request.CreateResponse(HttpStatusCode.OK, porcentual_casos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/CasosPorEstado")]
        public HttpResponseMessage CasosPorEstado(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero, string oportunidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Casos ctrl_Casos = new Ctrl_Casos(auth);
                Porcentual porcentual_casos = ctrl_Casos.IndicadoresPorEstado(fecha_inicial, fecha_final, usuario, tercero, oportunidad);

                return Request.CreateResponse(HttpStatusCode.OK, porcentual_casos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/Actividades")]
        public HttpResponseMessage Actividades(DateTime fecha_inicial, DateTime fecha_final, string usuario, string tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_DetalleEventos ctrl_DetalleEventos = new Ctrl_DetalleEventos(auth);
                Porcentual porcentual_casos = ctrl_DetalleEventos.Indicadores(fecha_inicial, fecha_final, usuario, tercero);

                return Request.CreateResponse(HttpStatusCode.OK, porcentual_casos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Indicadores/Clientes")]
        public HttpResponseMessage Clientes(DateTime fecha_inicial, DateTime fecha_final, string usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                Crecimiento porcentual_casos = ctrl_Documentos.Indicadores(fecha_inicial, fecha_final, usuario);

                return Request.CreateResponse(HttpStatusCode.OK, porcentual_casos);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
