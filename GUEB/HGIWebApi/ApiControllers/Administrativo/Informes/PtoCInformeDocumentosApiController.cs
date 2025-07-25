using HGICtrlAdministrativo.Informes;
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

namespace HGIWebApi.ApiControllers.Administrativo.Informes
{
    public class PtoCInformeDocumentosApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.ServicioPuntosColombiaInforme };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PtosCObtenerTransacciones")]
        public HttpResponseMessage PtosCObtenerTransacciones(string rutaWS, DateTime fecha_inicio, DateTime fecha_fin, string nit)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);


                Ctrl_TransaccionesPC ctrl_TransaccionesPC = new Ctrl_TransaccionesPC(auth);
                var lista_registros = ctrl_TransaccionesPC.Obtener(auth.Codigo_Cia, auth.App_Parametros.UsuarioCodigoEmpresa, nit, rutaWS, fecha_inicio, fecha_fin);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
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
