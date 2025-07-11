using HGICtrlAdministrativo.Ecommerce;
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

namespace HGIWebApi.ApiControllers.Ecommerce
{
    public class PagosEApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.PagosE };

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PagosE/ObtenerPendientes")]
        public HttpResponseMessage ObtenerPendientes(string codigo_tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new ArgumentException("El Código del Tercero es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                List<TblPasarelaPagosPI> datos = ctrl_PagosE.ObtenerPendientes(codigo_tercero);

                //Cambie la vista por QryPlanContableNDPCGA la tabla para poder seguir editando esta en 
                //bool ValidarNivelDetalle(string numero_cuenta), Ctrl_PlanContable_PCGA

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PagosE/ObtenerPorEstado")]
        public HttpResponseMessage ObtenerPorEstado(DateTime fecha_inicial, DateTime fecha_final, string codigo_tercero, string id_registro, string estado_verificacion)
        {
            try
            {
                if (fecha_inicial == null)
                    throw new Exception("La Fecha de Inicio es oblitaroria.");
                if (fecha_final == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");
                if (fecha_inicial > fecha_final)
                    throw new Exception("La Fecha Inicial debe ser menor o igual que la Fecha Final.");
                if (string.IsNullOrWhiteSpace(codigo_tercero))
                    throw new Exception("El Código del Tercero es obligatorio.");
                if (string.IsNullOrWhiteSpace(id_registro))
                    throw new Exception("El ID del Registro es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado_verificacion))
                    throw new Exception("El Estado de Verificación es obligatorio.");
                

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                List<PagoElectronicoConfirmacion> datos = ctrl_PagosE.ObtenerPagosE(fecha_inicial, fecha_final, codigo_tercero, id_registro, estado_verificacion);

                return Request.CreateResponse(HttpStatusCode.OK, datos);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/PagosE/ObtenerDetallados")]
        public HttpResponseMessage ObtenerDetallados(string id_registro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id_registro))
                    throw new Exception("El ID del Registro es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_PagosE ctrl_PagosE = new Ctrl_PagosE(auth);
                List<PagoConfirmacionDetallado> datos = ctrl_PagosE.ObtenerPagosDetallados(id_registro);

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


