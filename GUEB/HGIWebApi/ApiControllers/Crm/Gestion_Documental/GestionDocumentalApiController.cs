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

namespace HGIWebApi.ApiControllers.Crm.Gestion_Documental
{
    public class GestionDocumentalApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_DocumentosGestionDocumental, CodigosPermisosWS.Nomina_DocumentosGestionDocumental };

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GestionDocumental/ObtenerUrlDocumento")]
        public HttpResponseMessage ObtenerUrlDocumento(string rutaWS, string nit, string compania, int empresa, string transaccion, int documento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nit))
                    throw new Exception("El Nit es obligatorio.");
                if (string.IsNullOrWhiteSpace(compania))
                    throw new Exception("La Compañía es obligatoria.");
                if (empresa < 0)
                    throw new Exception("La Empresa es obligatoria.");
                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("La Transacción es obligatoria.");
                if (documento < 0)
                    throw new Exception("El Documento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                string url_documento = Cl_Dms.ObtenerUrlDocumento(rutaWS, nit, compania, empresa, transaccion, documento);

                return Request.CreateResponse(HttpStatusCode.OK, url_documento);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GestionDocumental/ObtenerUrlCaso")]
        public HttpResponseMessage ObtenerUrlCaso(string rutaWS, string nit, string compania, int empresa, int numero_caso)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nit))
                    throw new Exception("El Nit es obligatorio.");
                if (string.IsNullOrWhiteSpace(compania))
                    throw new Exception("La Compañía es obligatoria.");
                if (empresa < 0)
                    throw new Exception("La Empresa es obligatorio.");
                if (numero_caso < 0)
                    throw new Exception("El Número de Caso es obligatorio.");

                string url_caso = Cl_Dms.ObtenerUrlCaso(rutaWS, nit, compania, empresa, numero_caso);

                return Request.CreateResponse(HttpStatusCode.OK, url_caso);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GestionDocumental/ObtenerUrlPlanillaPago")]
        public HttpResponseMessage ObtenerUrlPlanillaPago(string rutaWS, string nit, string compania, int empresa, int anyo, int periodo, string documento_empleado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nit))
                    throw new Exception("El Nit es obligatorio.");
                if (string.IsNullOrWhiteSpace(compania))
                    throw new Exception("La Compañía es obligatoria.");
                if (empresa < 0)
                    throw new Exception("La Empresa es obligatorio.");
                if (anyo < 0)
                    throw new Exception("El Año es obligatorio.");
                if (periodo < 0)
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(documento_empleado))
                    throw new Exception("El Documento del Empleado es obligatorio.");


                string url_planilla = Cl_Dms.ObtenerUrlPlanillaPago(rutaWS, nit, compania, empresa, anyo, periodo, documento_empleado);

                return Request.CreateResponse(HttpStatusCode.OK, url_planilla);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/GestionDocumental/ObtenerUrlComprobante")]
        public HttpResponseMessage ObtenerUrlComprobante(string rutaWS, string nit, string compania, int empresa, string transaccion, int numero_comprobante)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nit))
                    throw new Exception("El Nit es obligatorio.");
                if (string.IsNullOrWhiteSpace(compania))
                    throw new Exception("La Compañía es obligatoria.");
                if (empresa < 0)
                    throw new Exception("La Empresa es obligatoria.");
                if (string.IsNullOrWhiteSpace(transaccion))
                    throw new Exception("La Transacción es obligatoria.");
                if (numero_comprobante < 0)
                    throw new Exception("El Número de Comprobante es obligatorio.");

                string url_comprobante = Cl_Dms.ObtenerUrlComprobante(rutaWS, nit, compania, empresa, transaccion, numero_comprobante);

                return Request.CreateResponse(HttpStatusCode.OK, url_comprobante);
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
