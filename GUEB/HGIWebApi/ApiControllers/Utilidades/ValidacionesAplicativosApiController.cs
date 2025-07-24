using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Controllers.HGIServiciosWeb;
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
    public class ValidacionesAplicativosApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.ServicioAplicaciones };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ValidacionesAplicativos/Obtener")]
        public HttpResponseMessage Obtener(string codigo_compania)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, false, Crud.Consultar, User);
                
                Ctrl_ValidacionesAplicativo ctrl_ValidacionesAplicativo = new Ctrl_ValidacionesAplicativo(auth);
                HGIData.HGIServiciosWeb.ValidacionesAplicativo registro = ctrl_ValidacionesAplicativo.Obtener();

                return Request.CreateResponse(HttpStatusCode.OK, registro);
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
