using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using LibreriaGlobalHGInet.Parametros;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class ParametrosSmartApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.SmartSeguimientoGps };

        #region Servicios Web
        [AllowAnonymous]
        [HttpGet]
        [Route("Api/ParametrosSmart/Obtener")]
        public HttpResponseMessage Obtener(short empresa, string compania, string rutaWS, string nit, int id_aplicativo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, false, Crud.Consultar, User);

                //if (id_aplicativo != AplicativoEnum.HGInetSmart.GetHashCode() && id_aplicativo != AplicativoEnum.HGInetMovil.GetHashCode())
                //    parametros_bd.IdAplicativo = id_aplicativo;
                //else
                //    parametros_bd.IdAplicativo = Parametro.id_aplicativo;

                Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(auth);
                ParametrosSmart parametros = ctrl_Empresas.ObtenerParametros(rutaWS, nit);

                return Request.CreateResponse(HttpStatusCode.OK, parametros);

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
