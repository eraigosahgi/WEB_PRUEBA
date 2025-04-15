using DevExtreme.AspNet.Mvc;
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

namespace HGIWebApi.ApiControllers.General.ImpuestosUnidades
{
    public class EntidadesFinancierasApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.EntidadesFinancieras;

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 25:
                    CodigoOpcion = CodigosPermisos.NomEntidadesFinancieras;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.EntidadesFinancieras; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        //GET: api/EntidadesFinancierasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EntidadesFinancieras/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);

                List<TblEntidades> datos = _objeto.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,

                        Datos = datos.Select(data => new
                        {
                            data.StrIdEntidad,
                            data.StrDescripcion,
                            data.StrCodigoAch,
                            data.StrCodigoAch1,
                            data.IdSeguridad
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.StrIdEntidad,
                        Descripcion = item.StrDescripcion,
                        item.IdSeguridad
                    });
                }

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }
        }

        /// <summary>
        /// Método para obtener la lista de las Entidades Financieras con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EntidadesFinancieras/ConsultarNew")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de las Entidades Financieras sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EntidadesFinancieras/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Método para obtener la lista de las Entidades Financieras con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EntidadesFinancieras/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);
                var resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de las Entidades Financieras sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EntidadesFinancieras/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);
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
        [Route("api/EntidadesFinancieras/Insertar")]
        public HttpResponseMessage Insertar(TblEntidades TblEntidades)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);

                TblEntidades.StrIdEntidad = TblEntidades.StrIdEntidad.Trim();

                //Guardamos registro
                TblEntidades datos = _objeto.Insertar(TblEntidades);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdEntidad,
                        datos.StrDescripcion,
                        datos.StrCodigoAch,
                        datos.StrCodigoAch1,
                        datos.IdSeguridad

                    }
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
        [Route("api/EntidadesFinancieras/Actualizar")]
        public HttpResponseMessage Actualizar(TblEntidades TblEntidades, string StrIdEntidad)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);

                TblEntidades datos = _objeto.Actualizar(TblEntidades, StrIdEntidad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdEntidad,
                        datos.StrDescripcion,
                        datos.StrCodigoAch,
                        datos.StrCodigoAch1,
                        datos.IdSeguridad
                    }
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
        [Route("api/EntidadesFinancieras/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdEntidad)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_EntidadesFinancieras(auth);

                TblEntidades datos = _objeto.Consultar(StrIdEntidad);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdEntidad,
                        datos.StrDescripcion,
                        datos.StrCodigoAch,
                        datos.StrCodigoAch1,
                        datos.IdSeguridad
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {

                if (e.InnerException != null)
                {
                    if (e.InnerException.InnerException.Message.Contains("The DELETE statement conflicted with the REFERENCE"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar la entidad financiera porque ya se encuentra asociada");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion
    }
}




