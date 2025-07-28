using HGICtrlAdministrativo.BalanzaCOM;
using HGICtrlAdministrativo.BalanzaRegistros;
using HGICtrlGeneral;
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

namespace HGIWebApi.ApiControllers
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
                Ctrl_BalanzaCOM ctrl = new Ctrl_BalanzaCOM(auth);

                decimal datos = ctrl.ObtenerPeso(auth.App_Usuario);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Balanzas/InsertarDetallebalanzas")]
        public HttpResponseMessage InsertarDetalleBalanzas()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_BalanzaRegistros ctrl = new Ctrl_BalanzaRegistros(auth);

                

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
