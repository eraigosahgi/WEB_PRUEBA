using HGICtrlCrm.Gestion_Comercial;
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

namespace HGIWebApi.ApiControllers.Crm.Gestion_Comercial
{
    public class OportunidadesPresupuestoApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_OportunidadesPresupuesto };

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/OportunidadesPresupuesto/Obtener")]
        public HttpResponseMessage Obtener(string codigo_oportunidad_presupuesto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad_presupuesto))
                    throw new Exception("El Código de la Oportunidad Presupuesto es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesPresupuesto ctrl_OportunidadesPresupuesto = new Ctrl_OportunidadesPresupuesto(auth);
                List<TblOportunidadesPresupuesto> datos = ctrl_OportunidadesPresupuesto.ConsultarLista(codigo_oportunidad_presupuesto);

                OportunidadesPresupuesto opportunity_presupuesto = new OportunidadesPresupuesto();
                List<HGIData.HGIServiciosWeb.OportunidadesPresupuesto> resultado = (from item in datos select opportunity_presupuesto.Convertir(item)).ToList();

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
