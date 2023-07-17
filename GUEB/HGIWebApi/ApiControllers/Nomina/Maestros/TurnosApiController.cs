using DevExtreme.AspNet.Mvc;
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
    public class TurnosApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Turnos;

        #region Consultar
        // GET: api/Turnos
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Turnos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Turnos _Turno = new Ctrl_Turnos(auth);

                List<TblTurnos> Turno = _Turno.Consultar();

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
                        Datos = Turno.Select(Turnos => new
                        {
                            Turnos.IdSeguridad,
                            Turnos.IntIdTurno,
                            Turnos.StrDescripcion,
                            Turnos.IntHoraI,
                            Turnos.IntHoraF,
                            Turnos.IntHorasBase,
                            Turnos.IntTrabajaFestivos,
                            Turnos.IntCompensaFestivos,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Turno.Select(d => new
                    {
                        Codigo = d.IntIdTurno.ToString(),
                        Descripcion = d.StrDescripcion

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


        [JwtAuthentication]
        [HttpGet]
        [Route("api/Turnos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Turnos _productoLinea = new Ctrl_Turnos(auth);
                var resultado = _productoLinea.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/Turnos/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = true)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Turnos _productoLinea = new Ctrl_Turnos(auth);
                var resultado = _productoLinea.Obtener(loadOptions);
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        #region ConsultarPorCodigo
        // GET: api/LineaApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Turnos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(int codigo_turno)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Turnos _Turnos = new Ctrl_Turnos(auth);

                TblTurnos Turnos = _Turnos.Consultar(codigo_turno);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Turnos.IdSeguridad,
                        Turnos.IntIdTurno,
                        Turnos.StrDescripcion,
                        Turnos.IntHoraI,
                        Turnos.IntHoraF,
                        Turnos.IntHorasBase,
                        Turnos.IntTrabajaFestivos,
                        Turnos.IntCompensaFestivos,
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
        [Route("api/Turnos/Insertar")]
        public HttpResponseMessage Insertar(TblTurnos TblTurnos)
        {

            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Turnos _Turnos = new Ctrl_Turnos(auth);

                //Guardamos registro
                TblTurnos TblTurno = _Turnos.Insertar(TblTurnos);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblTurnos.IdSeguridad,
                        TblTurnos.IntIdTurno,
                        TblTurnos.StrDescripcion,
                        TblTurnos.IntHoraI,
                        TblTurnos.IntHoraF,
                        TblTurnos.IntHorasBase,
                        TblTurnos.IntTrabajaFestivos,
                        TblTurnos.IntCompensaFestivos,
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
        [Route("api/Turnos/Actualizar")]
        public HttpResponseMessage Actualizar(TblTurnos TblTurnos)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Turnos _TblTurnos = new Ctrl_Turnos(auth);

                TblTurnos TblTurno = _TblTurnos.Actualizar(TblTurnos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblTurnos.IdSeguridad,
                        TblTurnos.IntIdTurno,
                        TblTurnos.StrDescripcion,
                        TblTurnos.IntHoraI,
                        TblTurnos.IntHoraF,
                        TblTurnos.IntHorasBase,
                        TblTurnos.IntTrabajaFestivos,
                        TblTurnos.IntCompensaFestivos,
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

        [JwtAuthentication]
        [HttpPut]
        [Route("api/Turnos/ActualizarHorasEmpleados")]
        public HttpResponseMessage ActualizarHorasEmpleados(TblTurnos Turnos)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Empleados ctrl = new Ctrl_Empleados(auth);

                int empleados_actualizados = ctrl.ActualizarHorasTurno(Turnos);

                return Request.CreateResponse(HttpStatusCode.OK, string.Format("Se actualizaron {0} empleados", empleados_actualizados));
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
        [Route("api/Turnos/Eliminar")]
        public HttpResponseMessage Eliminar(int codigo_turno)
        {
            try
            {

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Turnos _TblTurnos = new Ctrl_Turnos(auth);

                TblTurnos TblTurnos = _TblTurnos.Consultar(codigo_turno);

                TblTurnos = _TblTurnos.Eliminar(TblTurnos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblTurnos.IdSeguridad,
                        TblTurnos.IntIdTurno,
                        TblTurnos.StrDescripcion,
                        TblTurnos.IntHoraI,
                        TblTurnos.IntHoraF,
                        TblTurnos.IntHorasBase,
                        TblTurnos.IntTrabajaFestivos,
                        TblTurnos.IntCompensaFestivos,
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
