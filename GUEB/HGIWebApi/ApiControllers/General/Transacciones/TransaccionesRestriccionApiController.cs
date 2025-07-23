using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Configuracion;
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
using System.Net.Http.Formatting;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    [Route("api/TransaccionesRestriccion/{action}")]
    public class TransaccionesRestriccionApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Transacciones;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTransacciones;//Permiso POS
                    break;
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsTransacciones;//Permiso WMS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Transacciones; //Permiso administrativo
                    break;
            }
        }

        #region Consultar

        //[JwtAuthentication]
        //[HttpGet]
        //public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        //{
        //    try
        //    {
        //        //Metodo para actualizar el permiso según la aplicación
        //        ActualizarPermisoAplicacion();

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
        //        Ctrl_TransaccionesRestriccion _objeto = new Ctrl_TransaccionesRestriccion(auth);
        //        var resultado = _objeto.Obtener(loadOptions);
        //        return Request.CreateResponse(HttpStatusCode.OK, resultado);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_TransaccionesRestriccion _objeto = new Ctrl_TransaccionesRestriccion(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Insertar

        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(FormDataCollection form, string param_filtro1, int param_filtro2)
        {

            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_TransaccionesRestriccion _ctrl = new Ctrl_TransaccionesRestriccion(auth);

                var values = form.Get("values");

                var newRegistro = new TblTransaccionesRestriccion();

                newRegistro.StrTransaccion = param_filtro1;

                newRegistro.IntTipo = param_filtro2;

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_TransaccionesRestriccion _ctrl = new Ctrl_TransaccionesRestriccion(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro" + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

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
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_TransaccionesRestriccion _ctrl = new Ctrl_TransaccionesRestriccion(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                if (e.InnerException.InnerException.Message.Contains("conflict"))
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se pudo eliminar el registro, es posible que ya este asociado a un producto");
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion
    }
}