using HGICtrlCrm.Gestion_Comercial;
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

namespace HGIWebApi.ApiControllers.Crm.Gestion_Comercial
{
    public class OportunidadesEntradasApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Smart_OportunidadesEntradas };

        #region Servicios Web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/OportunidadesEntradas/Crear")]
        public HttpResponseMessage Crear(List<OportunidadesEntradas> datos_registros)
        {
            try
            {
                if (datos_registros == null)
                    throw new ArgumentException("La petición se encuentra vacía.");
                if (!datos_registros.Any())
                    throw new ArgumentException("La Petición se encuentra vacía.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_OportunidadesEntradas ctrl_OportunidadesEntradas = new Ctrl_OportunidadesEntradas(auth);
                List<OportunidadesEntradas> lista_registros = ctrl_OportunidadesEntradas.Agregar(datos_registros);

                return Request.CreateResponse(HttpStatusCode.OK, lista_registros);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.creacion);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        [Route("Api/OportunidadesEntradas/ObtenerDetalles")]
        public HttpResponseMessage ObtenerDetalles(string codigo_entrada, string codigo_oportunidad, string codigo_vendedor,
            string codigo_interes, string codigo_marca, string codigo_fuente, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_entrada))
                    throw new Exception("El Código de la Entrada es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_interes))
                    throw new Exception("El Código del Interés es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_marca))
                    throw new Exception("El Código de la Marca es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_fuente))
                    throw new Exception("El Código de la Fuente es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesEntradas ctrl_OportunidadesEntradas = new Ctrl_OportunidadesEntradas(auth);
                List<OportunidadesEntradas> lista_entradas = ctrl_OportunidadesEntradas.ObtenerDetalles(codigo_entrada, codigo_oportunidad, codigo_vendedor, codigo_interes, codigo_marca, codigo_fuente, fecha_inicio, fecha_fin);

                return Request.CreateResponse(HttpStatusCode.OK, lista_entradas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/OportunidadesEntradas/ObtenerResumenFiltro")]
        public HttpResponseMessage ObtenerResumenFiltro(string filtro_busqueda)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtro_busqueda))
                    throw new Exception("Filtro de búsqueda inválido.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesEntradas ctrl_OportunidadesEntradas = new Ctrl_OportunidadesEntradas(auth);
                List<ResumenMaestros> lista_busqueda_filtro = ctrl_OportunidadesEntradas.ObtenerResumenFiltro(filtro_busqueda);

                return Request.CreateResponse(HttpStatusCode.OK, lista_busqueda_filtro);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/OportunidadesEntradas/Obtener")]
        public HttpResponseMessage Obtener(string codigo_oportunidad, string codigo_vendedor,
            string codigo_interes, string codigo_marca, string codigo_fuente, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_oportunidad))
                    throw new Exception("El Código de la Oportunidad es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_vendedor))
                    throw new Exception("El Código del Vendedor es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_interes))
                    throw new Exception("El Código del Interés es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_marca))
                    throw new Exception("El Código de la Marca es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_fuente))
                    throw new Exception("El Código de la Fuente es obligatorio.");


                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesEntradas ctrl_OportunidadesEntradas = new Ctrl_OportunidadesEntradas(auth);
                List<TblOportunidadesEntradas> entrada = ctrl_OportunidadesEntradas.ConsultarLista(codigo_oportunidad, codigo_vendedor, codigo_interes, codigo_marca, codigo_fuente, fecha_inicio, fecha_fin);

                OportunidadesEntradas new_OpertunidadesEntradas = new OportunidadesEntradas();
                List<OportunidadesEntradas> lista_entradas = (from entradas in entrada select new_OpertunidadesEntradas.Convertir(entradas)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_entradas);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/OportunidadesEntradas/ObtenerDetallada")]
        public HttpResponseMessage ObtenerDetallada(string codigo_entrada)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_entrada))
                    throw new Exception("El Código de la Entrada es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_OportunidadesEntradas ctrl_OportunidadesEntradas = new Ctrl_OportunidadesEntradas(auth);
                List<OportunidadesEntradasDetallada> lista_entradas = ctrl_OportunidadesEntradas.ObtenerDetallada(codigo_entrada);

                return Request.CreateResponse(HttpStatusCode.OK, lista_entradas);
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
