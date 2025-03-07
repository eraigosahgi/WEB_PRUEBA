using HGICtrlGeneral.Configuracion;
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

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class TiposCarteraApiController : ApiController
    {

        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_TiposCartera };

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/TiposCartera/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El código del Tipo de Cartera es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_TiposCartera ctrl_TiposCartera = new Ctrl_TiposCartera(auth);
                List<TblTiposCartera> datos = ctrl_TiposCartera.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.TiposCartera> resultado = (from item in datos select HGIData.HGIServiciosWeb.TiposCartera.Convertir(item)).ToList();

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
