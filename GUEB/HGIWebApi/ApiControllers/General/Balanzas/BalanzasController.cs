using HGICtrlUtilidades;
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

namespace HGIWebApi.ApiControllers.General.Balanzas
{
    public class BalanzasController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Documentos;

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Balanzas/ConsultarPeso")]
        public HttpResponseMessage ConsultarPeso()
        {
            try
            {               
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
               

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, "");
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }
    }
}
