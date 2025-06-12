using HGICtrlNomina.Maestros;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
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

namespace HGIWebApi.ApiControllers.Nomina.Maestros
{
    public class EmpleadosContratosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Empleados;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Nomina_Empleados };

        #region Consultar
        // GET: api/Contrato
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EmpleadosContratos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_EmpleadosContratos _Contrato = new Ctrl_EmpleadosContratos(auth);

                List<TblEmpleadosContratos> Contrato = _Contrato.Consultar();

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
                        Datos = Contrato.Select(Contratos => new
                        {
                            Contratos.IdSeguridad,
                            Contratos.IntContrato,
                            Contratos.IntTipoContrato,
                            Contratos.StrTipoCotizante,
                            Contratos.IntSalarioActual,
                            Contratos.datFecIngreso,
                            Contratos.DatVenceContrato,
                            Contratos.DatFecRetiro,
                            Contratos.IntEstado,
                            Contratos.StrMotivoRetiro
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Contrato.Select(d => new
                    {
                        Codigo = d.IntTipoContrato.ToString(),
                        Descripcion = d.IntTipoContrato.ToString()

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

        #region ConsultarEmpleado
        [JwtAuthentication]
        [HttpGet]
        [Route("api/EmpleadosContratos/ConsultarEmpleado")]
        public HttpResponseMessage ConsultarEmpleado(string empleado)
        {
            try
            {
                if (string.IsNullOrEmpty(empleado))
                {
                    throw new ApplicationException("No existe empleado en la petición");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_EmpleadosContratos _Contrato = new Ctrl_EmpleadosContratos(auth);

                List<TblEmpleadosContratos> Contrato = _Contrato.ConsultarPorEmpleado(empleado);

                object resultado;
                //Resultado de validación con permisos


                resultado = Contrato.Select(Contratos => new
                {
                    Contratos.IdSeguridad,
                    Contratos.IntContrato,
                    //IntTipoContrato = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoContratoEmpleado>(Contratos.IntTipoContrato)),
                    Contratos.IntTipoContrato,
                    Contratos.StrTipoCotizante,
                    Contratos.IntSalarioActual,
                    Contratos.datFecIngreso,
                    Contratos.DatVenceContrato,
                    Contratos.DatFecRetiro,
                    Contratos.IntEstado,
                    Contratos.StrMotivoRetiro

                });


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

            #endregion

        }


        #region ConsultarPorCodigo
        // GET: api/ContratoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Contratos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_Contrato, string empleado)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_EmpleadosContratos _Contratos = new Ctrl_EmpleadosContratos(auth);

                TblEmpleadosContratos Contratos = _Contratos.ConsultarCodigoEmpleado(codigo_Contrato, empleado);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Contratos.IdSeguridad,
                        Contratos.IntContrato,
                        Contratos.IntTipoContrato,
                        Contratos.StrTipoCotizante,
                        Contratos.IntSalarioActual,
                        Contratos.datFecIngreso,
                        Contratos.DatVenceContrato,
                        Contratos.DatFecRetiro,
                        Contratos.IntEstado,
                        Contratos.StrMotivoRetiro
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
            #endregion

        }
        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/EmpleadosContratos/Insertar")]
        public HttpResponseMessage Insertar(TblEmpleadosContratos TblEmpleadosContratos)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Insertar, User);

                Ctrl_EmpleadosContratos _EmpleadosContratos = new Ctrl_EmpleadosContratos(auth);

                //Guardamos registro
                TblEmpleadosContratos TblEmpleadoContrato = _EmpleadosContratos.Insertar(TblEmpleadosContratos);

                //Generamos respuesta de la petición
                var resultado = new
                {

                    Datos = new
                    {
                        TblEmpleadosContratos.IntContrato,
                        TblEmpleadosContratos.IntTipoContrato,
                        TblEmpleadosContratos.StrTipoCotizante,
                        TblEmpleadosContratos.IntSalarioActual,
                        TblEmpleadosContratos.datFecIngreso,
                        TblEmpleadosContratos.DatVenceContrato,
                        TblEmpleadosContratos.DatFecRetiro,
                        TblEmpleadosContratos.IntEstado,
                        TblEmpleadosContratos.StrMotivoRetiro,
                        TblEmpleadosContratos.IdSeguridad,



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
        [Route("api/EmpleadosContratos/Actualizar")]
        public HttpResponseMessage Actualizar(TblEmpleadosContratos TblEmpleadosContratos, int codigo_contrato)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_EmpleadosContratos _TblEmpleadosContratos = new Ctrl_EmpleadosContratos(auth);

                TblEmpleadosContratos TblEmpleadoContrato = _TblEmpleadosContratos.Actualizar(TblEmpleadosContratos, codigo_contrato);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblEmpleadosContratos.IntContrato,
                        TblEmpleadosContratos.IntTipoContrato,
                        TblEmpleadosContratos.StrTipoCotizante,
                        TblEmpleadosContratos.IntSalarioActual,
                        TblEmpleadosContratos.datFecIngreso,
                        TblEmpleadosContratos.DatVenceContrato,
                        TblEmpleadosContratos.DatFecRetiro,
                        TblEmpleadosContratos.IntEstado,
                        TblEmpleadosContratos.StrMotivoRetiro,
                        TblEmpleadosContratos.IdSeguridad,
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
        [Route("api/EmpleadosContratos/Eliminar")]
        public HttpResponseMessage Eliminar(int codigo_contrato, string empleado)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_EmpleadosContratos _TblEmpleadosContratos = new Ctrl_EmpleadosContratos(auth);

                TblEmpleadosContratos TblEmpleadosContratos = _TblEmpleadosContratos.ConsultarCodigoEmpleado(codigo_contrato, empleado);

                TblEmpleadosContratos = _TblEmpleadosContratos.Eliminar(TblEmpleadosContratos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblEmpleadosContratos.IntContrato,
                        TblEmpleadosContratos.IntTipoContrato,
                        TblEmpleadosContratos.StrTipoCotizante,
                        TblEmpleadosContratos.IntSalarioActual,
                        TblEmpleadosContratos.datFecIngreso,
                        TblEmpleadosContratos.DatVenceContrato,
                        TblEmpleadosContratos.DatFecRetiro,
                        TblEmpleadosContratos.IntEstado,
                        TblEmpleadosContratos.StrMotivoRetiro,
                        TblEmpleadosContratos.IdSeguridad,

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

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/ContratosEmpleados/Obtener")]
        public HttpResponseMessage Obtener(string codigo_empleado, string estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_empleado))
                    throw new Exception("El Código del Empleado es obligatorio.");
                if (string.IsNullOrWhiteSpace(estado))
                    throw new Exception("El Estado es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_EmpleadosContratos ctrl_EmpleadosContratos = new Ctrl_EmpleadosContratos(auth);
                List<TblEmpleadosContratos> lista_contratos = ctrl_EmpleadosContratos.ConsultarLista(codigo_empleado, estado);

                Contrato new_contrato = new Contrato();
                List<Contrato> lista_tipos = (from contrato in lista_contratos select new_contrato.Convertir(contrato)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_tipos);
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
