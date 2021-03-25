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
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.Maestros
{
    public class EmpleadosContratosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Contratos;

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
                            Contratos.StrTipoVinculacion,
                            Contratos.StrCargo,
                            Contratos.IntSalarioActual,
                            Contratos.datFecIngreso,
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
                        Codigo = d.IntContrato.ToString()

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
                    IntTipoContrato = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoContratoEmpleado>(Contratos.IntTipoContrato)),
                    StrTipoCotizante = _Contrato.ObtenerCotizante(Contratos.StrTipoCotizante),
                    Contratos.StrTipoVinculacion,
                    Contratos.StrCargo,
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


        #region ConsultarPorCodigo
        // GET: api/ContratoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Contratos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_Contrato)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_EmpleadosContratos _Contratos = new Ctrl_EmpleadosContratos(auth);

                TblEmpleadosContratos Contratos = _Contratos.Consultar(codigo_Contrato);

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
                        Contratos.StrTipoVinculacion,
                        Contratos.StrCargo,
                        Contratos.IntSalarioActual,
                        Contratos.datFecIngreso,
                        Contratos.DatFecRetiro,
                        Contratos.IntEstado,
                        Contratos.StrMotivoRetiro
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
            #endregion

        }
        #endregion

    }
}
