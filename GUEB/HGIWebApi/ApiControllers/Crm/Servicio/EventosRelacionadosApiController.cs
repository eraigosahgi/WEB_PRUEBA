using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using System.Net.Http.Formatting;
using Newtonsoft.Json.Linq;
using HGICtrlCrm.Servicio;
using System.Text;
using HGICtrlCrm;

namespace HGIWebApi.ApiControllers
{
    [Route("api/EventosRelacionados/{action}")]
    public class EventosRelacionadosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.CrmCasos;


        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage InsertarNew(FormDataCollection form, int evento_ppal, bool valida_permiso = false)
        {

            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_EventosRelacionados _ctrl = new Ctrl_EventosRelacionados(auth);

                var values = form.Get("values");


                //Validar si caso existe
                JObject values_obj = JObject.Parse(values);
                var evento_relacionado = (int)values_obj["IntEventoRalacionado"];

                Ctrl_Casos _ctrl_casos = new Ctrl_Casos(auth);

                TblEventos existe = _ctrl_casos.Consultar(evento_relacionado);

                if (existe == null)
                {
                    throw new ApplicationException("El caso " + evento_relacionado + " no existe");
                }

                var newRegistro = new TblEventosRelacionados();

                newRegistro.IntEventoPPal = evento_ppal;
                newRegistro.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_EventosRelacionados _ctrl = new Ctrl_EventosRelacionados(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                _ctrl.Eliminar(key);

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Insertar(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage Eliminar(FormDataCollection form)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_EventosRelacionados _ctrl = new Ctrl_EventosRelacionados(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_EventosRelacionados _ctrl = new Ctrl_EventosRelacionados(auth);

                List<TblEventosRelacionados> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
                };


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_EventosRelacionados _objeto = new Ctrl_EventosRelacionados(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_EventosRelacionados _objeto = new Ctrl_EventosRelacionados(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblEventosRelacionados</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblEventosRelacionados> result)
        {

            object resultado = result.Select(res => new
            {
                res.IntEmpresa,
                res.IntEventoPPal,
                res.IntEventoRalacionado,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblEventosRelacionados</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblEventosRelacionados res)
        {

            object resultado = new
            {
                res.IntEmpresa,
                res.IntEventoPPal,
                res.IntEventoRalacionado,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion



    }

}
