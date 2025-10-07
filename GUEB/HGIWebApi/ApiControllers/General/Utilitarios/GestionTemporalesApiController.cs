using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Movimientos;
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
using System.Net.Http.Formatting;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    [Route("api/GestionTemporales/{action}")]
    public class GestionTemporalesApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.PosGestionTemporales;

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Documentos _objeto = new Ctrl_Documentos(auth);
                var resultado = _objeto.Obtener(loadOptions, true);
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
                Ctrl_Documentos _objeto = new Ctrl_Documentos(auth);
                var resultado = _objeto.Obtener(loadOptions, true);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        public HttpResponseMessage Eliminar(Guid doc_idSeguridad, bool valida_permiso = true)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Eliminar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);

                TblDocumentos documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

                string mensaje = "";

                _documento.EliminarTemporal(documento, out mensaje);

                return Request.CreateResponse(HttpStatusCode.OK, mensaje);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage EliminarMultiple(List<TblDocumentos> documentos, bool valida_permiso = true)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Eliminar, User);

                Ctrl_Documentos _documento = new Ctrl_Documentos(auth);
                string mensaje = "";

                foreach (var item in documentos)
                {                    
                    _documento.EliminarTemporal(item, out mensaje);
                }

                return Request.CreateResponse(HttpStatusCode.OK, mensaje);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

    }
}