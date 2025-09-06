using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlGeneral.Terceros;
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
    public class FormasPagoApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.FormasdePago;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_FormasPago, CodigosPermisosWS.Nomina_FormasPago };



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
                    CodigoOpcion = CodigosPermisos.PosFormasdePago;//Permiso POS
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomFormasdePago;//Permiso Nomina
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.FormasdePago; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        // GET: api/FormasPagoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                List<TblFormasdePago> datos = _objeto.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(item => new
                        {
                            item.StrCodigoDIAN,
                            item.StrDescripcion,
                            IntComision = item.IntComision,
                            item.IntConsulta,
                            item.IntDescuento,
                            item.IntFpGrupo,
                            item.IntFpPuntosColombia,
                            item.IntIdFormaPago,
                            item.IntPos,
                            IntRetencion = item.IntRetencion,
                            item.StrIdBancoFPago
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.IntIdFormaPago.ToString(),
                        Descripcion = item.StrDescripcion,
                        Banco = item.StrIdBancoFPago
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
        /// Consultar fomas de pago activas
        /// </summary>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarActivas")]
        public HttpResponseMessage ConsultarActivas(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                List<TblFormasdePago> datos = _objeto.Consultar().Where(x => x.IntConsulta == 1).ToList();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(item => new
                        {
                            item.StrCodigoDIAN,
                            item.StrDescripcion,
                            item.IntComision,
                            item.IntConsulta,
                            item.IntDescuento,
                            item.IntFpGrupo,
                            item.IntFpPuntosColombia,
                            item.IntIdFormaPago,
                            item.IntPos,
                            item.IntRetencion,
                            item.StrIdBancoFPago
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.IntIdFormaPago.ToString(),
                        Descripcion = item.StrDescripcion,
                        Banco = item.StrIdBancoFPago,
                        Grupo = item.IntFpGrupo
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
        /// Consultar fomas de pago activas
        /// </summary>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarActivasEfectivo")]
        public HttpResponseMessage ConsultarActivasEfectivo(bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                List<TblFormasdePago> datos = _objeto.ConsultarActivasEfectivo()
;

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(item => new
                        {
                            item.StrCodigoDIAN,
                            item.StrDescripcion,
                            item.IntComision,
                            item.IntConsulta,
                            item.IntDescuento,
                            item.IntFpGrupo,
                            item.IntFpPuntosColombia,
                            item.IntIdFormaPago,
                            item.IntPos,
                            item.IntRetencion,
                            item.StrIdBancoFPago
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.IntIdFormaPago.ToString(),
                        Descripcion = item.StrDescripcion,
                        Banco = item.StrIdBancoFPago,
                        Grupo = item.IntFpGrupo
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
        /// Consultar fomas de pago activas con cupo tercero
        /// </summary>
        /// <param name="valida_permiso"></param>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarActivasTercero")]
        public HttpResponseMessage ConsultarActivasTercero(string tercero, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_FormasPago _objeto = new Ctrl_FormasPago(auth);

                decimal cupo_dispo = 0;
                int NoBloqueaxCupo = 0;

                List<TblFormasdePago> datos = null;

                if (!string.IsNullOrWhiteSpace(tercero))
                {
                    Ctrl_Terceros _tercero = new Ctrl_Terceros(auth);
                    TblTerceros tercero_obj = _tercero.ConsultarPorCodigo(tercero);

                    tercero_obj.IntCupo = tercero_obj.IntCupo == null ? 0 : tercero_obj.IntCupo.Value;

                    Cl_FuncionesDocErp _cl_docerp = new Cl_FuncionesDocErp(auth);
                    cupo_dispo = _cl_docerp.ValidaTerceroPuntoVenta(tercero, tercero_obj.IntCupo.Value);
                    NoBloqueaxCupo = tercero_obj.IntNoBloqueaxCupo;

                    if (cupo_dispo > 0 || NoBloqueaxCupo == 1)
                    {
                        datos = _objeto.Consultar().Where(x => x.IntConsulta == 1).ToList();
                    }
                    else
                    {
                        datos = _objeto.Consultar().Where(x => x.IntConsulta == 1 && x.IntFpGrupo != 5).ToList();
                    }
                }
                else
                {
                    datos = _objeto.Consultar().Where(x => x.IntConsulta == 1).ToList();
                }

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(item => new
                        {
                            item.StrCodigoDIAN,
                            item.StrDescripcion,
                            item.IntComision,
                            item.IntConsulta,
                            item.IntDescuento,
                            item.IntFpGrupo,
                            item.IntFpPuntosColombia,
                            item.IntIdFormaPago,
                            item.IntPos,
                            item.IntRetencion,
                            item.StrIdBancoFPago
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(item => new
                    {
                        Codigo = item.IntIdFormaPago.ToString(),
                        Descripcion = item.StrDescripcion,
                        Banco = item.StrIdBancoFPago,
                        Grupo = item.IntFpGrupo,
                        cupo_dispo,
                        NoBloqueaxCupo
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
		/// Método para obtener la lista de Formas de Pago con paginación.
		/// </summary>
		/// <returns></returns>
		[JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _formaPago = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);
                var resultado = _formaPago.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
		/// Método para obtener la lista de Formas de Pago sin paginación.
		/// </summary>
		/// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _formaPago = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);
                var resultado = _formaPago.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/FormasPagoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(short codigo_objeto, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                TblFormasdePago datos = _objeto.Consultar(codigo_objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntComision,
                        datos.IntConsulta,
                        datos.IntDescuento,
                        datos.IntFpGrupo,
                        datos.IntFpPuntosColombia,
                        IntIdFormaPago = datos.IntIdFormaPago.ToString(),
                        datos.IntPos,
                        datos.IntRetencion,
                        datos.StrCodigoDIAN,
                        datos.StrDescripcion,
                        datos.StrIdBancoFPago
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarPorCodigoActivas")]
        public HttpResponseMessage ConsultarPorCodigoActivas(short codigo_objeto, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                TblFormasdePago datos = _objeto.ConsultarActivas(codigo_objeto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntComision,
                        datos.IntConsulta,
                        datos.IntDescuento,
                        datos.IntFpGrupo,
                        datos.IntFpPuntosColombia,
                        IntIdFormaPago = datos.IntIdFormaPago.ToString(),
                        datos.IntPos,
                        datos.IntRetencion,
                        datos.StrCodigoDIAN,
                        datos.StrDescripcion,
                        datos.StrIdBancoFPago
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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/FormasPago/ConsultarPorCodigoActivasTercero")]
        public HttpResponseMessage ConsultarPorCodigoActivasTercero(short codigo_objeto, string tercero, bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                decimal cupo_dispo = 0;
                int NoBloqueaxCupo = 0;

                TblFormasdePago datos = null;

                if (!string.IsNullOrWhiteSpace(tercero))
                {
                    Ctrl_Terceros _tercero = new Ctrl_Terceros(auth);
                    TblTerceros tercero_obj = _tercero.ConsultarPorCodigo(tercero);

                    Cl_FuncionesDocErp _cl_docerp = new Cl_FuncionesDocErp(auth);
                    cupo_dispo = _cl_docerp.ValidaTerceroPuntoVenta(tercero, tercero_obj.IntCupo.Value);
                    NoBloqueaxCupo = tercero_obj.IntNoBloqueaxCupo;

                    if (cupo_dispo > 0 || NoBloqueaxCupo == 1)
                    {
                        datos = _objeto.ConsultarActivas(codigo_objeto);
                    }
                    else
                    {
                        datos = _objeto.ConsultarActivasTercero(codigo_objeto);
                    }
                }
                else
                {
                    datos = _objeto.ConsultarActivas(codigo_objeto);
                }

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    cupo_dispo,
                    NoBloqueaxCupo,
                    Datos = new
                    {
                        datos.IntComision,
                        datos.IntConsulta,
                        datos.IntDescuento,
                        datos.IntFpGrupo,
                        datos.IntFpPuntosColombia,
                        IntIdFormaPago = datos.IntIdFormaPago.ToString(),
                        datos.IntPos,
                        datos.IntRetencion,
                        datos.StrCodigoDIAN,
                        datos.StrDescripcion,
                        datos.StrIdBancoFPago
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

        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/FormasPago/Insertar")]
        public HttpResponseMessage Insertar(TblFormasdePago TblFormasdePago)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                //Guardamos registro
                TblFormasdePago datos = _objeto.Insertar(TblFormasdePago);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntComision,
                        datos.IntConsulta,
                        datos.IntDescuento,
                        datos.IntFpGrupo,
                        datos.IntFpPuntosColombia,
                        datos.IntIdFormaPago,
                        datos.IntPos,
                        datos.IntRetencion,
                        datos.StrCodigoDIAN,
                        datos.StrDescripcion,
                        datos.StrIdBancoFPago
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
        [Route("api/FormasPago/Actualizar")]
        public HttpResponseMessage Actualizar(TblFormasdePago TblFormasdePago, short FormaPago)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                TblFormasdePago datos = _objeto.Actualizar(TblFormasdePago, FormaPago);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntComision,
                        datos.IntConsulta,
                        datos.IntDescuento,
                        datos.IntFpGrupo,
                        datos.IntFpPuntosColombia,
                        datos.IntIdFormaPago,
                        datos.IntPos,
                        datos.IntRetencion,
                        datos.StrCodigoDIAN,
                        datos.StrDescripcion,
                        datos.StrIdBancoFPago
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
        [Route("api/FormasPago/Eliminar")]
        public HttpResponseMessage Eliminar(short IntIdFormaPago)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago _objeto = new HGICtrlGeneral.ImpuestosUnidades.Ctrl_FormasPago(auth);

                TblFormasdePago datos = _objeto.Consultar(IntIdFormaPago);

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        datos.IntComision,
                        datos.IntConsulta,
                        datos.IntDescuento,
                        datos.IntFpGrupo,
                        datos.IntFpPuntosColombia,
                        datos.IntIdFormaPago,
                        datos.IntPos,
                        datos.IntRetencion,
                        datos.StrCodigoDIAN,
                        datos.StrDescripcion,
                        datos.StrIdBancoFPago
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

        #region Servicios web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/FormasPago/Obtener")]
        public HttpResponseMessage Obtener(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new Exception("El Código de la Forma de Pago es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_FormasPago ctrl_FormasPago = new Ctrl_FormasPago(auth);
                List<TblFormasdePago> datos = ctrl_FormasPago.Consultar(codigo);

                List<HGIData.HGIServiciosWeb.FormaPago> resultado = (from item in datos select HGIData.HGIServiciosWeb.FormaPago.Convertir(item)).ToList();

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
