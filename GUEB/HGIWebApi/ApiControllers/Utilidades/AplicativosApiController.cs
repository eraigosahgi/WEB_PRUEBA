using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.HGIServiciosWeb.Objetos.Utilitarios;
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

namespace HGIWebApi.ApiControllers.Utilidades
{
    public class AplicativosApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.ServicioAplicaciones };

        #region Servicios web 

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Aplicativos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_tercero, string aplicativo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código del Aplicativo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Aplicativos ctrl_Aplicativos = new Ctrl_Aplicativos(auth);
                List<TblAplicativos> datos = ctrl_Aplicativos.ConsultarLista(codigo_tercero, aplicativo);

                Aplicativos app = new Aplicativos();
                List<HGIData.HGIServiciosWeb.Objetos.Utilitarios.Aplicativos> resultado = (from item in datos select app.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Aplicativos/ObtenerVigentes")]
        public HttpResponseMessage ObtenerVigentes(string codigo_tercero, string aplicativo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código del Aplicativo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Aplicativos ctrl_Aplicativos = new Ctrl_Aplicativos(auth);
                List<TblAplicativos> datos = ctrl_Aplicativos.ObtenerAplicativosVigentes(codigo_tercero, aplicativo);

                Aplicativos app = new Aplicativos();
                List<HGIData.HGIServiciosWeb.Objetos.Utilitarios.Aplicativos> resultado = (from item in datos select app.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Aplicativos/ObtenerDetallado")]
        public HttpResponseMessage ObtenerDetallado(string codigo_tercero, string aplicativo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código del Aplicativo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Aplicativos ctrl_Aplicativos = new Ctrl_Aplicativos(auth);
                List<HGIData.HGIServiciosWeb.AplicacionesDetallada> lista_aplicaciones = ctrl_Aplicativos.ObtenerDetallado(codigo_tercero, aplicativo);

                return Request.CreateResponse(HttpStatusCode.OK, lista_aplicaciones);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Aplicativos/ObtenerVigentesPorEstacion")]
        public HttpResponseMessage ObtenerVigentesPorEstacion(string codigo_tercero, string aplicativo, string pin_estacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código del Aplicativo es obligatorio.");
                if (string.IsNullOrWhiteSpace(pin_estacion))
                    throw new Exception("Código Pin de la Estación es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Aplicativos ctrl_Aplicativos = new Ctrl_Aplicativos(auth);
                List<TblAplicativos> datos = ctrl_Aplicativos.ObtenerVigentesPorEstacion(codigo_tercero, aplicativo, pin_estacion);

                Aplicativos app = new Aplicativos();
                List<HGIData.HGIServiciosWeb.Objetos.Utilitarios.Aplicativos> resultado = (from item in datos select app.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Aplicativos/ObtenerPorEstacion")]
        public HttpResponseMessage ObtenerPorEstacion(string codigo_tercero, string aplicativo, string pin_estacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código del Aplicativo es obligatorio.");
                if (string.IsNullOrWhiteSpace(pin_estacion))
                    throw new Exception("Código Pin de la Estación es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Aplicativos ctrl_Aplicativos = new Ctrl_Aplicativos(auth);
                List<TblAplicativos> datos = ctrl_Aplicativos.ObtenerPorEstacion(codigo_tercero, aplicativo, pin_estacion);

                Aplicativos app = new Aplicativos();
                List<HGIData.HGIServiciosWeb.Objetos.Utilitarios.Aplicativos> resultado = (from item in datos select app.Convertir(item)).ToList();


                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
