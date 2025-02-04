using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General
{
    [Route("api/FuncionesBD/{action}")]
    public class ProcesosGeneralesERPApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.CrmGestionTerceros;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="codigo_Tercero"></param>
        /// <param name="factura"></param>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage GetCartera(string PTercero, string PDependencia, string PTransaccion, byte PAplicaA, byte Porigen, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Cl_FuncionesBDErp CL_Funciones = new Cl_FuncionesBDErp(auth);

                
                var resultado = CL_Funciones.GetCartera(PTercero, PDependencia, PTransaccion, PAplicaA, Porigen);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

    }
}