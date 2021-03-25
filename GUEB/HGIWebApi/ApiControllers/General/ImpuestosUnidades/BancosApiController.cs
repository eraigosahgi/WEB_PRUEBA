using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.ImpuestosUnidades
{
    public class BancosApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Bancos;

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
                    CodigoOpcion = CodigosPermisos.NomBancos;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Bancos; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        //GET: api/BancosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bancos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

                List<TblBancos> datos = _objeto.Consultar();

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
                            data.StrIdBanco,
                            data.StrDescripcion,
                            data.StrCuentaNIIF,
                            data.StrCuentaPCGA,
                            data.StrSucursal,
                            data.StrCCosto,
                            data.StrSubCCosto,
                            data.IntConsecutivo,
                            data.IntIncrementa,
                            data.IntFormatoEgreso,
                            data.IntTipoCuenta,
                            data.IntConsElectronica,
                            data.StrEntidad,
                            data.IntAch,
                            data.StrTercero,
                            data.StrComercioConfigId,
                            data.StrComercioConfigDescrip,
                            data.IdSeguridad
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.StrIdBanco.ToString(),
                        Descripcion = item.StrDescripcion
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

        //GET: api/BancosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Bancos/ConsultarSaldos")]
        public HttpResponseMessage ConsultarSaldos(string id_banco, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

                var datos = _objeto.ConsultarSaldos(id_banco);
               
                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, datos);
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
        [Route("api/Bancos/Insertar")]
        public HttpResponseMessage Insertar(TblBancos TblBancos)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

                //Guardamos registro
                TblBancos datos = _objeto.Insertar(TblBancos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdBanco,
                        datos.StrDescripcion,
                        datos.StrSucursal,
                        datos.StrCCosto,
                        datos.StrSubCCosto,
                        datos.IntConsecutivo,
                        datos.IntIncrementa,
                        datos.IntFormatoEgreso,
                        datos.IntTipoCuenta,
                        datos.IntConsElectronica,
                        datos.StrEntidad,
                        datos.IntAch,
                        datos.StrOficina,
                        datos.StrComercioConfigId,
                        datos.StrComercioConfigDescrip,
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
        [Route("api/Bancos/Actualizar")]
        public HttpResponseMessage Actualizar(TblBancos TblBancos, string StrIdBanco)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

                TblBancos datos = _objeto.Actualizar(TblBancos, StrIdBanco);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdBanco,
                        datos.StrDescripcion,
                        datos.StrSucursal,
                        datos.StrCCosto,
                        datos.StrSubCCosto,
                        datos.IntConsecutivo,
                        datos.IntIncrementa,
                        datos.IntFormatoEgreso,
                        datos.IntTipoCuenta,
                        datos.IntConsElectronica,
                        datos.StrEntidad,
                        datos.IntAch,
                        datos.StrTercero,
                        datos.StrComercioConfigId,
                        datos.StrComercioConfigDescrip,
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
        [Route("api/Bancos/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdBanco)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_Bancos(auth);

                TblBancos datos = _objeto.Consultar(StrIdBanco);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdBanco,
                        datos.StrDescripcion,
                        datos.StrSucursal,
                        datos.StrCCosto,
                        datos.StrSubCCosto,
                        datos.IntConsecutivo,
                        datos.IntIncrementa,
                        datos.IntFormatoEgreso,
                        datos.IntTipoCuenta,
                        datos.IntConsElectronica,
                        datos.StrEntidad,
                        datos.IntAch,
                        datos.StrTercero,
                        datos.StrComercioConfigId,
                        datos.StrComercioConfigDescrip,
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




