using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Informes;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Movimientos.Herramientas;
using HGICtrlAdministrativo;
using HGICtrlGeneral;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;
using HGICtrlCrm;
using HGIData.HGIServiciosWeb;


namespace HGIWebApi.ApiControllers
{
    [Route("api/TiposEvento/{action}")]
    public class TiposEventoApiController : ApiController
    {

        //VERIFICAR QUE EXISTA EL CODIGO DE PERMISO
        //En caso de no existir crearlo con el nombre del controlador
        private string CodigoOpcion = CodigosPermisos.CrmTiposCasos;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_TipoEvento };



        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblTiposEvento Objeto)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_TiposEvento _ctrl = new Ctrl_TiposEvento(auth);



                //Guardamos registro
                TblTiposEvento tabla = _ctrl.Insertar(Objeto);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        public HttpResponseMessage Actualizar(TblTiposEvento Objeto)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_TiposEvento _ctrl = new Ctrl_TiposEvento(auth);

                TblTiposEvento tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Eliminar
        [JwtAuthentication]
        [HttpDelete]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage Eliminar(string codigo_ctrl)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_TiposEvento _ctrl = new Ctrl_TiposEvento(auth);
                Ctrl_EventosAlerta _ctrlea = new Ctrl_EventosAlerta(auth);
                Ctrl_ActividadTipoEvento _ctrlate = new Ctrl_ActividadTipoEvento(auth);
                Ctrl_EstadosXTipoEvento _ctrlete = new Ctrl_EstadosXTipoEvento(auth);

                var existe_eventoAlerta = _ctrlea.Consultar(codigo_ctrl);
                var existe_actividadTipoEvento = _ctrlate.Consultar(codigo_ctrl);
                var existe_estadosTipoEvento = _ctrlete.Consultar(codigo_ctrl);

                TblTiposEvento tabla = _ctrl.Consultar(codigo_ctrl);

                if (existe_eventoAlerta != null || existe_actividadTipoEvento != null || existe_estadosTipoEvento != null)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, "Asegúrese de que el registro no tenga eventos de alerta, actividades o estados asociados.");
                }
                else
                {
                    tabla = _ctrl.Eliminar(tabla);
                }

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_TiposEvento _ctrl = new Ctrl_TiposEvento(auth);

                List<TblTiposEvento> datos = _ctrl.Consultar();

                object resultado;

                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(datos)
                };


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_TiposEvento _objeto = new Ctrl_TiposEvento(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_TiposEvento _objeto = new Ctrl_TiposEvento(auth);
                var resultado = _objeto.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de tipos de caso filtrados compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="skip">Cantidad de elementos a ignorar</param>
        /// <param name="take">Cantidad de elementos a obtener</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista con tipos de caso</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto Ctrl_Casos
                Ctrl_TiposEvento _ctrl = new Ctrl_TiposEvento(auth);

                // Consultar datos
                var resultado = _ctrl.ObtenerLista(loadOptions);

                // Devolver resultado
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Consulta lista de tipos de caso sin filtrar compatibles con el control de DevExtreme dxLookup
        /// </summary>
        /// <param name="loadOptions">Opción de carga</param>
        /// <param name="valida_permiso"></param>
        /// <returns>Lista con tipos de caso</returns>
        /// <author>Walter Rodríguez C.</author>
        [JwtAuthentication]
        [HttpGet]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                // Instanciar objeto Ctrl_Casos
                Ctrl_TiposEvento _ctrl = new Ctrl_TiposEvento(auth);

                // Consultar datos
                var resultado = _ctrl.ObtenerLista(loadOptions);

                // Devolver resultado
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        //Convertir
        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblTiposEvento</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblTiposEvento> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdTipo,
                res.StrDescripcion,
                res.IntTipo,
                res.IntControl,
                res.IntValor,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblTiposEvento</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblTiposEvento res)
        {

            object resultado = new
            {
                res.StrIdTipo,
                res.StrDescripcion,
                res.IntTipo,
                res.IntControl,
                res.IntValor,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            };

            return resultado;
        }

        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/TipoEvento/Obtener")]
        public HttpResponseMessage Obtener(string codigo_tipo_evento, string visibilidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tipo_evento))
                    throw new Exception("El Código de Tipo de Evento es obligatorio.");
                if (string.IsNullOrWhiteSpace(visibilidad))
                    throw new Exception("El Código de la Visibilidad es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_TiposEvento ctrl_TiposEvento = new Ctrl_TiposEvento(auth);
                List<TipoEvento> datos = ctrl_TiposEvento.ConsultarLista(codigo_tipo_evento, visibilidad);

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
        [Route("Api/TipoEvento/ObtenerActividades")]
        public HttpResponseMessage ObtenerActividades(string codigo_tipo_evento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_tipo_evento))
                    throw new Exception("El Código del Tipo de Evento es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ActividadTipoEvento ctrl_ActividadTipoEvento = new Ctrl_ActividadTipoEvento(auth);
                List<ActividadesTipoEvento> datos = ctrl_ActividadTipoEvento.ConsultarLista(codigo_tipo_evento);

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
