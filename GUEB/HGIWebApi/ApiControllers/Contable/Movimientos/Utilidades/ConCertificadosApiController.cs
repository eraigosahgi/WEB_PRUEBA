using HGICtrlContable.Movimientos;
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

namespace HGIWebApi.ApiControllers.Contable.Movimientos.Utilidades
{
    public class ConCertificadosApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Contable_CertificadosRetenciones };

        #region Servicios web

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Certificados/Obtener")]
        public HttpResponseMessage Obtener(DateTime fecha_inicio, DateTime fecha_final, string cuenta_inicial, string cuenta_final, string codigo_tercero, string modo_contable)
        {
            try
            {
                if (fecha_inicio == null)
                    throw new Exception("Fecha Inicial de consulta inválida.");
                if (fecha_final == null)
                    throw new Exception("Fecha Final de consulta inválida.");
                if (fecha_inicio > fecha_final)
                    throw new Exception("La Fecha Inicial debe ser menor que la fecha final.");
                if (string.IsNullOrWhiteSpace(cuenta_inicial))
                    throw new Exception("El Código de la Cuenta Inicial es obligatorio.");
                if (string.IsNullOrWhiteSpace(cuenta_final))
                    throw new Exception("El Código del Cuenta Final es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(modo_contable))
                    throw new Exception("El Código del Modo Contable es obligatorio.");



                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ConCertificados ctrl_ConCertificados = new Ctrl_ConCertificados(auth);
                List<DetalleCertificadoRetencion> datos = ctrl_ConCertificados.ObtenerDocumentos(fecha_inicio, fecha_final, cuenta_inicial, cuenta_final, codigo_tercero, modo_contable);

                //List<HGIData.HGIServiciosWeb.CertificadoRetencion> resultado = (from item in datos select HGIData.HGIServiciosWeb.CertificadoRetencion.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, datos);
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
