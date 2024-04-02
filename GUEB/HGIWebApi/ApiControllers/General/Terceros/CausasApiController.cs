using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Causas/{action}")]
    public class CausasApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Causas;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 27:
                    CodigoOpcion = CodigosPermisos.CausasCrm;//Permiso CRM
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Causas; //Permiso administrativo
                    break;
            }
        }

        #region Consultar
        // GET: api/CausasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Causas/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Causas _objeto = new HGICtrlGeneral.Terceros.Ctrl_Causas(auth);

                List<int> tipos = new List<int>() { 0, 3 };
                List<TblCausas> datos = _objeto.Consultar(tipos);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Edicion = auth.App_Edicion_Codigo,

                        Datos = datos.Select(d => new
                        {
                            d.StrIdCausa,
                            d.StrDescripcion,
                            d.IntTipo,
                            d.IntEstado,
                            d.IntVisibilidad,
                            d.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.StrIdCausa,
                        Descripcion = d.StrDescripcion,
                        Tipo = d.IntTipo
                    });

                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }


        }

        /// <summary>
        /// Método para obtener la lista de Causas de Retiros con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Causas/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_Causas _objeto = new HGICtrlGeneral.Terceros.Ctrl_Causas(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de Causas de Retiros sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Causas/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_Causas _objeto = new HGICtrlGeneral.Terceros.Ctrl_Causas(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblCausas Objeto)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Causas _ctrl = new Ctrl_Causas(auth);


                //Guardamos registro
                TblCausas tabla = _ctrl.Insertar(Objeto);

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
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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
        public HttpResponseMessage Actualizar(TblCausas Objeto)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Causas _ctrl = new Ctrl_Causas(auth);

                TblCausas tabla = _ctrl.Actualizar(Objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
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
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Causas _ctrl = new Ctrl_Causas(auth);

                TblCausas tabla = _ctrl.Consultar(codigo_ctrl);

                tabla = _ctrl.Eliminar(tabla);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(tabla)
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Convertir
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblActividades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblCausas> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdCausa,
                res.StrDescripcion,
                res.IntTipo,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblActividades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblCausas res)
        {

            object resultado = new
            {
                res.StrIdCausa,
                res.StrDescripcion,
                res.IntTipo,
                res.IntEstado,
                res.IntVisibilidad,
                res.IdSeguridad,
            };

            return resultado;
        }
        #endregion
    }
}
