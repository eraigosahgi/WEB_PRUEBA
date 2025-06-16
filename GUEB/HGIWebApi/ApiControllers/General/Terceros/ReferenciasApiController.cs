using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Movimientos;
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
using static HGICtrlGeneral.Terceros.Ctrl_Referencias;

namespace HGIWebApi.ApiControllers
{
    [Route("api/Referencias/{action}")]
    public class ReferenciasApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Referencias;

        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {

                case 27:
                    CodigoOpcion = CodigosPermisos.CrmReferenciasCasos;//Permiso CRM
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Referencias; //Permiso administrativo
                    break;
            }
        }

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        public HttpResponseMessage Insertar(TblReferencias Objeto)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Referencias _ctrl = new Ctrl_Referencias(auth);


                //Guardamos registro
                TblReferencias tabla = _ctrl.Insertar(Objeto);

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
        public HttpResponseMessage Actualizar(TblReferencias Objeto)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Referencias _ctrl = new Ctrl_Referencias(auth);

                TblReferencias tabla = _ctrl.Actualizar(Objeto);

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
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Referencias _ctrl = new Ctrl_Referencias(auth);

                TblReferencias tabla = _ctrl.Consultar(codigo_ctrl);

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
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Consultar
        // GET: api/ReferenciasApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Referencias/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.Terceros.Ctrl_Referencias _objeto = new HGICtrlGeneral.Terceros.Ctrl_Referencias(auth);

                List<TblReferencias> datos = _objeto.Consultar();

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
                            d.StrIdReferencia,
                            d.StrDescripcion,
                            d.StrMarca,
                            d.StrModelo,
                            d.StrSerie,
                            d.StrMotor,
                            d.StrChasis,
                            d.StrCapacidad,
                            d.StrMastil,
                            d.DatFecha,
                            d.StrProveedor,
                            d.IntValidacion,
                            d.StrTipoCombustible,
                            d.IntControl,
                            d.IntControlActual,
                            d.IntControlMes,
                            d.DatFechaControl,
                            d.StrLinea,
                            d.StrAnoFab,
                            d.DatFecha1,
                            d.DatFecha2,
                            d.DatFecha3,
                            d.DatFecha4,
                            d.IntMarcado,
                            d.IdSeguridad

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.StrIdReferencia,
                        Descripcion = d.StrDescripcion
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Referencias/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(string tercero)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                List<ResultadoReferencia> resultado = new List<ResultadoReferencia>();

                if (auth.Empresa_Identificacion.Equals("811021438") || auth.Empresa_Identificacion.Equals("8888"))
                {
                    HGICtrlGeneral.Terceros.Ctrl_Referencias _objeto = new HGICtrlGeneral.Terceros.Ctrl_Referencias(auth);
                    resultado = _objeto.ConsultarXTercero(tercero);

                    bool yaExisteReferenciaCero = resultado.Any(x => x.StrIdReferencia == "0");

                    if (!yaExisteReferenciaCero)
                    {
                        ResultadoReferencia referencia = new ResultadoReferencia()
                        {
                            StrIdReferencia = "0",
                            StrDescripcion = "GENERAL"
                        };
                        resultado.Add(referencia);
                    }

                    resultado = resultado.OrderBy(x => x.StrIdReferencia).ToList();
                }
                else
                {
                    HGICtrlGeneral.Terceros.Ctrl_Referencias _objeto = new HGICtrlGeneral.Terceros.Ctrl_Referencias(auth);
                    resultado = _objeto.ConsultarSinTercero();
                }
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Métodos para obtener listas
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Referencias/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                LoadResult resultado = null;

                HGICtrlGeneral.Terceros.Ctrl_Referencias _objeto = new HGICtrlGeneral.Terceros.Ctrl_Referencias(auth);
                resultado = _objeto.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Referencias/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.Terceros.Ctrl_Referencias _objeto = new HGICtrlGeneral.Terceros.Ctrl_Referencias(auth);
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
        [Route("api/Referencias/ValidaContrato")]
        public HttpResponseMessage ValidaContrato(string codigo_tercero, string codigo_referencia, bool valida_permiso = false)
        {
            try
            {
                // Obtener datos de autenticación
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Referencias _ctrlRef = new Ctrl_Referencias(auth);
                var referencia_valida = _ctrlRef.TerceroReferenciaValida(codigo_tercero, codigo_referencia);

                if (!referencia_valida)
                {
                    throw new ApplicationException("Tercero Referencia Invalido.");
                }

                // Devolver resultados
                return Request.CreateResponse(HttpStatusCode.OK, referencia_valida);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        #endregion

        #region Convertir
        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblActividades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblReferencias> result)
        {

            object resultado = result.Select(res => new
            {
                res.StrIdReferencia,
                res.StrDescripcion,
                res.StrMarca,
                res.StrModelo,
                res.StrSerie,
                res.StrMotor,
                res.StrChasis,
                res.StrCapacidad,
                res.StrMastil,
                res.DatFecha,
                res.StrProveedor,
                res.IntValidacion,
                res.StrTipoCombustible,
                res.IntControl,
                res.IntControlActual,
                res.IntControlMes,
                res.DatFechaControl,
                res.StrLinea,
                res.StrAnoFab,
                res.DatFecha1,
                res.DatFecha2,
                res.DatFecha3,
                res.DatFecha4,
                res.IntMarcado,
                res.IdSeguridad,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblActividades</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblReferencias res)
        {

            object resultado = new
            {
                res.StrIdReferencia,
                res.StrDescripcion,
                res.StrMarca,
                res.StrModelo,
                res.StrSerie,
                res.StrMotor,
                res.StrChasis,
                res.StrCapacidad,
                res.StrMastil,
                res.DatFecha,
                res.StrProveedor,
                res.IntValidacion,
                res.StrTipoCombustible,
                res.IntControl,
                res.IntControlActual,
                res.IntControlMes,
                res.DatFechaControl,
                res.StrLinea,
                res.StrAnoFab,
                res.DatFecha1,
                res.DatFecha2,
                res.DatFecha3,
                res.DatFecha4,
                res.IntMarcado,
                res.IdSeguridad,
            };

            return resultado;
        }
        #endregion
    }
}
