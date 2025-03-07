using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.ImpuestosUnidades;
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
    public class ConceptosPagoApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.ConceptosdePago;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_ConceptosPago };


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
                    CodigoOpcion = CodigosPermisos.PosConceptosdePago;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.ConceptosdePago; //Permiso administrativo
                    break;
            }
        }
        #endregion


        #region Consultar
        //GET: api/ConceptosPagoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosPago/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago(auth);

                List<TblConceptosPago> datos = _objeto.Consultar();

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
                            data.StrIdConceptoPago,
                            data.StrDescripcion,
                            data.IntTipoConcepto,
                            data.StrCuentaNIIF,
                            data.StrCuentaPCGA,
                            data.IntValor,
                            data.IntCartera,
                            data.IntActualizaValor,
                            data.IntValidasaldocartera,
                            data.IntOperacion,
                            data.IntComision,
                            data.IdSeguridad
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.StrIdConceptoPago,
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

        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosPago/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago _conceptoPago = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago(auth);
                var resultado = _conceptoPago.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosPago/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago _conceptoPago = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago(auth);
                var resultado = _conceptoPago.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/ConceptosPago/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_ConceptosPago _concepto = new Ctrl_ConceptosPago(auth);

                TblConceptosPago concepto = _concepto.Consultar(codigo);

                var modo_contable = auth.App_Parametros.UsuarioModoContable;

                var resultado = new
                {
                    Codigo = concepto.StrIdConceptoPago,
                    Descripcion = concepto.StrDescripcion,
                    Cuenta = (modo_contable == 0) ? concepto.StrCuentaPCGA : concepto.StrCuentaNIIF,
                    CuentaEquivalente = (modo_contable == 0) ? concepto.StrCuentaNIIF : concepto.StrCuentaPCGA,
                    ActualizaValor = concepto.IntActualizaValor,
                    Valor = concepto.IntValor,
                    SaldoCartera = concepto.IntValidasaldocartera,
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
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/ConceptosPago/Insertar")]
        public HttpResponseMessage Insertar(TblConceptosPago TblConceptosPago)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago(auth);

                TblConceptosPago.StrIdConceptoPago = TblConceptosPago.StrIdConceptoPago.Trim();

                //Guardamos registro
                TblConceptosPago datos = _objeto.Insertar(TblConceptosPago);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrIdConceptoPago,
                        datos.StrDescripcion,
                        datos.IntTipoConcepto,
                        datos.StrCuentaNIIF,
                        datos.StrCuentaPCGA,
                        datos.IntValor,
                        datos.IntCartera,
                        datos.IntActualizaValor,
                        datos.IntValidasaldocartera,
                        datos.IntOperacion,
                        datos.IntComision,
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
        [Route("api/ConceptosPago/Actualizar")]
        public HttpResponseMessage Actualizar(TblConceptosPago TblConceptosPago, string StrIdConceptoPago)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago(auth);

                TblConceptosPago datos = _objeto.Actualizar(TblConceptosPago, StrIdConceptoPago);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrDescripcion,
                        datos.StrIdConceptoPago,
                        datos.IntTipoConcepto,
                        datos.StrCuentaNIIF,
                        datos.StrCuentaPCGA,
                        datos.IntValor,
                        datos.IntCartera,
                        datos.IntActualizaValor,
                        datos.IntValidasaldocartera,
                        datos.IntOperacion,
                        datos.IntComision,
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
        [Route("api/ConceptosPago/Eliminar")]
        public HttpResponseMessage Eliminar(string StrIdConceptoPago)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_ConceptosPago(auth);

                TblConceptosPago datos = _objeto.Consultar(StrIdConceptoPago);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,

                    Datos = new
                    {
                        datos.StrDescripcion,
                        datos.StrIdConceptoPago,
                        datos.IntTipoConcepto,
                        datos.StrCuentaNIIF,
                        datos.StrCuentaPCGA,
                        datos.IntValor,
                        datos.IntCartera,
                        datos.IntActualizaValor,
                        datos.IntValidasaldocartera,
                        datos.IntOperacion,
                        datos.IntComision,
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
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, "No se puede eliminar el concepto de pago porque ya se encuentra asociado");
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
        [Route("Api/ConceptosPago/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código del Concepto de Pago es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_ConceptosPago ctrl_ConceptosPago = new Ctrl_ConceptosPago(auth);
                List<TblConceptosPago> datos = ctrl_ConceptosPago.ConsultarCodigo(codigo);

                List<HGIData.HGIServiciosWeb.ConceptoPago> resultado = (from item in datos select HGIData.HGIServiciosWeb.ConceptoPago.Convertir(item)).ToList();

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




