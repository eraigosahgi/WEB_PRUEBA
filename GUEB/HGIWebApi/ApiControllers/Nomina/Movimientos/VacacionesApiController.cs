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
using HGICtrlNomina.Movimientos;

namespace HGIWebApi.ApiControllers.Nomina.Movimientos
{
    public class VacacionesApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Transacciones };

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Vacaciones/Obtener")]
        public HttpResponseMessage Obtener(string empleado, string contrato)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(empleado))
                    throw new Exception("El Código del Empleado es obligatorio.");
                if (string.IsNullOrWhiteSpace(contrato))
                    throw new Exception("El Código del Contrato es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Vacaciones ctrl_Vacaciones = new Ctrl_Vacaciones(auth);
                List<DocumentoVacaciones> lista_vacaciones = ctrl_Vacaciones.ObtenerVacaciones(empleado, contrato);

                return Request.CreateResponse(HttpStatusCode.OK, lista_vacaciones);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

    }
}
