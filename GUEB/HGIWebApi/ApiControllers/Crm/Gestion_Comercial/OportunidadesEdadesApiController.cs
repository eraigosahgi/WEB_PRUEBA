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
using HGICtrlCrm.Gestion_Comercial;
using HGIData.HGIServiciosWeb;

namespace HGIWebApi.ApiControllers.Crm.Gestion_Comercial
{
    public class OportunidadesEdadesApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_OportunidadesEdades };

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/OportunidadesEdades/Obtener")]
        public HttpResponseMessage Obtener(string codigo_oportunidad_edad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad_edad))
                    throw new Exception("El Código de la Oportunidad Edad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesEdades ctrl_OportunidadesEdades = new Ctrl_OportunidadesEdades(auth);
                List<TblOportunidadesEdades> datos = ctrl_OportunidadesEdades.ConsultarLista(codigo_oportunidad_edad);

                OportunidadesEdades opportunity_age = new OportunidadesEdades();
                List<HGIData.HGIServiciosWeb.OportunidadesEdades> resultado = (from item in datos select opportunity_age.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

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
