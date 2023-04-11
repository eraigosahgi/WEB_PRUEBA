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
    public class BodegasApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Bodegas;


        #region Consultar
        // GET: api/BodegasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                List<TblBodegas> Bodegas = _bodega.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = Bodegas.Select(d => new
                        {
                            d.IntIdBodega,
                            d.StrBodega,
                            d.StrDireccion,
                            d.StrTelefono,
                            d.StrResponsable,
                            d.StrTercero,
                            d.IntEstado,
                            d.IntListaPrecio,

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Bodegas.Select(d => new
                    {
                        Codigo = d.IntIdBodega,
                        Descripcion = d.StrBodega,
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
        /// Metodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
            
                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions,true);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                var resultado = _bodega.Obtener(loadOptions,false);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region ConsultarCodigo
        // GET: api/BodegasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bodegas/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_bodega)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Bodegas _bodega = new Ctrl_Bodegas(auth);

                TblBodegas bodega = _bodega.Consultar(codigo_bodega);
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        bodega.IntIdBodega,
                        bodega.StrBodega,
                        bodega.StrDireccion,
                        bodega.StrTelefono,
                        bodega.StrResponsable,
                        bodega.StrTercero,
                        bodega.IntEstado,
                        bodega.IntListaPrecio,
                        

                    }
                };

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

        #endregion

        #region Insertar

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Bodegas/Insertar")]
        public HttpResponseMessage Insertar(TblBodegas TblBodegas)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Bodegas _objeto = new Ctrl_Bodegas(auth);

                //Guardamos registro
                TblBodegas datos = _objeto.Insertar(TblBodegas);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntIdBodega,
                        datos.StrBodega,
                        datos.StrDireccion,
                        datos.StrTelefono,
                        datos.StrResponsable,
                        datos.StrTercero,
                        datos.IntEstado,
                        datos.IntListaPrecio,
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
        [Route("api/Bodegas/Actualizar")]
        public HttpResponseMessage Actualizar(TblBodegas TblBodegas)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Bodegas _objeto = new Ctrl_Bodegas(auth);

                TblBodegas datos = _objeto.Actualizar(TblBodegas);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntIdBodega,
                        datos.StrBodega,
                        datos.StrDireccion,
                        datos.StrTelefono,
                        datos.StrResponsable,
                        datos.StrTercero,
                        datos.IntEstado,
                        datos.IntListaPrecio,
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
        [Route("api/Bodegas/Eliminar")]
        public HttpResponseMessage Eliminar(string IntIdBodega)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Bodegas _objeto = new Ctrl_Bodegas(auth);

                TblBodegas datos = _objeto.Consultar(IntIdBodega);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntIdBodega,
                        datos.StrBodega,
                        datos.StrDireccion,
                        datos.StrTelefono,
                        datos.StrResponsable,
                        datos.StrTercero,
                        datos.IntEstado,
                        datos.IntListaPrecio,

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
