using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Opciones
{
    public class OpcionesController : ApiController
    {
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Opciones/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, int skip, int take)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos("23", false, Crud.Consultar, User);

                Ctrl_Opciones _opciones = new Ctrl_Opciones(auth);

                var resultado = _opciones.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Opciones/Obtener")]
        public HttpResponseMessage Obtener(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos("23", valida_permiso, Crud.Consultar, User);

                Ctrl_Opciones _opciones = new Ctrl_Opciones(auth);

                var resultado = _opciones.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta opciones por padre
        /// </summary>
        /// <param name="padre">ID de la opción padre a consultar</param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Opciones/ObtenerXPadre")]
        public HttpResponseMessage ObtenerXPadre(string padre)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos("23", false, Crud.Consultar, User);

                // Instanciar objeto de la clase Ctrl_Opciones
                Ctrl_Opciones _opciones = new Ctrl_Opciones(auth);

                // 
                var resultado = _opciones.ConsultarXPadre(padre);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

    }
}
