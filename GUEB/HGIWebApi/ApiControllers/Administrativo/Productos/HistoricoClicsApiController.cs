using HGICtrlAdministrativo.Productos;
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

namespace HGIWebApi.ApiControllers.Administrativo.Productos
{
    public class HistoricoClicsApiController : ApiController
    {
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Smart_HistoricoClics };

        #region Servicios web
        [JwtAuthentication]
        [HttpPost]
        [Route("Api/HistoricoClics/Crear")]
        public HttpResponseMessage Crear(List<HistoricoClics> datos)
        {
            try
            {
                if (datos == null)
                    throw new Exception(string.Format("Los Datos son Obligatorios."));
                if (datos.Count() == 0)
                    throw new Exception(string.Format("Los Datos se encuentran Vacios."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                List<HistoricoClics> registros_retorno = ctrl_HistoricoClics.Agregar(datos);

                return Request.CreateResponse(HttpStatusCode.OK, registros_retorno);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpPut]
        [Route("Api/HistoricoClics/ActualizarDatosInforme")]
        public HttpResponseMessage ActualizarDatosInforme(string codigo_producto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es Obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                List<HistoricoClics> registros_retorno = ctrl_HistoricoClics.ActualizarDatosInforme(codigo_producto, auth.App_Parametros.UsuarioNombre);

                return Request.CreateResponse(HttpStatusCode.OK, registros_retorno);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/HistoricoClics/ValidaConsultaUsuario")]
        public HttpResponseMessage ValidaConsultaUsuario(string codigo_usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_usuario))
                    throw new Exception("El Código del Usuario es Obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                bool respuesta = ctrl_HistoricoClics.ValidaConsultaUsuario(codigo_usuario);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/HistoricoClics/Obtener")]
        public HttpResponseMessage Obtener(string codigo_producto, string codigo_usuario, bool filtro_fecha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es Obligatorio.");

                if (string.IsNullOrWhiteSpace(codigo_usuario))
                    throw new Exception("El Código del Usuario es Obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                List<HistoricoClics> lista_clics = ctrl_HistoricoClics.ConsultarLista(codigo_producto, codigo_usuario, filtro_fecha);


                return Request.CreateResponse(HttpStatusCode.OK, lista_clics);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/HistoricoClics/ObtenerPorFechas")]
        public HttpResponseMessage ObtenerPorFechas(string codigo_producto, string codigo_usuario, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es Obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_usuario))
                    throw new Exception("El Código del Usuario es Obligatorio.");
                if (fecha_inicio > fecha_fin)
                    throw new Exception("La Fecha Inicial debe ser menor que la Fecha Final.");
                if (fecha_inicio == null)
                    throw new Exception("La Fecha de Inicio es Oblitaroria.");
                if (fecha_fin == null)
                    throw new Exception("La Fecha de Fin es Obligatoria.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                List<HistoricoClics> lista_clics = ctrl_HistoricoClics.ConsultarPorFechas(codigo_producto, codigo_usuario, fecha_inicio, fecha_fin);

                return Request.CreateResponse(HttpStatusCode.OK, lista_clics);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/HistoricoClics/ObtenerDemandaUsuarios")]
        public HttpResponseMessage ObtenerDemandaUsuarios(DateTime fecha_corte, string codigo_usuario, string consultas_minimas, string tipo_usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_usuario))
                    throw new Exception("El Código del Usuario es Obligatorio.");
                if (fecha_corte == null)
                    throw new Exception("La Fecha de Corte es Obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                List<AnalisisDemanda> lista_clics = ctrl_HistoricoClics.ConsultarDemandaUsuarios(fecha_corte, codigo_usuario, consultas_minimas, tipo_usuario);

                return Request.CreateResponse(HttpStatusCode.OK, lista_clics);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/HistoricoClics/ObtenerDemandaProductos")]
        public HttpResponseMessage ObtenerDemandaProductos(string codigo_producto, string consultas_minimas, string criticidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_producto))
                    throw new Exception("El Código del Producto es obligatorio.");
                if (string.IsNullOrWhiteSpace(criticidad))
                    throw new Exception("La Calificaicón es Obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Insertar, User);

                Ctrl_HistoricoClics ctrl_HistoricoClics = new Ctrl_HistoricoClics(auth);
                List<AnalisisDemanda> lista_clics = ctrl_HistoricoClics.ConsultarDemandaProductos(codigo_producto, consultas_minimas, criticidad);

                return Request.CreateResponse(HttpStatusCode.OK, lista_clics);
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
