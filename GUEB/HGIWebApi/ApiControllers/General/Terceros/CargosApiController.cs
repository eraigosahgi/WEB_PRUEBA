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
    public class CargosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Cargos;

        #region Consultar
        // GET: api/CargosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Cargos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Cargos _objeto = new HGICtrlGeneral.Terceros.Ctrl_Cargos(auth);

                List<TblCargos> datos = _objeto.Consultar();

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
                            d.StrIdCargo,
                            d.StrNombre,
                            d.TxtFunciones,
                            d.TxtPerfil,
                            d.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.StrIdCargo,
                        Descripcion = d.StrNombre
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
        [Route("api/Cargos/ObtenerLista")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_Cargos _objeto = new HGICtrlGeneral.Terceros.Ctrl_Cargos(auth);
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
        [Route("api/Cargos/ObtenerLista")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_Cargos _objeto = new HGICtrlGeneral.Terceros.Ctrl_Cargos(auth);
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
        [Route("api/Cargos/Insertar")]
        public HttpResponseMessage Insertar(TblCargos TblCargos)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Cargos _Cargos = new Ctrl_Cargos(auth);

                //Guardamos registro
                TblCargos TblCargo = _Cargos.Insertar(TblCargos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblCargos.IdSeguridad,
                        TblCargos.StrIdCargo,
                        TblCargos.StrNombre,
                        TblCargos.TxtFunciones,
                        TblCargos.TxtPerfil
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
        /// <summary>
        /// Método para actualizar cargos.
        /// </summary>
        /// <param name="TblCargos"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Cargos/Actualizar")]
        public HttpResponseMessage Actualizar(TblCargos TblCargos)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Cargos _objeto = new Ctrl_Cargos(auth);

                TblCargos datos = _objeto.Actualizar(TblCargos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.StrIdCargo,
                        datos.StrNombre,
                        datos.TxtFunciones,
                        datos.TxtPerfil,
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
        /// <summary>
        /// Método para eliminar cargos.
        /// </summary>
        /// <param name="StrIdCargo">ID del cargo a eliminar</param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/Cargos/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdCargo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Cargos _objeto = new Ctrl_Cargos(auth);

                TblCargos datos = _objeto.Consultar(StrIdCargo);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.StrIdCargo,
                        datos.StrNombre,
                        datos.TxtFunciones,
                        datos.TxtPerfil,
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
