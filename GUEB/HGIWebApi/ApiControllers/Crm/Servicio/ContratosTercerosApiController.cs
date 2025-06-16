using HGICtrlCrm.Servicio;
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

namespace HGIWebApi.ApiControllers.Crm.Servicio
{
    public class ContratosTercerosApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Transacciones };

        #region Servicios Web
 


        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ContratosTerceros/Obtener")]
        public HttpResponseMessage Obtener(string codigo_tercero, string aplicativo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El código del tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El código de la referencia es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ContratoTercero ctrl_ContratoTercero = new Ctrl_ContratoTercero(auth);
                List<TblReferenciasTercero> contrato = ctrl_ContratoTercero.ConsultarLista(codigo_tercero, aplicativo);

                ContratoTercero contrato_tercero = new ContratoTercero();
                List<ContratoTercero> lista_contratos = (from contratos in contrato select contrato_tercero.Convertir(contratos)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_contratos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ContratosTerceros/ObtenerPorFechas")]
        public HttpResponseMessage ObtenerPorFechas(string codigo_tercero, string aplicativo, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código de la Aplicativo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ContratoTercero ctrl_ContratoTercero = new Ctrl_ContratoTercero(auth);
                List<TblReferenciasTercero> contrato = ctrl_ContratoTercero.ObtenerPorFechas(codigo_tercero, aplicativo, fecha_inicial, fecha_final);

                ContratoTercero contrato_tercero = new ContratoTercero();
                List<ContratoTercero> lista_contratos = (from contratos in contrato select contrato_tercero.Convertir(contratos)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_contratos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ContratosTerceros/ObtenerContratosVigentes")]
        public HttpResponseMessage ObtenerContratosVigentes(string codigo_tercero, string aplicativo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código de la Aplicativo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ContratoTercero ctrl_ContratoTercero = new Ctrl_ContratoTercero(auth);
                List<TblReferenciasTercero> contrato = ctrl_ContratoTercero.ObtenerContratosVigentes(codigo_tercero, aplicativo);

                ContratoTercero contrato_tercero = new ContratoTercero();
                List<ContratoTercero> lista_contratos = (from contratos in contrato select contrato_tercero.Convertir(contratos)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_contratos);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ContratosTerceros/ObtenerContratosDetallado")]
        public HttpResponseMessage ObtenerContratosDetallado(string codigo_tercero, string aplicativo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(aplicativo))
                    throw new Exception("El Código de la Aplicativo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ContratoTercero ctrl_ContratoTercero = new Ctrl_ContratoTercero(auth);
                List<ContratoTerceroDetallado> lista_contratos = ctrl_ContratoTercero.ObtenerDetallada(codigo_tercero, aplicativo);

                return Request.CreateResponse(HttpStatusCode.OK, lista_contratos);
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
