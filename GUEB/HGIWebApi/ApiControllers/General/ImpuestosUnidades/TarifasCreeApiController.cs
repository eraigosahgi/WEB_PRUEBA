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
    public class TarifasCreeApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.TarifasCree;

        #region ActualizarPermisoAplicacion
        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 26:
                    CodigoOpcion = CodigosPermisos.PosTarifasCree;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.TarifasCree; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        //GET: api/TarifasCreeApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasCree/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree(auth);

                List<TblTarifasCree> datos = _objeto.Consultar();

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
                            data.IntIdTarifaCree,
                            data.StrDescripcion,
                            data.IntPorTar,
                            data.IdSeguridad
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.IntIdTarifaCree.ToString(),
                        Descripcion = item.StrDescripcion,
                        item.IdSeguridad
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/TarifasCree/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree(auth);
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
        [Route("api/TarifasCree/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree(auth);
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
        [Route("api/TarifasCree/Insertar")]
        public HttpResponseMessage Insertar(TblTarifasCree TblTarifasCree)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree(auth);

                //Guardamos registro
                TblTarifasCree datos = _objeto.Insertar(TblTarifasCree);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.IntIdTarifaCree,
                        datos.StrDescripcion,
                        datos.IntPorTar,
                        datos.IdSeguridad

                    }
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
        [Route("api/TarifasCree/Actualizar")]
        public HttpResponseMessage Actualizar(TblTarifasCree TblTarifasCree, int IntIdTarifaCree)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree(auth);

                TblTarifasCree datos = _objeto.Actualizar(TblTarifasCree, IntIdTarifaCree);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.IntIdTarifaCree,
                        datos.StrDescripcion,
                        datos.IntPorTar,
                        datos.IdSeguridad
                    }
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
        [Route("api/TarifasCree/Eliminar")]
        public HttpResponseMessage Eliminar(int IntIdTarifaCree)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_TarifasCree(auth);

                TblTarifasCree datos = _objeto.Consultar(IntIdTarifaCree);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.IntIdTarifaCree,
                        datos.StrDescripcion,
                        datos.IntPorTar,
                        datos.IdSeguridad
                    }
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
    }
}




