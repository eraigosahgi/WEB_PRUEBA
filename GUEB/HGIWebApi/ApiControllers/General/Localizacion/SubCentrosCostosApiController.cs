using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Localizacion;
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

namespace HGIWebApi.ApiControllers.General.Localizacion
{
    public class SubCentrosCostosApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.SubCentrosCosto;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_SubCentrosCostos, CodigosPermisosWS.Nomina_SubCentrosCostos, CodigosPermisosWS.Contable_SubCentrosCostos };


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
                    CodigoOpcion = CodigosPermisos.NomSubCentrosCosto;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.SubCentrosCosto; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        [Route("api/SubCentrosCostos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_SubcentrosCostos _ciudad = new Ctrl_SubcentrosCostos(auth);

                List<TblSubCCosto> datos = _ciudad.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(d => new
                        {
                            d.IdSeguridad,
                            d.StrIdSubCCosto,
                            d.StrDescripcion,
                            d.IntEstado,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.StrIdSubCCosto,
                        Descripcion = d.StrDescripcion,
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

        // GET: api/SubCentrosCostosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/SubCentrosCostos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_objeto, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_SubcentrosCostos _consulta = new Ctrl_SubcentrosCostos(auth);

                TblSubCCosto objeto = _consulta.Consultar(codigo_objeto);

                object resultado;


                resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        objeto.IdSeguridad,
                        objeto.StrIdSubCCosto,
                        objeto.StrDescripcion,
                        objeto.IntEstado,
                    }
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

        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/SubCentrosCostos/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_SubcentrosCostos _sCcosto = new Ctrl_SubcentrosCostos(auth);

                var resultado = _sCcosto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/SubCentrosCostos/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_SubcentrosCostos _sCcosto = new Ctrl_SubcentrosCostos(auth);

                var resultado = _sCcosto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/SubCentrosCostos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_SubcentrosCostos _sCcosto = new Ctrl_SubcentrosCostos(auth);

                var resultado = _sCcosto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/SubCentrosCostos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_SubcentrosCostos _sCcosto = new Ctrl_SubcentrosCostos(auth);

                var resultado = _sCcosto.Obtener(loadOptions);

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
        [Route("api/SubCentrosCostos/Insertar")]
        public HttpResponseMessage Insertar(TblSubCCosto TblSubCCosto)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_SubcentrosCostos _objeto = new Ctrl_SubcentrosCostos(auth);

                TblSubCCosto.StrIdSubCCosto = TblSubCCosto.StrIdSubCCosto.Trim();

                //Guardamos registro
                TblSubCCosto datos = _objeto.Insertar(TblSubCCosto);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdSubCCosto,
                        datos.StrDescripcion,
                        datos.IntEstado,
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
        [Route("api/SubCentrosCostos/Actualizar")]
        public HttpResponseMessage Actualizar(TblSubCCosto TblSubCCosto, string codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_SubcentrosCostos _objeto = new Ctrl_SubcentrosCostos(auth);

                TblSubCCosto datos = _objeto.Actualizar(TblSubCCosto, codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdSubCCosto,
                        datos.StrDescripcion,
                        datos.IntEstado,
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
        [Route("api/SubCentrosCostos/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_SubcentrosCostos _objeto = new Ctrl_SubcentrosCostos(auth);

                TblSubCCosto datos = _objeto.Consultar(codigo);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IdSeguridad,
                        datos.StrIdSubCCosto,
                        datos.StrDescripcion,
                        datos.IntEstado,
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el subcentro de costo porque ya se encuentra asociado");
                    }
                }
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        #endregion

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/SubCentrosCostos/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del SubCentro de Costo es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_SubcentrosCostos ctrl_SubcentrosCostos = new Ctrl_SubcentrosCostos(auth);
                List<TblSubCCosto> datos = ctrl_SubcentrosCostos.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.SubCentroCosto> resultado = (from item in datos select HGIData.HGIServiciosWeb.SubCentroCosto.Convertir(item)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
