using HGICtrlNomina.Maestros;
using HGICtrlNomina.Movimientos;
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

namespace HGIWebApi.ApiControllers.Nomina.Movimientos
{
    public class LiquidacionNomApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.LiquidacionNom;
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Documentos };

        #region Consultar
        // GET: api/Contrato
        [JwtAuthentication]
        [HttpGet]
        [Route("api/LiquidacionNom/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_LiquidacionNom _Liquidacion = new Ctrl_LiquidacionNom(auth);

                List<TblLiquidacion> Liquidacion = _Liquidacion.Consultar();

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
                        Datos = Liquidacion.Select(Liquidaciones => new
                        {
                            Liquidaciones.IdSeguridad,
                            Liquidaciones.StrConcepto,
                            Liquidaciones.IntContrato,
                            Liquidaciones.IntDocumento,
                            Liquidaciones.DatFecha,
                            Liquidaciones.StrSucursal,
                            Liquidaciones.StrCCosto,
                            Liquidaciones.StrSubCCosto,
                            Liquidaciones.intHoras,
                            Liquidaciones.intValor,
                            Liquidaciones.DatFechaInicial,
                            Liquidaciones.DatFechaFinal

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Liquidacion.Select(d => new
                    {
                        Codigo = d.IdSeguridad.ToString(),
                        Concepto = d.StrConcepto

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

        #region ConsultarEmpleados
        [JwtAuthentication]
        [HttpGet]
        [Route("api/LiquidacionNom/ConsultarEmpleados")]
        public HttpResponseMessage ConsultarEmpleados(string empleado)
        {
            try
            {
                if (string.IsNullOrEmpty(empleado))
                {
                    throw new ApplicationException("No existe empleado en la petición");
                }

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_LiquidacionNom _Liquidacion = new Ctrl_LiquidacionNom(auth);

                List<TblLiquidacion> Liquidacion = _Liquidacion.ConsultarPorEmpleado(empleado, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);


                object resultado;
                //Resultado de validación con permisos


                resultado = Liquidacion.Select(Liquidaciones => new
                {
                    Liquidaciones.IdSeguridad,
                    Liquidaciones.StrConcepto,
                    Liquidaciones.IntContrato,
                    Liquidaciones.IntDocumento,
                    Liquidaciones.DatFecha,
                    Liquidaciones.StrSucursal,
                    Liquidaciones.StrCCosto,
                    Liquidaciones.StrSubCCosto,
                    Liquidaciones.intHoras,
                    Liquidaciones.intValor,
                    Liquidaciones.DatFechaInicial,
                    Liquidaciones.DatFechaFinal

                });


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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/LiquidacionNom/ConsultarEmpleado")]
        public HttpResponseMessage ConsultarEmpleado(string codigo_empleado)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_LiquidacionNom _Liquidacion = new Ctrl_LiquidacionNom(auth);

                TblLiquidacion Liquidacion = _Liquidacion.ConsultarEmpleado(codigo_empleado, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Liquidacion.IdSeguridad,
                        Liquidacion.StrConcepto,
                        Liquidacion.IntContrato,
                        Liquidacion.IntDocumento,
                        Liquidacion.DatFecha,
                        Liquidacion.StrSucursal,
                        Liquidacion.StrCCosto,
                        Liquidacion.StrSubCCosto,
                        Liquidacion.intHoras,
                        Liquidacion.intValor,
                        Liquidacion.DatFechaInicial,
                        Liquidacion.DatFechaFinal
                    }
                };

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {

                string resultado = "El empleado que seleccionó no tiene información.";

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, resultado);
            }
        }



        #region ConsultarNeto
        [JwtAuthentication]
        [HttpGet]
        [Route("api/LiquidacionNom/ConsultarNeto")]
        public HttpResponseMessage ConsultarNeto(string empleado)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Netos _Netos = new Ctrl_Netos(auth);

                List<TblNetos> Netos = _Netos.ConsultarEmpleado(empleado, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

                object resultado;
                //Resultado de validación con permisos


                resultado = Netos.Select(Neto => new
                {
                    Neto.IdSeguridad,
                    Neto.IntContrato,
                    Neto.IntDocumento,
                    Neto.intValorNetos,

                });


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

        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Liquidaciones/Obtener")]
        public HttpResponseMessage Obtener(string empresa, string ano, string periodo, string empleado, string contrato)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_LiquidacionNom ctrl_LiquidacionNom = new Ctrl_LiquidacionNom(auth);
                List<DocumentoLiquidacion> lista_liquidaciones = ctrl_LiquidacionNom.ConsultarDocumentos(empresa, ano, periodo, empleado, contrato);

                return Request.CreateResponse(HttpStatusCode.OK, lista_liquidaciones);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/LiquidacionDefinitiva/Obtener")]
        public HttpResponseMessage Obtener(string codigo_empleado, string codigo_contrato)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_empleado))
                    throw new Exception("El Código del Empleado es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_contrato))
                    throw new Exception("El Código del Contrato es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_LiquidacionNom ctrl_LiquidacionNom = new Ctrl_LiquidacionNom(auth);
                List<DocumentoLiquidacionDefinitiva> liquidacion_definitiva = ctrl_LiquidacionNom.ObtenerDocumentos(codigo_empleado, codigo_contrato);

                return Request.CreateResponse(HttpStatusCode.OK, liquidacion_definitiva);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }
    }

    #endregion

}



