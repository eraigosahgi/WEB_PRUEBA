using HGICtrlNomina.Maestros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.Maestros
{
    public class EmpleadosApiController : ApiController
    {
        //Se debe ubicar el permiso real
        private string CodigoOpcion = CodigosPermisos.Empleados;

        #region Consultar
        // GET: api/Empleados
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empleados/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Empleados _Empleado = new Ctrl_Empleados(auth);

                List<TblEmpleados> Empleado = _Empleado.Consultar();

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
                        Datos = Empleado.Select(Empleados => new
                        {
                            Empleados.IdSeguridad,
                            Empleados.StrIdEmpleado,
                            Empleados.StrNombre,
                            Empleados.StrTipoId,
                            StrPApellido = (string.IsNullOrEmpty(Empleados.StrPApellido)) ? string.Empty : Empleados.StrPApellido,
                            StrSApellido = (string.IsNullOrEmpty(Empleados.StrSApellido)) ? string.Empty : Empleados.StrSApellido,
                            StrPNombre = (string.IsNullOrEmpty(Empleados.StrPNombre)) ? string.Empty : Empleados.StrPNombre,
                            StrSNombre = (string.IsNullOrEmpty(Empleados.StrSNombre)) ? string.Empty : Empleados.StrSNombre,
                            Empleados.StrDireccion,
                            Empleados.IntEstado,
                            Empleados.StrMail,
                            Empleados.IntTurno,
                            Empleados.StrCiudadLab,
                            Empleados.IntHorasDia,
                            Empleados.StrTipoSalario,
                            Empleados.IntContratoActual,
                            Empleados.IntSubTipoCotizante,
                            Empleados.IntSalarioIntegral,
                            Empleados.IntPagaTransporte,
                            Empleados.IntRiesgoAFP,
                            Empleados.InTFormaPago,
                            Empleados.StrCuentaBancaria,
                            Empleados.IntTipoCuenta,
                            Empleados.StrEntidadF,

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Empleado.Select(d => new
                    {
                        Codigo = d.StrIdEmpleado,
                        Descripcion = d.StrNombre,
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

        #region ConsultarPorCodigo
        // GET: api/EmpleadoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empleados/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_Empleado, bool valida_permiso = true)
        {
            try
            {

                if (string.IsNullOrEmpty(codigo_Empleado))
                {
                    throw new ApplicationException("Empleado no encontrado en la petición");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Empleados _Empleado = new Ctrl_Empleados(auth);

                TblEmpleados Empleado = _Empleado.Consultar(codigo_Empleado);

                if (Empleado == null)
                {
                    throw new ApplicationException("Empleado no encontrado");
                }

                object resultado;
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        auth.App_Opcion_Usuario.Imprimir,
                        Datos = new
                        {
                            Empleado.IdSeguridad,
                            Empleado.StrIdEmpleado,
                            Empleado.StrNombre,
                            Empleado.StrTipoId,
                            Empleado.StrPApellido,
                            Empleado.StrSApellido,
                            Empleado.StrPNombre,
                            Empleado.StrSNombre,
                            Empleado.StrDireccion,
                            Empleado.IntEstado,
                            Empleado.IntTurno,
                            Empleado.StrCiudadLab,
                            Empleado.IntHorasDia,
                            Empleado.StrTipoSalario,
                            Empleado.IntContratoActual,
                            Empleado.IntSubTipoCotizante,
                            Empleado.IntSalarioIntegral,
                            Empleado.IntPagaTransporte,
                            Empleado.IntRiesgoAFP,
                            Empleado.InTFormaPago,
                            Empleado.StrCuentaBancaria,
                            Empleado.IntTipoCuenta,
                            Empleado.StrEntidadF
                        }
                    };

                    //R
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = new
                    {
                        Codigo = Empleado.StrIdEmpleado,
                        Descripcion = Empleado.StrNombre,
                        IdSeguridad = Empleado.IdSeguridad,
                        Contrato = Empleado.IntContratoActual
                    };

                }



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
            #endregion
        }

        #region ObtenerCodigo_Descripcion
        // GET: api/Empleados
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Empleados/ObtenerCodigo_Descripcion")]
        public HttpResponseMessage ObtenerCodigo_Descripcion(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Empleados _Empleado = new Ctrl_Empleados(auth);

                List<TblEmpleados> Empleado = _Empleado.Consultar();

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
                        Datos = Empleado.Select(Empleados => new
                        {
                            Empleados.IdSeguridad,
                            Empleados.StrIdEmpleado,
                            Empleados.StrNombre,
                            Empleados.StrTipoId,
                            StrPApellido = (string.IsNullOrEmpty(Empleados.StrPApellido)) ? string.Empty : Empleados.StrPApellido,
                            StrSApellido = (string.IsNullOrEmpty(Empleados.StrSApellido)) ? string.Empty : Empleados.StrSApellido,
                            StrPNombre = (string.IsNullOrEmpty(Empleados.StrPNombre)) ? string.Empty : Empleados.StrPNombre,
                            StrSNombre = (string.IsNullOrEmpty(Empleados.StrSNombre)) ? string.Empty : Empleados.StrSNombre,
                            Empleados.StrDireccion,
                            Empleados.IntEstado,
                            Empleados.StrMail,
                            Empleados.IntTurno,
                            Empleados.StrCiudadLab,
                            Empleados.IntHorasDia,
                            Empleados.StrTipoSalario,
                            Empleados.IntContratoActual,
                            Empleados.IntSubTipoCotizante,
                            Empleados.IntSalarioIntegral,
                            Empleados.IntPagaTransporte,
                            Empleados.IntRiesgoAFP,
                            Empleados.InTFormaPago,
                            Empleados.StrCuentaBancaria,
                            Empleados.IntTipoCuenta,
                            Empleados.StrEntidadF,

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Empleado.Select(d => new
                    {


                        Codigo = string.Format("{0} {1}", d.StrIdEmpleado, d.StrNombre),
                        Descripcion = string.Format("{0} {1}", d.StrIdEmpleado, d.StrNombre),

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
        #endregion



        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Empleados/Insertar")]
        public HttpResponseMessage Insertar(TblEmpleados TblEmpleado)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Empleados _Empleados = new Ctrl_Empleados(auth);

                //Guardamos registro
                TblEmpleados TblEmpleados = _Empleados.Insertar(TblEmpleado);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblEmpleados.IdSeguridad,
                        TblEmpleados.StrIdEmpleado,
                        TblEmpleados.StrNombre,
                        TblEmpleados.StrTipoId,
                        TblEmpleados.StrPApellido,
                        TblEmpleados.StrSApellido,
                        TblEmpleados.StrPNombre,
                        TblEmpleados.StrSNombre,
                        TblEmpleados.StrDireccion,
                        TblEmpleados.IntEstado,
                        TblEmpleados.StrMail,
                        TblEmpleados.IntTurno,
                        TblEmpleados.StrCiudadLab,
                        TblEmpleados.IntHorasDia,
                        TblEmpleados.StrTipoSalario,
                        TblEmpleados.IntContratoActual,
                        TblEmpleados.IntSubTipoCotizante,
                        TblEmpleados.IntSalarioIntegral,
                        TblEmpleados.IntPagaTransporte,
                        TblEmpleados.IntRiesgoAFP,
                        TblEmpleados.InTFormaPago,
                        TblEmpleados.StrCuentaBancaria,
                        TblEmpleados.IntTipoCuenta,
                        TblEmpleados.StrEntidadF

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
        [Route("api/Empleados/Actualizar")]
        public HttpResponseMessage Actualizar(TblEmpleados TblEmpleado)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Empleados _TblEmpleados = new Ctrl_Empleados(auth);

                TblEmpleados TblEmpleados = _TblEmpleados.Actualizar(TblEmpleado);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblEmpleados.IdSeguridad,
                        TblEmpleados.StrIdEmpleado,
                        TblEmpleados.StrNombre,
                        TblEmpleados.StrTipoId,
                        TblEmpleados.StrPApellido,
                        TblEmpleados.StrSApellido,
                        TblEmpleados.StrPNombre,
                        TblEmpleados.StrSNombre,
                        TblEmpleados.StrDireccion,
                        TblEmpleados.IntEstado,
                        TblEmpleados.StrMail,
                        TblEmpleados.IntTurno,
                        TblEmpleados.StrCiudadLab,
                        TblEmpleados.IntHorasDia,
                        TblEmpleados.StrTipoSalario,
                        TblEmpleados.IntContratoActual,
                        TblEmpleados.IntSubTipoCotizante,
                        TblEmpleados.IntSalarioIntegral,
                        TblEmpleados.IntPagaTransporte,
                        TblEmpleados.IntRiesgoAFP,
                        TblEmpleados.InTFormaPago,
                        TblEmpleados.StrCuentaBancaria,
                        TblEmpleados.IntTipoCuenta,
                        TblEmpleados.StrEntidadF,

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
        [Route("api/Empleados/Eliminar")]
        public HttpResponseMessage Eliminar(string codigo_empleado)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Empleados _TblEmpleados = new Ctrl_Empleados(auth);

                TblEmpleados TblEmpleados = _TblEmpleados.Consultar(codigo_empleado);

                TblEmpleados = _TblEmpleados.Eliminar(TblEmpleados);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblEmpleados.IdSeguridad,
                        TblEmpleados.StrIdEmpleado,
                        TblEmpleados.StrNombre,
                        TblEmpleados.StrTipoId,
                        TblEmpleados.StrPApellido,
                        TblEmpleados.StrSApellido,
                        TblEmpleados.StrPNombre,
                        TblEmpleados.StrSNombre,
                        TblEmpleados.StrDireccion,
                        TblEmpleados.IntEstado,
                        TblEmpleados.StrMail,
                        TblEmpleados.IntTurno,
                        TblEmpleados.StrCiudadLab,
                        TblEmpleados.IntHorasDia,
                        TblEmpleados.StrTipoSalario,
                        TblEmpleados.IntContratoActual,
                        TblEmpleados.IntSubTipoCotizante,
                        TblEmpleados.IntSalarioIntegral,
                        TblEmpleados.IntPagaTransporte,
                        TblEmpleados.IntRiesgoAFP,
                        TblEmpleados.InTFormaPago,
                        TblEmpleados.StrCuentaBancaria,
                        TblEmpleados.IntTipoCuenta,
                        TblEmpleados.StrEntidadF,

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