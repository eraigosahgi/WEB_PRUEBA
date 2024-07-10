using HGICtrlNomina.Maestros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Nomina.Configuracion
{
    public class FestivosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Calendario;

        #region Actualizar Permisos
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConCalendario;//Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.CalendarioNom;//Permiso Nómina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosCalendario;//Permiso POS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Calendario; //Permiso administrativo
                    break;
            }
        }
        #endregion

        #region Consultar
        // GET: api/Festivo
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Festivos/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Festivos _Festivo = new Ctrl_Festivos(auth);

                List<TblFestivos> Festivo = _Festivo.Consultar();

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
                        Datos = Festivo.Select(Festivos => new
                        {
                            Festivos.IdSeguridad,
                            Festivos.DatFecha

                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Festivo.Select(d => new
                    {
                        Codigo = d.DatFecha.ToString()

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

        #region ConsultarFestivoPorFecha
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Festivos/ConsultarFestivoEntreFechas")]
        public HttpResponseMessage ConsultarFestivoEntreFechas(DateTime fechainicial, DateTime fechafinal)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Festivos _Festivo = new Ctrl_Festivos(auth);

                List<TblFestivos> Festivo = _Festivo.ConsultarFestivoEntreFechas(fechainicial, fechafinal);

                object resultado;
                //Resultado de validación con permisos
                resultado = Festivo.Select(Festivos => new
                {
                    Festivos.IdSeguridad,
                    Festivos.DatFecha,
                    Festivos.StrDescripcion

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
        // GET: api/FestivoApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Festivos/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(DateTime codigo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Festivos _Festivos = new Ctrl_Festivos(auth);

                TblFestivos Festivos = _Festivos.Consultar(codigo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        Festivos.IdSeguridad,
                        Festivos.DatFecha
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
        [Route("api/Festivos/Insertar")]
        public HttpResponseMessage Insertar(TblFestivos TblFestivo)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Festivos _Festivos = new Ctrl_Festivos(auth);

                //Guardamos registro
                TblFestivos TblFestivos = _Festivos.Insertar(TblFestivo);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblFestivos.IdSeguridad,
                        TblFestivos.DatFecha,
                        TblFestivos.StrDescripcion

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

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Festivos/InsertarGrid")]
        public HttpResponseMessage Insertar(FormDataCollection form)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Festivos _ctrl = new Ctrl_Festivos(auth);

                var values = form.Get("values");

                var newRegistro = new TblFestivos();

                JsonConvert.PopulateObject(values, newRegistro);

                //Guardamos registro
                _ctrl.Insertar(newRegistro);

                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK);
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
        [Route("api/Festivos/Actualizar")]
        public HttpResponseMessage Actualizar(TblFestivos TblFestivo, Guid IdSeguridad)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Festivos _TblFestivos = new Ctrl_Festivos(auth);

                TblFestivos TblFestivos = _TblFestivos.Actualizar(TblFestivo, IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblFestivo.IdSeguridad,
                        TblFestivo.DatFecha,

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
        [Route("api/Festivos/ActualizarNew")]
        public HttpResponseMessage ActualizarNew(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Guid key = Guid.Parse(form.Get("key"));
                var values = form.Get("values");

                Ctrl_Festivos _ctrl = new Ctrl_Festivos(auth);

                var registro = _ctrl.Consultar(key);

                if (registro == null)
                {
                    throw new ApplicationException("No se encontro registro: " + key);
                }

                JsonConvert.PopulateObject(values, registro);

                _ctrl.Actualizar(registro);

                return Request.CreateResponse(HttpStatusCode.OK);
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
        [Route("api/Festivos/Eliminar")]
        public HttpResponseMessage Eliminar(Guid IdSeguridad)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Festivos _TblFestivos = new Ctrl_Festivos(auth);

                TblFestivos TblFestivos = _TblFestivos.Consultar(IdSeguridad);

                TblFestivos = _TblFestivos.Eliminar(IdSeguridad);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    auth.App_Opcion_Usuario.Imprimir,
                    Datos = new
                    {
                        TblFestivos.IdSeguridad,
                        TblFestivos.DatFecha,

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
        [HttpDelete]
        [Route("api/Festivos/EliminarGrid")]
        //VERIFICAR EL TIPO DE VARIABLE DEL PARAMETRO
        public HttpResponseMessage EliminarGrid(FormDataCollection form)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Festivos _ctrl = new Ctrl_Festivos(auth);

                var key = Guid.Parse(form.Get("key"));

                _ctrl.Eliminar(key);

                return Request.CreateResponse(HttpStatusCode.OK);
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