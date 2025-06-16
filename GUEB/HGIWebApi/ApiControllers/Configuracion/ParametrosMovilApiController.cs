using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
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

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class ParametrosMovilApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Empresas, CodigosPermisosWS.Nomina_Empresas, CodigosPermisosWS.Contable_Empresas };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ParametrosMovil/Obtener")]
        public HttpResponseMessage Obtener()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(auth);
                List<ParametrosMovil> parametros_movil = ctrl_Empresas.ObtenerLista();

                return Request.CreateResponse(HttpStatusCode.OK, parametros_movil);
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
