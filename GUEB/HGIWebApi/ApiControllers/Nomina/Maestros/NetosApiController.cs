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
    public class NetosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Empleados;

        #region Consultar
        // GET: api/Neto
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Netos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Netos _Neto = new Ctrl_Netos(auth);

                List<TblNetos> Neto = _Neto.Consultar();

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
                        Datos = Neto.Select(Netos => new
                        {
                            Netos.IdSeguridad,
                            Netos.IntEmpresa,
                            Netos.IntContrato,
                            Netos.IntAno,
                            Netos.IntPeriodo,
                            Netos.intValorPagos,
                            Netos.intValorDeducciones,
                            Netos.intValorNetos

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Neto.Select(d => new
                    {
                        Codigo = d.IntEmpresa.ToString()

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

        #region ConsultarPorEmpleado
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Netos/ConsultarPorEmpleado")]
        public HttpResponseMessage ConsultarPorEmpleado(string empleado, int contrato)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Netos _Neto = new Ctrl_Netos(auth);

                List<TblNetos> Neto = _Neto.ConsultarPorEmpleado(empleado, contrato);

                object resultado;
                //Resultado de validación con permisos
                resultado = Neto.Select(Netos => new
                {
                    Netos.IdSeguridad,
                    Netos.IntEmpresa,
                    Netos.IntContrato,
                    Netos.IntAno,
                    Netos.IntPeriodo,
                    Netos.intValorPagos,
                    Netos.intValorDeducciones,
                    Netos.intValorNetos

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


        }

        #endregion

        #region ConsultarPorCodigo
        // GET: api/NetoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Netos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_Neto)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Netos _Netos = new Ctrl_Netos(auth);

                TblNetos Netos = _Netos.Consultar(codigo_Neto);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Netos.IdSeguridad,
                        Netos.IntEmpresa,
                        Netos.IntContrato,
                        Netos.IntAno,
                        Netos.IntPeriodo,
                        Netos.intValorPagos,
                        Netos.intValorDeducciones,
                        Netos.intValorNetos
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
       

    

