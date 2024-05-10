using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlCrm.Servicio;
using DevExtreme.AspNet.Mvc;
using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
using System.Collections.Generic;

namespace HGIWebApi.ApiControllers
{
    [Route("api/ContactosReferencia/{action}")]
    public class ContactosReferenciaApiController : ApiController
    {
        // Código permiso
        private string CodigoOpcion = CodigosPermisos.CrmCasos;

        #region Consultar        
        /// <summary>
        /// Consulta lista de referencias del tercero por medio del número de identificación de forma paginada.
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias del tercero.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarLista(DataSourceLoadOptions loadOptions, int skip, int take, string codigo_tercero, string codigo_referencia, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                // Consultar registros
                var resultado = _ctrl.ObtenerLista(loadOptions, codigo_tercero, codigo_referencia);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de referencias del tercero por medio del número de identificación sin paginar.
        /// </summary>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias del tercero.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarLista(DataSourceLoadOptions loadOptions, string codigo_tercero, string codigo_referencia, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto del controlador
                Ctrl_ContactosReferencia _ctrl = new Ctrl_ContactosReferencia(auth);

                // Consultar registros
                var resultado = _ctrl.ObtenerLista(loadOptions, codigo_tercero, codigo_referencia);

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Consulta lista de referencias del tercero por medio del número de identificación sin paginar.
        /// </summary>
        /// <param name="codigo_tercero">Número de identificación del tercero.</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista de referencias del tercero.</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarContactos(string codigo_tercero, string codigo_referencia, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ProcesosAdmin ctrl_admin = new Ctrl_ProcesosAdmin(auth);

                var resultado = ctrl_admin.GetDirectoresProyecto(codigo_tercero, codigo_referencia, 0).ToString();

                var lista = Cl_Coleccion.ConvertirLista(resultado, '-' );

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, lista);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }




        #endregion
    }
}
