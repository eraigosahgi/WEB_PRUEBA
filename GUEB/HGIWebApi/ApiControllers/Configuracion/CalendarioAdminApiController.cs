using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Configuracion;
using HGICtrlNomina.Maestros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.ApiControllers.Administracion;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{
    public class CalendarioAdminApiController : ApiController
    {
        private string CodigoOpcion = CodigosPermisos.Calendario;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConCalendario;//Permiso Contable
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosCalendario;//Permiso POS
                    break;
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsCalendario;//Permiso WMS
                    break;
                default:
                    CodigoOpcion = CodigosPermisos.Calendario; //Permiso administrativo
                    break;
            }
        }

        #region Consultar


        // GET: api/CalendarioAdminApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario _clase = new Ctrl_Calendario(auth);

                List<TblCalendarioAdm> datos = _clase.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(d => new
                        {
                            IdCalendario = string.Format("{0}-{1}", d.IntAno, d.IntPeriodo),
                            d.DatFechaFinal,
                            d.DatFechaInicial,
                            d.IntAno,
                            d.IntCambio,
                            d.IntDias,
                            d.IntFestivos,
                            d.IntMes,
                            d.IntPaaG,
                            d.IntPer,
                            d.IntPeriodo,
                            d.IntTasa,
                            StrTexto1 = (!string.IsNullOrEmpty(d.StrTexto1)) ? d.StrTexto1 : "",
                            StrTexto2 = (!string.IsNullOrEmpty(d.StrTexto2)) ? d.StrTexto2 : "",
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.IntPeriodo.ToString(),
                        Descripcion = d.IntPeriodo.ToString(),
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
        [Route("api/CalendarioAdmin/ConsultarAnyo")]
        public HttpResponseMessage ConsultarAnyo(bool valida_permiso = true)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario _clase = new Ctrl_Calendario(auth);

                var datos = _clase.Consultar().GroupBy(x => x.IntAno);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(d => new
                        {
                            d.Key
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.Key.ToString(),
                        Descripcion = d.Key.ToString(),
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

        // GET: api/CalendarioAdminApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/Consultar")]
        public HttpResponseMessage Consultar(short anyo, bool valida_permiso = true)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario _clase = new Ctrl_Calendario(auth);

                List<TblCalendarioAdm> datos = _clase.Consultar(anyo);

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = datos.Select(d => new
                        {
                            IdCalendario = string.Format("{0}-{1}", d.IntAno, d.IntPeriodo),
                            d.DatFechaFinal,
                            d.DatFechaInicial,
                            d.IntAno,
                            d.IntCambio,
                            d.IntDias,
                            d.IntFestivos,
                            d.IntMes,
                            d.IntPaaG,
                            d.IntPer,
                            d.IntPeriodo,
                            d.IntTasa,
                            StrTexto1 = (!string.IsNullOrEmpty(d.StrTexto1)) ? d.StrTexto1 : "",
                            StrTexto2 = (!string.IsNullOrEmpty(d.StrTexto2)) ? d.StrTexto2 : "",
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = datos.Select(d => new
                    {
                        Codigo = d.IntPeriodo.ToString(),
                        Descripcion = d.IntPeriodo.ToString(),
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


        // GET: api/CalendarioAdminApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/ConsultarPorCodigos")]
        public HttpResponseMessage ConsultarPorCodigos(short anyo, short periodo)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Calendario _clase = new Ctrl_Calendario(auth);

                List<TblCalendarioAdm> datos = _clase.Consultar(anyo);

                object resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = datos.Select(d => new
                    {
                        IdCalendario = string.Format("{0}-{1}", d.IntAno, d.IntPeriodo),
                        d.DatFechaFinal,
                        d.DatFechaInicial,
                        d.IntAno,
                        d.IntCambio,
                        d.IntDias,
                        d.IntFestivos,
                        d.IntMes,
                        d.IntPaaG,
                        d.IntPer,
                        d.IntPeriodo,
                        d.IntTasa,
                        StrTexto1 = (!string.IsNullOrEmpty(d.StrTexto1)) ? d.StrTexto1 : "",
                        StrTexto2 = (!string.IsNullOrEmpty(d.StrTexto2)) ? d.StrTexto2 : "",
                    })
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
        [Route("api/CalendarioAdmin/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario ctrl_calendario = new Ctrl_Calendario(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Calendario ctrl_calendario = new Ctrl_Calendario(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario ctrl_calendario = new Ctrl_Calendario(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/ConsultarNew")]
        public HttpResponseMessage ConsultarNew(DataSourceLoadOptions loadOptions, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario ctrl_calendario = new Ctrl_Calendario(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/ObtenerPeriodos")]
        public HttpResponseMessage ObtenerPeriodos(DataSourceLoadOptions loadOptions, int skip, int take, int anyo, bool valida_permiso = false)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Calendario ctrl_calendario = new Ctrl_Calendario(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions, anyo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("api/CalendarioAdmin/ObtenerPeriodos")]
        public HttpResponseMessage ObtenerPeriodos(DataSourceLoadOptions loadOptions, int anyo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Calendario ctrl_calendario = new Ctrl_Calendario(auth);
                var resultado = ctrl_calendario.Obtener(loadOptions, anyo);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        #endregion

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/CalendarioAdmin/Insertar")]
        public HttpResponseMessage Insertar(TblCalendarioAdm TblCalendarioAdm)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Calendario _objeto = new Ctrl_Calendario(auth);

                //Guardamos registro
                TblCalendarioAdm datos = _objeto.Insertar(TblCalendarioAdm);

                TblCalendarioEstado datos_estado = new TblCalendarioEstado();
                datos_estado.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                datos_estado.IntAno = TblCalendarioAdm.IntAno;
                datos_estado.IntPeriodo = TblCalendarioAdm.IntPeriodo;
                datos_estado.IntAplicativo = Convert.ToInt16(auth.App_Codigo);
                datos_estado.IntCerrado = 0;

                Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(auth);

                _parametros.CerrarCalendario(datos_estado);

                short aplicativo_local = 1;

                switch (datos_estado.IntAplicativo)
                {
                    case 23:
                    case 27:
                    case 28:
                        aplicativo_local = 1;
                        break;
                    case 24:
                        aplicativo_local = 2;
                        break;
                    case 25:
                        aplicativo_local = 3;
                        break;
                    case 26:
                        aplicativo_local = 4;
                        break;
                    default:
                        break;
                }

                TblCalendarioEstado datos_local = new TblCalendarioEstado();
                datos_local.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
                datos_local.IntAno = TblCalendarioAdm.IntAno;
                datos_local.IntPeriodo = TblCalendarioAdm.IntPeriodo;
                datos_local.IntAplicativo = aplicativo_local;
                datos_local.IntCerrado = 0;

                _parametros.CerrarCalendario(datos_local);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        IdCalendario = string.Format("{0}-{1}", datos.IntAno, datos.IntPeriodo),
                        datos.DatFechaFinal,
                        datos.DatFechaInicial,
                        datos.IntAno,
                        datos.IntCambio,
                        datos.IntDias,
                        datos.IntFestivos,
                        datos.IntMes,
                        datos.IntPaaG,
                        datos.IntPer,
                        datos.IntPeriodo,
                        datos.IntTasa,
                        StrTexto1 = (!string.IsNullOrEmpty(datos.StrTexto1)) ? datos.StrTexto1 : "",
                        StrTexto2 = (!string.IsNullOrEmpty(datos.StrTexto2)) ? datos.StrTexto2 : "",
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
        [Route("api/CalendarioAdmin/Actualizar")]
        public HttpResponseMessage Actualizar(TblCalendarioAdm TblCalendarioAdm, short anyo, short periodo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Calendario _objeto = new Ctrl_Calendario(auth);

                TblCalendarioAdm datos = _objeto.Actualizar(TblCalendarioAdm, anyo, periodo);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        IdCalendario = string.Format("{0}-{1}", datos.IntAno, datos.IntPeriodo),
                        datos.DatFechaFinal,
                        datos.DatFechaInicial,
                        datos.IntAno,
                        datos.IntCambio,
                        datos.IntDias,
                        datos.IntFestivos,
                        datos.IntMes,
                        datos.IntPaaG,
                        datos.IntPer,
                        datos.IntPeriodo,
                        datos.IntTasa,
                        StrTexto1 = (!string.IsNullOrEmpty(datos.StrTexto1)) ? datos.StrTexto1 : "",
                        StrTexto2 = (!string.IsNullOrEmpty(datos.StrTexto2)) ? datos.StrTexto2 : "",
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
        [Route("api/CalendarioAdmin/Eliminar")]
        public HttpResponseMessage Eliminar(short IntAno, short IntPeriodo)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Calendario _objeto = new Ctrl_Calendario(auth);

                TblCalendarioAdm datos = _objeto.Consultar(IntAno, IntPeriodo);

                Ctrl_Festivos _ctrlFestivos = new Ctrl_Festivos(auth);

                List<TblFestivos> festivosRelacionados = _ctrlFestivos.ConsultarFestivoEntreFechas((DateTime)datos.DatFechaInicial, (DateTime)datos.DatFechaFinal);

                foreach (var Festivo in festivosRelacionados)
                {
                    _ctrlFestivos.EliminarRelacionados(Festivo);
                }

                datos = _objeto.Eliminar(datos);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        IdCalendario = string.Format("{0}-{1}", datos.IntAno, datos.IntPeriodo),
                        datos.DatFechaFinal,
                        datos.DatFechaInicial,
                        datos.IntAno,
                        datos.IntCambio,
                        datos.IntDias,
                        datos.IntFestivos,
                        datos.IntMes,
                        datos.IntPaaG,
                        datos.IntPer,
                        datos.IntPeriodo,
                        datos.IntTasa,
                        StrTexto1 = (!string.IsNullOrEmpty(datos.StrTexto1)) ? datos.StrTexto1 : "",
                        StrTexto2 = (!string.IsNullOrEmpty(datos.StrTexto2)) ? datos.StrTexto2 : "",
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

    }
}
