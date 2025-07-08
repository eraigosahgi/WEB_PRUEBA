using HGICtrlNomina.Novedades;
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

namespace HGIWebApi.ApiControllers.Nomina.Novedades
{
    public class NovedadesGController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Nomina_Novedades};

        #region Servicios Web 
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/Novedades/CrearNovedadesGenerales")]
        public HttpResponseMessage CrearNovedadesGenerales(List<Novedad> novedades)
        {
            try
            {
                if (novedades == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (novedades.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_NovedadesG ctrl_NovedadesG = new Ctrl_NovedadesG(auth);
                List<Novedad> novedades_generales_procesadas = ctrl_NovedadesG.Agregar(novedades);

                return Request.CreateResponse(HttpStatusCode.OK, novedades_generales_procesadas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/Novedades/ActualizarNovedadesGenerales")]
        public HttpResponseMessage ActualizarNovedadesGenerales(List<Novedad> novedades)
        {
            try
            {
                if (novedades == null)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));
                if (novedades.Count() == 0)
                    throw new ArgumentException(string.Format("La petición se encuentra vacía."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Actualizar, User);

                Ctrl_NovedadesG ctrl_NovedadesG = new Ctrl_NovedadesG(auth);
                List<Novedad> novedad_periodo_procesadas = ctrl_NovedadesG.Actualizar(novedades);

                return Request.CreateResponse(HttpStatusCode.OK, novedad_periodo_procesadas);

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.actualizacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Novedades/ObtenerNovedadesGenerales")]
        public HttpResponseMessage ObtenerNovedadesGenerales(string ano, string periodo, string concepto, string empleado, string sucursal, string centro_costo, string subcentro_costo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ano))
                    throw new Exception("El Año es obligatorio.");
                if (string.IsNullOrWhiteSpace(periodo))
                    throw new Exception("El Periodo es obligatorio.");
                if (string.IsNullOrWhiteSpace(concepto))
                    throw new Exception("El Concepto es obligatorio.");
                if (string.IsNullOrWhiteSpace(empleado))
                    throw new Exception("El Empleado es obligatorio.");
                if (string.IsNullOrWhiteSpace(sucursal))
                    throw new Exception("La Sucursal es obligatoria.");
                if (string.IsNullOrWhiteSpace(centro_costo))
                    throw new Exception("El Centro de Costo es obligatorio.");
                if (string.IsNullOrWhiteSpace(subcentro_costo))
                    throw new Exception("El Subcentro de Costo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_NovedadesG ctrl_NovedadesG = new Ctrl_NovedadesG(auth);
                List<TblNovedadesG> novedades_generales = ctrl_NovedadesG.ConsultarLista(ano, periodo, concepto, empleado, sucursal, centro_costo, subcentro_costo);
              
                List<Novedad> lista_novedades = (from novedad in novedades_generales select ctrl_NovedadesG.Convertir(novedad)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_novedades);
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
