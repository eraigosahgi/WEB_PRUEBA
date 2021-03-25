using HGICtrlNomina.Configuracion;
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

namespace HGIWebApi.ApiControllers.Nomina.Configuracion
{
    public class CalendarioNomApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.CalendarioNom;

        #region Consultar
        // GET: api/CalendarioNom
        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioNom/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_CalendarioNom _Calendario = new Ctrl_CalendarioNom(auth);

                List<TblCalendarioNom> Calendario = _Calendario.Consultar();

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
                        Datos = Calendario.Select(CalendarioNom => new
                        {
                            CalendarioNom.IdSeguridad,
                            CalendarioNom.IntPeriodo,
                            CalendarioNom.IntEmpresa,
                            CalendarioNom.IntFestivos,
                            CalendarioNom.IntAno,
                            CalendarioNom.DatFechaInicial,
                            CalendarioNom.DatFechaFinal,
                            CalendarioNom.IntDias,
                            CalendarioNom.IntHoras,
                            CalendarioNom.IntMes,
                            CalendarioNom.IntEvento,
                            CalendarioNom.StrTexto1,
                            CalendarioNom.IntNovedadesP
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Calendario.Select(d => new
                    {
                        Codigo = d.IntPeriodo.ToString(),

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
        // GET: api/CalendarioApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioNom/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_Calendario)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_CalendarioNom _CalendarioNom = new Ctrl_CalendarioNom(auth);

                TblCalendarioNom CalendarioNom = _CalendarioNom.Consultar(codigo_Calendario);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        CalendarioNom.IdSeguridad,
                        CalendarioNom.IntPeriodo,
                        CalendarioNom.IntEmpresa,
                        CalendarioNom.IntFestivos,
                        CalendarioNom.IntAno,
                        CalendarioNom.DatFechaInicial,
                        CalendarioNom.DatFechaFinal,
                        CalendarioNom.IntDias,
                        CalendarioNom.IntHoras,
                        CalendarioNom.IntMes,
                        CalendarioNom.IntEvento,
                        CalendarioNom.StrTexto1,
                        CalendarioNom.IntNovedadesP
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

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/CalendarioNom/Insertar")]
        public HttpResponseMessage Insertar(TblCalendarioNom TblCalendarioNom)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_CalendarioNom _CalendarioNom = new Ctrl_CalendarioNom(auth);

                //Guardamos registro
                TblCalendarioNom TblCalendario = _CalendarioNom.Insertar(TblCalendarioNom);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblCalendarioNom.IdSeguridad,
                        TblCalendarioNom.IntPeriodo,
                        TblCalendarioNom.IntEmpresa,
                        TblCalendarioNom.IntFestivos,
                        TblCalendarioNom.IntAno,
                        TblCalendarioNom.DatFechaInicial,
                        TblCalendarioNom.DatFechaFinal,
                        TblCalendarioNom.IntDias,
                        TblCalendarioNom.IntHoras,
                        TblCalendarioNom.IntMes,
                        TblCalendarioNom.IntEvento,
                        TblCalendarioNom.StrTexto1,
                        TblCalendarioNom.IntNovedadesP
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
        [Route("api/CalendarioNom/Actualizar")]
        public HttpResponseMessage Actualizar(TblCalendarioNom TblCalendarioNom)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_CalendarioNom _TblCalendarioNom = new Ctrl_CalendarioNom(auth);

                TblCalendarioNom TblCalendario = _TblCalendarioNom.Actualizar(TblCalendarioNom);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblCalendarioNom.IdSeguridad,
                        TblCalendarioNom.IntPeriodo,
                        TblCalendarioNom.IntEmpresa,
                        TblCalendarioNom.IntFestivos,
                        TblCalendarioNom.IntAno,
                        TblCalendarioNom.DatFechaInicial,
                        TblCalendarioNom.DatFechaFinal,
                        TblCalendarioNom.IntDias,
                        TblCalendarioNom.IntHoras,
                        TblCalendarioNom.IntMes,
                        TblCalendarioNom.IntEvento,
                        TblCalendarioNom.StrTexto1,
                        TblCalendarioNom.IntNovedadesP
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
        [Route("api/CalendarioNom/Eliminar")]
        public HttpResponseMessage Eliminar(int codigo_Calendario)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_CalendarioNom _TblCalendarioNom = new Ctrl_CalendarioNom(auth);

                TblCalendarioNom TblCalendarioNom = _TblCalendarioNom.Consultar(codigo_Calendario);

                TblCalendarioNom = _TblCalendarioNom.Eliminar(TblCalendarioNom);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblCalendarioNom.IdSeguridad,
                        TblCalendarioNom.IntPeriodo,
                        TblCalendarioNom.IntEmpresa,
                        TblCalendarioNom.IntFestivos,
                        TblCalendarioNom.IntAno,
                        TblCalendarioNom.DatFechaInicial,
                        TblCalendarioNom.DatFechaFinal,
                        TblCalendarioNom.IntDias,
                        TblCalendarioNom.IntHoras,
                        TblCalendarioNom.IntMes,
                        TblCalendarioNom.IntEvento,
                        TblCalendarioNom.StrTexto1,
                        TblCalendarioNom.IntNovedadesP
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
