using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Administrativo;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
    public class UsuariosApiController : ApiController
    {

        private string CodigoOpcion = CodigosPermisos.Usuarios1;

        /// <summary>
        /// actualiza el permiso según la aplicación actual del Token
        /// </summary>
        private void ActualizarPermisoAplicacion()
        {
            int aplicacion = ValidacionesToken.ObtenerAplicacion(User);

            switch (aplicacion)
            {
                case 24:
                    CodigoOpcion = CodigosPermisos.ConUsuarios;//Permiso Contable
                    break;
                case 25:
                    CodigoOpcion = CodigosPermisos.NomUsuarios;//Permiso Nomina
                    break;
                case 26:
                    CodigoOpcion = CodigosPermisos.PosUsuarios;//Permiso POS
                    break;
				case 27:
					CodigoOpcion = CodigosPermisos.CrmUsuarios;//Permiso CRM
					break;
				default:
                    CodigoOpcion = CodigosPermisos.Usuarios1; //Permiso administrativo
                    break;
            }
        }

        // PUT: api/UsuariosApi
        [AllowAnonymous]
        [HttpPut]
        [Route("api/Usuarios/SolicitarCambioClave")]
        public HttpResponseMessage SolicitarCambioClave(RespuestaLicenciaHappgi respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string url_plataforma)
        {
            try
            {

                ModeloAutenticacion authentication = ConstruirModelo(respuesta_licenciamiento, usuario_codigo);

                HGIDataMigraciones.Migracion.ValidarCambios(authentication.Empresa_Identificacion, authentication.BD_Servidor, authentication.BD_Nombre, authentication.BD_Usuario, authentication.BD_Clave, authentication.App_Codigo, authentication.App_Edicion_Codigo, authentication.App_Usuario);

                HGICtrlGeneral.Usuarios.Ctrl_Usuarios ctrl_usuarios = new HGICtrlGeneral.Usuarios.Ctrl_Usuarios(authentication);

                string mail_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");

                TblUsuarios datos_usuario = ctrl_usuarios.SolicitarCambioClave(empresa_identificacion, usuario_codigo, url_plataforma, mail_defecto);

                List<TblUsuarios> lista_usuarios = new List<TblUsuarios>();

                if (datos_usuario != null)
                    lista_usuarios.Add(datos_usuario);

                var respuesta = lista_usuarios.Select(d => new
                {
                    ColorUsuario = d.ColorUsuario,
                    DatFechaSeguridad = d.DatFechaSeguridad,
                    DatFechaToken = d.DatFechaToken,
                    DatUaAd = d.DatUaAd,
                    DatUaCo = d.DatUaCo,
                    DatUaNo = d.DatUaNo,
                    DatUaPo = d.DatUaPo,
                    ExportarInformes = d.ExportarInformes,
                    Grafico = d.Grafico,
                    IdSeguridad = d.IdSeguridad,
                    IdToken = d.IdToken,
                    ImgUsuario = d.ImgUsuario,
                    IntAnoAd = d.IntAnoAd,
                    IntAnoCo = d.IntAnoCo,
                    IntAnoNo = d.IntAnoNo,
                    IntAnoPo = d.IntAnoPo,
                    IntAnulaDocumentos = d.IntAnulaDocumentos,
                    IntCapturaImpresora = d.IntCapturaImpresora,
                    IntCargarDatos = d.IntCargarDatos,
                    IntClick = d.IntClick,
                    IntCosto = d.IntCosto,
                    IntEliminaDocumentos = d.IntEliminaDocumentos,
                    IntEmpresaAd = d.IntEmpresaAd,
                    IntEmpresaCo = d.IntEmpresaCo,
                    IntEmpresaNo = d.IntEmpresaNo,
                    IntEmpresaPo = d.IntEmpresaPo,
                    IntEstadoAd = d.IntEstadoAd,
                    IntEstadoCo = d.IntEstadoCo,
                    IntEstadoNo = d.IntEstadoNo,
                    IntEstadoPo = d.IntEstadoPo,
                    IntEstadoUsuario = d.IntEstadoUsuario,
                    IntExportacion = d.IntExportacion,
                    IntImpresionDos = d.IntImpresionDos,
                    IntMensajeEnNuevo = d.IntMensajeEnNuevo,
                    IntModoCo = d.IntModoCo,
                    IntPerfil = d.IntPerfil,
                    IntPeriodoAd = d.IntPeriodoAd,
                    IntPeriodoCo = d.IntPeriodoCo,
                    IntPeriodoNo = d.IntPeriodoNo,
                    IntPeriodoPo = d.IntPeriodoPo,
                    IntProcesos = d.IntProcesos,
                    IntTiempo = d.IntTiempo,
                    IntUsuarioExterno = d.IntUsuarioExterno,
                    OtrosUsuarios = d.OtrosUsuarios,
                    StrArea = d.StrArea,
                    StrClave = d.StrClave,
                    StrEstacionAd = d.StrEstacionAd,
                    StrEstacionCo = d.StrEstacionCo,
                    StrEstacionNo = d.StrEstacionNo,
                    StrEstacionPo = d.StrEstacionPo,
                    StrIdUsuario = d.StrIdUsuario,
                    StrImpresora = d.StrImpresora,
                    StrMail = d.StrMail,
                    StrMoneda = (!string.IsNullOrEmpty(d.StrMoneda)) ? d.StrMoneda : "",
                    StrNombre = d.StrNombre,
                    StrTerceroSmart = d.StrTerceroSmart,
                    StrVendedor = d.StrVendedor,
                });


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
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

        // PUT: api/UsuariosApi
        [AllowAnonymous]
        [HttpPut]
        [Route("api/Usuarios/ValidarIdCambioClave")]
        public HttpResponseMessage ValidarIdCambioClave(RespuestaLicenciaHappgi respuesta_licenciamiento, Guid id_seguridad)
        {
            try
            {
                ModeloAutenticacion authentication = ConstruirModelo(respuesta_licenciamiento);

                HGICtrlGeneral.Usuarios.Ctrl_Usuarios ctrl_usuarios = new HGICtrlGeneral.Usuarios.Ctrl_Usuarios(authentication);
                bool respuesta = ctrl_usuarios.ValidarIdCambioClave(id_seguridad);

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);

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

        // PUT: api/UsuariosApi
        [AllowAnonymous]
        [HttpPut]
        [Route("api/Usuarios/RestablecerClave")]
        public HttpResponseMessage RestablecerClave(RespuestaLicenciaHappgi respuesta_licenciamiento, Guid id_seguridad, string usuario_clave)
        {
            try
            {
                ModeloAutenticacion authentication = ConstruirModelo(respuesta_licenciamiento);

                HGICtrlGeneral.Usuarios.Ctrl_Usuarios ctrl_usuarios = new HGICtrlGeneral.Usuarios.Ctrl_Usuarios(authentication);
                bool respuesta = ctrl_usuarios.RestablecerClave(id_seguridad, usuario_clave);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta);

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

        // PUT: api/UsuariosApi
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Usuarios/CambioEmpresa")]
        public HttpResponseMessage CambioEmpresa(short anyo, short periodo, short empresa_codigo, short modo, string valor_letras, string aplicacion)
        {
            try
            {

                AutenticacionRespuesta respuesta_token = JwtManager.CambiarEmpresa(anyo, periodo, empresa_codigo, modo, valor_letras, User, aplicacion);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpPut]
        [Route("api/Usuarios/CambioModulo")]
        public HttpResponseMessage CambioModulo(string codigo_app)
        {
            try
            {
                AutenticacionRespuesta respuesta_token = JwtManager.CambiarAplicacion(codigo_app, User);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }


        private ModeloAutenticacion ConstruirModelo(RespuestaLicenciaHappgi respuesta_licenciamiento, string usuario_codigo = "")
        {
            try
            {
                if (respuesta_licenciamiento == null)
                    throw new ApplicationException("Datos de conexión inválidos.");

                InformacionServidor info_servidor = new InformacionServidor();

                if (respuesta_licenciamiento.InfoServidor != null)
                {
                    info_servidor = respuesta_licenciamiento.InfoServidor;

                    if (string.IsNullOrWhiteSpace(info_servidor.Servidor))
                        throw new ApplicationException("Servidor Requerido.");

                    if (string.IsNullOrWhiteSpace(info_servidor.BaseDatos))
                        throw new ApplicationException("Base de Datos Requerida.");

                    if (string.IsNullOrWhiteSpace(info_servidor.UsuarioBd))
                        throw new ApplicationException("Usuario de Base de Datos Requerido.");

                    if (string.IsNullOrWhiteSpace(info_servidor.ClaveBaseDatos))
                        throw new ApplicationException("Clave de Base de Datos Requerida.");

                }

                Licencia licencia_autenticacion = respuesta_licenciamiento.LicenciasRegistradas.Where(x => x.Notificacion.Codigo == NotificacionCodigo.OK).FirstOrDefault();

                if (licencia_autenticacion == null)
                    throw new ApplicationException("No se encontró la licencia de uso del producto.");

                ModeloAutenticacion authentication = new ModeloAutenticacion(string.Empty, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, Convert.ToInt32(licencia_autenticacion.AplicacionCodigo), licencia_autenticacion.EdicionAplicativo, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.IP);

                authentication.App_Parametros = new AutenticacionParametros();
                // obtiene el parámetro de configuración para consultar la URL de Plataforma 
                authentication.App_Parametros.RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                return authentication;
            }
            catch (ExcepcionHgi e)
            {
                throw e;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        // GET: api/UsuariosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/Consultar")]
        public HttpResponseMessage Consultar(bool valida_permiso = true)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                List<TblUsuarios> Usuarios = _usuario.Consultar();

                object resultado;
                //Resultado de validación con permisos
                if (valida_permiso)
                {
                    resultado = new
                    {
                        auth.App_Opcion_Usuario.Ingresar,
                        auth.App_Opcion_Usuario.Editar,
                        auth.App_Opcion_Usuario.Eliminar,
                        Datos = Usuarios.Select(Usuario => new
                        {
                            Usuario.IdSeguridad,
                            Usuario.StrIdUsuario,
                            Usuario.StrNombre,
                            Usuario.StrClave,
                            Usuario.StrMail,
                            Usuario.StrVendedor,
                            Usuario.IntEstadoUsuario,
                            Usuario.OtrosUsuarios,
                        })
                    };
                }
                else
                {
                    //Resultado de validación sin permisos
                    resultado = Usuarios.Select(d => new
                    {
                        Codigo = d.StrIdUsuario,
                        Descripcion = d.StrNombre,
                        Usuario = d.StrVendedor,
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

        /// <summary>
        /// Método para obtener lista de Usuarios con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);
                var resultado = _usuario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Usuarios sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/ConsultarNew")]
        public HttpResponseMessage Consultar(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);
                var resultado = _usuario.Obtener(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        /// <summary>
        /// Método para obtener lista de Usuarios Activos con paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/ConsultarActivos")]
        public HttpResponseMessage ConsultarActivos(DataSourceLoadOptions loadOptions, int skip, int take, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);
                var resultado = _usuario.ObtenerActivos(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Método para obtener lista de Usuarios Activos sin paginación.
        /// </summary>
        /// <returns></returns>
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/ConsultarActivos")]
        public HttpResponseMessage ConsultarActivos(DataSourceLoadOptions loadOptions)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);
                var resultado = _usuario.ObtenerActivos(loadOptions);

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        // GET: api/UsuariosApi
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/ConsultarPorCodigo")]
        public HttpResponseMessage ConsultarPorCodigo(string codigo_usuario)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                if (string.IsNullOrEmpty(codigo_usuario))
                {
                    codigo_usuario = auth.App_Usuario;
                }

                TblUsuarios Usuario = _usuario.Consultar(codigo_usuario);

                //Resultado de validación con permisos

                var resultado = (new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        Usuario.IdSeguridad,
                        Usuario.StrIdUsuario,
                        Usuario.StrNombre,
                        Usuario.StrClave,
                        Usuario.StrMail,
                        Usuario.StrVendedor,
                        Usuario.IntEstadoUsuario,
                        Usuario.OtrosUsuarios,
                    }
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

        [JwtAuthentication]
        [HttpPost]
        [Route("api/Usuarios/Insertar")]
        public HttpResponseMessage Insertar(TblUsuarios TblUsuarios)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                ////Guardamos registro
                TblUsuarios Usuario = _usuario.Insertar(TblUsuarios);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        Usuario.IdSeguridad,
                        Usuario.StrIdUsuario,
                        Usuario.StrNombre,
                        Usuario.StrClave,
                        Usuario.StrMail,
                        Usuario.StrVendedor,
                        Usuario.IntEstadoUsuario,
                        Usuario.OtrosUsuarios,
                    }
                };
                //Respuesta correcta
                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (Exception e)
            {
                try
                {
                    if (e.InnerException.InnerException.ToString().Contains("PRIMARY KEY"))
                    {
                        return Request.CreateResponse(HttpStatusCode.InternalServerError, string.Format(" Ya existe un usuario con codigo {0} ", TblUsuarios.StrIdUsuario));
                    }
                }
                catch (Exception )
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }

        [JwtAuthentication]
        [HttpPut]
        [Route("api/Usuarios/ActualizarGeneral")]
        public HttpResponseMessage ActualizarGeneral(TblUsuarios TblUsuarios)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                TblUsuarios Usuario = _usuario.ActualizarGeneral(TblUsuarios);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        Usuario.IdSeguridad,
                        Usuario.StrIdUsuario,
                        Usuario.StrNombre,
                        Usuario.StrClave,
                        Usuario.StrMail,
                        Usuario.StrVendedor,
                        Usuario.IntEstadoUsuario,
                        Usuario.OtrosUsuarios,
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
        [Route("api/Usuarios/Eliminar")]
        public HttpResponseMessage Eliminar(Guid IdSeguridad)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Eliminar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                TblUsuarios Usuario = _usuario.Eliminar(IdSeguridad);

                if (Usuario == null)
                    throw new ApplicationException("No se encontraron datos.");


                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = new
                    {
                        Usuario.IdSeguridad,
                        Usuario.StrIdUsuario,
                        Usuario.StrNombre,
                        Usuario.StrClave,
                        Usuario.StrMail,
                        Usuario.StrVendedor,
                        Usuario.IntEstadoUsuario,
                        Usuario.OtrosUsuarios,
                    }
                };

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeAdicional);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }


        [JwtAuthentication]
        [HttpPut]
        [Route("api/Usuarios/CerrarSession")]
        public HttpResponseMessage CerrarSession()
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                bool Usuario = _usuario.CerrarSession(auth.App_Usuario);

                return Request.CreateResponse(HttpStatusCode.OK, "Session cerrada de manera exitosa");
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
        [Route("api/Usuarios/DesconectarUsuario")]
        public HttpResponseMessage DesconectarUsuario(string usuario)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Actualizar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                bool Usuario = _usuario.CerrarSession(usuario);

                return Request.CreateResponse(HttpStatusCode.OK, "Session cerrada de manera exitosa");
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
        [Route("api/Usuarios/NumUsuariosConectados")]
        public HttpResponseMessage NumUsuariosConectados()
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                //List<TblUsuarios> Usuarios = _usuario.NumUsuariosConectados(auth.App_Usuario);

                //foreach (var item in Usuarios)
                //{


                //    TblUsuarios usuarios = new TblUsuarios();

                //    usuarios.StrNombre = item.StrNombre;

                //    try
                //    {
                //        _usuario.NumUsuariosConectados(auth.App_Usuario);
                //    }
                //    catch (ExcepcionHgi e)
                //    {
                //        //Aqui debemos colocar el objeto con el que se va a responder
                //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
                //    }
                //    catch (Exception e)
                //    {
                //        //Aqui debemos colocar el objeto con el que se va a responder
                //        return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                //    }

                //}

                List<UsuariosConectados> Lista_UsuariosConectados = new List<UsuariosConectados>();

                UsuariosConectados Obj_UsuariosConectados = new UsuariosConectados();

                //Administrativo
                List<TblUsuarios> tabla_Usuario = _usuario.UsuariosConectadosAd(auth.App_Usuario);

                foreach (var item in tabla_Usuario)
                {
                    Obj_UsuariosConectados = new UsuariosConectados();
                    Obj_UsuariosConectados.Usuario = item.StrNombre;
                    Obj_UsuariosConectados.Modulo = "Administración";

                    Lista_UsuariosConectados.Add(Obj_UsuariosConectados);
                }
                //Contable
                tabla_Usuario = _usuario.UsuariosConectadosCo(auth.App_Usuario);

                foreach (var item in tabla_Usuario)
                {
                    Obj_UsuariosConectados = new UsuariosConectados();
                    Obj_UsuariosConectados.Usuario = item.StrNombre;
                    Obj_UsuariosConectados.Modulo = "Contabilidad";

                    Lista_UsuariosConectados.Add(Obj_UsuariosConectados);
                }

                //Nomina
                tabla_Usuario = _usuario.UsuariosConectadosNo(auth.App_Usuario);

                foreach (var item in tabla_Usuario)
                {
                    Obj_UsuariosConectados = new UsuariosConectados();
                    Obj_UsuariosConectados.Usuario = item.StrNombre;
                    Obj_UsuariosConectados.Modulo = "Nómina";

                    Lista_UsuariosConectados.Add(Obj_UsuariosConectados);
                }
                //Pos
                tabla_Usuario = _usuario.UsuariosConectadosPo(auth.App_Usuario);

                foreach (var item in tabla_Usuario)
                {
                    Obj_UsuariosConectados = new UsuariosConectados();
                    Obj_UsuariosConectados.Usuario = item.StrNombre;
                    Obj_UsuariosConectados.Modulo = "Pos";

                    Lista_UsuariosConectados.Add(Obj_UsuariosConectados);
                }

                var resultado = Lista_UsuariosConectados.Select(usuarios => new
                {
                    Usuario = usuarios.Usuario,
                    Modulo = usuarios.Modulo
                });

                return Request.CreateResponse(HttpStatusCode.OK, resultado);
            }
            catch (ExcepcionHgi e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
            }
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }


        class UsuariosConectados
        {
            public string Usuario { get; set; }

            public string Modulo { get; set; }
        }






    }
}
