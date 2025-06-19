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
    public class LlamadasApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Llamadas };

        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Llamadas/Crear")]
        public HttpResponseMessage Crear(List<Llamada> _llamadas)
        {
            try
            {
                if (_llamadas == null)
                    throw new ArgumentException("La Petición es obligatoria.");

                if (!_llamadas.Any())
                    throw new ArgumentException("La Petición es obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_Llamadas ctrl_Llamadas = new Ctrl_Llamadas(auth);
                List<Llamada> lista_llamadas = ctrl_Llamadas.Agregar(_llamadas);

                return Request.CreateResponse(HttpStatusCode.OK, lista_llamadas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Llamadas/Obtener")]
        public HttpResponseMessage Obtener(string origen, string destino, string contexto, string identificador)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(origen))
                    throw new Exception("El Origen es obligatorio.");
                if (string.IsNullOrWhiteSpace(destino))
                    throw new Exception("El Destino es obligatorio.");
                if (string.IsNullOrWhiteSpace(contexto))
                    throw new Exception("El Contexto es obligatorio.");
                if (string.IsNullOrWhiteSpace(identificador))
                    throw new Exception("El Identificador es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Llamadas ctrl_Llamadas = new Ctrl_Llamadas(auth);
                List<cdr> llamada = ctrl_Llamadas.Obtener(origen, destino, contexto, identificador);             

                Llamada new_llamada = new Llamada();
                List<Llamada> lista_llamadas = (from llamadas in llamada select new_llamada.Convertir(llamadas)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_llamadas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Llamadas/ObtenerPorFecha")]
        public HttpResponseMessage ObtenerPorFecha(string origen, string destino, string contexto, string identificador, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(origen))
                    throw new Exception("El Origen es obligatorio.");
                if (string.IsNullOrWhiteSpace(destino))
                    throw new Exception("El Destino es obligatorio.");
                if (string.IsNullOrWhiteSpace(contexto))
                    throw new Exception("El Contexto es obligatorio.");
                if (string.IsNullOrWhiteSpace(identificador))
                    throw new Exception("El Identificador es obligatorio.");
                if (fecha_inicio == null)
                    throw new Exception("La Fecha de Inicio es obligatoria.");
                if (fecha_fin == null)
                    throw new Exception("La Fecha de Fin es obligatoria.");
                
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Llamadas ctrl_Llamadas = new Ctrl_Llamadas(auth);
                List<cdr> llamada = ctrl_Llamadas.ObtenerPorFecha(origen, destino, contexto, identificador, fecha_inicio, fecha_fin);

                Llamada new_llamada = new Llamada();
                List<Llamada> lista_llamadas = (from llamadas in llamada select new_llamada.Convertir(llamadas)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_llamadas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
    }
}
