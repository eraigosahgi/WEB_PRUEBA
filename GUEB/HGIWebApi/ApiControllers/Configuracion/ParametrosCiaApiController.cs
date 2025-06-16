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
    public class ParametrosCiaApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_ParametrosCia };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ParametrosCia/Obtener")]
        public HttpResponseMessage Obtener()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Compania ctrl_Compania = new Ctrl_Compania(auth);

                List<TblParametrosCia> cia_bd = ctrl_Compania.ConsultarLista();
              
                ParametrosCia parametros_cia = (from parametro_compañia in cia_bd select ctrl_Compania.Convertir(parametro_compañia)).FirstOrDefault();

                return Request.CreateResponse(HttpStatusCode.OK, parametros_cia);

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
