using HGICtrlAdministrativo.Movimientos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
    public class DocumentosMovilApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Documentos };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/DocumentosMovil/ObtenerPedidosPendientes")]
        public HttpResponseMessage Obtener(string identificacion_tercero, string codigo_vinculado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(identificacion_tercero))
                    throw new Exception("La Identificación del Tercero es obligatoria.");
                if (string.IsNullOrWhiteSpace(codigo_vinculado))
                    throw new Exception("El Código de Vinculado es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Documentos ctrl_Documentos = new Ctrl_Documentos(auth);
                List<PedidoPendienteEncabezado> pedidos_pendientes = ctrl_Documentos.ObtenerPedidosPendientesReporte(identificacion_tercero, codigo_vinculado);

                return Request.CreateResponse(HttpStatusCode.OK, pedidos_pendientes);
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
