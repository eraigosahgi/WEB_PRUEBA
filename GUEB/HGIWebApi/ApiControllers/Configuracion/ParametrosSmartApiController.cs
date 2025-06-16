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

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class ParametrosSmartApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { };

        #region Servicios Web
        //[AllowAnonymous]
        //[HttpGet]
        //[Route("Api/ParametrosSmart/Obtener")]
        //public HttpResponseMessage Obtener(short empresa, string compania, string rutaWS, string nit, int id_aplicativo)
        //{
        //    try
        //    {

        //        ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

        //        //auth.App_Parametros.CodigoCia = compania;
        //        //auth.App_Parametros.UsuarioCodigoEmpresa = empresa;

        //        //if (id_aplicativo != CodigosAplicativo.HGInetSmart.GetHashCode() && id_aplicativo != CodigosAplicativo.HGInetMovil.GetHashCode())
        //        //    auth.App_Codigo = id_aplicativo;
        //        //else
        //        //    auth.IdAplicativo = id_aplicativo;

        //        Ctrl_Empresas ctrl_Empresas = new Ctrl_Empresas(auth);

        //        ParametrosSmart parametros = ctrl_Empresas.ObtenerParametros(empresa, compania, rutaWS, nit, id_aplicativo);

        //        return Request.CreateResponse(HttpStatusCode.OK, parametros);

        //    }

        //    catch (Exception excepcion)
        //    {
        //        Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
        //    }
        //}

        #endregion
    }
}
