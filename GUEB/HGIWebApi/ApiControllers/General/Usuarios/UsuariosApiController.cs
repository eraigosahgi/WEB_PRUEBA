using DevExtreme.AspNet.Mvc;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral.Administrativo;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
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
        private List<string> CodigoOpcionWS = new List<string>() { CodigosPermisosWS.Administrativo_Usuarios };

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
                case 28:
                    CodigoOpcion = CodigosPermisos.WmsUsuarios;//Permiso WMS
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
        public HttpResponseMessage SolicitarCambioClave(RespuestaLicenciaHappgi respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string url_plataforma, int app_origen = 1)
        {
            try
            {
                ModeloAutenticacion authentication = ConstruirModelo(respuesta_licenciamiento, usuario_codigo);

                HGIDataMigraciones.Migracion.ValidarCambios(authentication.Empresa_Identificacion, authentication.BD_Servidor, authentication.BD_Nombre, authentication.BD_Usuario, authentication.BD_Clave, authentication.App_Codigo, authentication.App_Edicion_Codigo, authentication.App_Usuario);

                Ctrl_Usuarios ctrl_usuarios = new Ctrl_Usuarios(authentication);

                string mail_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");

                TblUsuarios datos_usuario = ctrl_usuarios.SolicitarCambioClave(empresa_identificacion, usuario_codigo, url_plataforma, mail_defecto, app_origen);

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
                    IdTokenCo = d.IdTokenCo,
                    IdTokenNo = d.IdTokenNo,
                    IdTokenPos = d.IdTokenPos,
                    IdTokenCrm = d.IdTokenCrm,
                    IdTokenWms = d.IdTokenWms,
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
                    IntEmpresaCrm = d.IntEmpresaCrm,
                    IntEmpresaWms = d.IntEmpresaWms,
                    IntEstadoAd = d.IntEstadoAd,
                    IntEstadoAdmWeb = d.IntEstadoAdmWeb,
                    IntEstadoCo = d.IntEstadoCo,
                    IntEstadoCoWeb = d.IntEstadoCoWeb,
                    IntEstadoNoWeb = d.IntEstadoNoWeb,
                    IntEstadoPosWeb = d.IntEstadoPosWeb,
                    IntEstadoCrm = d.IntEstadoCrm,
                    IntEstadoWms = d.IntEstadoWms,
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
                    IntPeriodoCrm = d.IntPeriodoCrm,
                    IntPeriodoWms = d.IntPeriodoWms,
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
                    TipoLecturaTicket = d.IntTipoLecturaTicket,
                    IntMuestraImagenPv = d.IntMuestraImagenPv,
                    IntMuestraListaPrPv = d.IntMuestraListaPrPv,
                    IntListaPrecioPv = d.IntListaPrecioPv,
                    IntMuestraExistenciaTotalPv = d.IntMuestraExistenciaTotalPv,
                    IntMuestraBodegaPv = d.IntMuestraBodegaPv,
                    IntTiempoVistaConsultaPv = d.IntTiempoVistaConsultaPv
                });


                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, respuesta);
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
            catch (Exception excepcion)
            {
                return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
            }
        }


        [JwtAuthentication]
        [HttpPut]
        [Route("api/Usuarios/CambioSupervisor")]
        public HttpResponseMessage CambioSupervisor(string usuario, string pass)
        {
            try
            {
                AutenticacionRespuesta respuesta_token = JwtManager.CambiarSupervisor(usuario, pass, User);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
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
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #region Consultar
        [JwtAuthentication]
        [HttpGet]
        [Route("api/Usuarios/ObtenerUsuarioCP")]
        public HttpResponseMessage ObtenerUsuarioCP(bool validar_permiso = false)
        {
            try
            {
                //Metodo para actualizar el permiso según la aplicación
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

                string StrSql = string.Empty;

                StrSql += "SELECT " + Environment.NewLine;
                StrSql += "    IntMuestraImagenPv, " + Environment.NewLine;
                StrSql += "    IntMuestraListaPrPv, " + Environment.NewLine;
                StrSql += "    IntListaPrecioPv, " + Environment.NewLine;
                StrSql += "    IntMuestraExistenciaTotalPv, " + Environment.NewLine;
                StrSql += "    IntMuestraBodegaPv, " + Environment.NewLine;
                StrSql += "    IntTiempoVistaConsultaPv " + Environment.NewLine;
                StrSql += "FROM TblUsuarios " + Environment.NewLine;
                StrSql += "WHERE StrIdUsuario = '" + auth.App_Usuario + "'" + Environment.NewLine;

                var CMD1 = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
                DataTable dt_usuario = CMD1.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];             

                //Respuesta exitosa
                return Request.CreateResponse(HttpStatusCode.OK, dt_usuario);
            }
            catch (Exception e)
            {
                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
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
                            Usuario.StrArea,
                            Usuario.StrClave,
                            Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(Usuario.ColorUsuario).R, System.Drawing.Color.FromArgb(Usuario.ColorUsuario).G, System.Drawing.Color.FromArgb(Usuario.ColorUsuario).B, System.Drawing.Color.FromArgb(Usuario.ColorUsuario).A) + ")",
                            Usuario.StrMail,
                            Usuario.StrVendedor,
                            Usuario.IntTipoLecturaTicket,
                            Usuario.IntEstadoUsuario,
                            Usuario.OtrosUsuarios,
                            Usuario.IntMuestraImagenPv,
                            Usuario.IntMuestraListaPrPv,
                            Usuario.IntListaPrecioPv,
                            Usuario.IntMuestraExistenciaTotalPv,
                            Usuario.IntMuestraBodegaPv,
                            Usuario.IntTiempoVistaConsultaPv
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
        public HttpResponseMessage ConsultarActivos(DataSourceLoadOptions loadOptions, int skip, int take, string area = null, bool valida_permiso = false)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);
                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);
                var resultado = _usuario.ObtenerActivos(loadOptions, area);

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
        public HttpResponseMessage ConsultarActivos(DataSourceLoadOptions loadOptions, string area = null)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);
                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);
                var resultado = _usuario.ObtenerActivos(loadOptions, area);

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
        public HttpResponseMessage ConsultarPorCodigo(string codigo_usuario, bool valida_permiso = true)
        {
            try
            {

                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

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
                    Datos = Convertir(Usuario)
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

        #region Insertar
        [JwtAuthentication]
        [HttpPost]
        [Route("api/Usuarios/Insertar")]
        public HttpResponseMessage Insertar(TblUsuariosJS TblUsuarios)
        {

            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                TblUsuarios tabla_real = new TblUsuarios();

                tabla_real.IdSeguridad = TblUsuarios.IdSeguridad;
                tabla_real.StrIdUsuario = TblUsuarios.StrIdUsuario;
                tabla_real.StrNombre = TblUsuarios.StrNombre;
                tabla_real.StrArea = TblUsuarios.StrArea;
                tabla_real.StrClave = TblUsuarios.StrClave;
                tabla_real.StrMail = TblUsuarios.StrMail;
                tabla_real.StrVendedor = TblUsuarios.StrVendedor;
                tabla_real.IntTipoLecturaTicket = TblUsuarios.IntTipoLecturaTicket;
                tabla_real.IntEstadoUsuario = (short)TblUsuarios.IntEstadoUsuario;
                tabla_real.OtrosUsuarios = (short)TblUsuarios.OtrosUsuarios;
                tabla_real.IntMuestraImagenPv = TblUsuarios.IntMuestraImagenPv;
                tabla_real.IntMuestraListaPrPv = TblUsuarios.IntMuestraListaPrPv;
                tabla_real.IntListaPrecioPv = TblUsuarios.IntListaPrecioPv;
                tabla_real.IntMuestraExistenciaTotalPv = TblUsuarios.IntMuestraExistenciaTotalPv;
                tabla_real.IntMuestraBodegaPv = TblUsuarios.IntMuestraBodegaPv;
                tabla_real.IntTiempoVistaConsultaPv = TblUsuarios.IntTiempoVistaConsultaPv;

                var color = validarColor(TblUsuarios.Color);
                var rr = System.Drawing.Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.ColorUsuario = d;

                if (tabla_real.StrIdUsuario == tabla_real.StrClave)
                {
                    throw new ApplicationException("El usuario y la clave deben ser diferentes.");
                }

                ////Guardamos registro
                TblUsuarios Usuario = _usuario.Insertar(tabla_real);

                //Generamos respuesta de la petición
                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(Usuario)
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
                catch (Exception)
                {
                    return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
                }

                //Aqui debemos colocar el objeto con el que se va a responder
                return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
            }

        }
        #endregion

        #region Actualizar
        [JwtAuthentication]
        [HttpPut]
        [Route("api/Usuarios/ActualizarGeneral")]
        public HttpResponseMessage ActualizarGeneral(TblUsuariosJS TblUsuarios)
        {
            try
            {
                ActualizarPermisoAplicacion();

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

                Ctrl_Usuarios _usuario = new Ctrl_Usuarios(auth);

                TblUsuarios tabla_real = new TblUsuarios();

                tabla_real.IdSeguridad = TblUsuarios.IdSeguridad;
                tabla_real.StrIdUsuario = TblUsuarios.StrIdUsuario;
                tabla_real.StrNombre = TblUsuarios.StrNombre;
                tabla_real.StrArea = TblUsuarios.StrArea;
                tabla_real.StrClave = TblUsuarios.StrClave;
                tabla_real.StrMail = TblUsuarios.StrMail;
                tabla_real.StrVendedor = TblUsuarios.StrVendedor;
                tabla_real.IntTipoLecturaTicket = TblUsuarios.IntTipoLecturaTicket;
                tabla_real.IntEstadoUsuario = (short)TblUsuarios.IntEstadoUsuario;
                tabla_real.OtrosUsuarios = (short)TblUsuarios.OtrosUsuarios;
                tabla_real.IntMuestraImagenPv = TblUsuarios.IntMuestraImagenPv;
                tabla_real.IntMuestraListaPrPv = TblUsuarios.IntMuestraListaPrPv;
                tabla_real.IntListaPrecioPv = TblUsuarios.IntListaPrecioPv;
                tabla_real.IntMuestraExistenciaTotalPv = TblUsuarios.IntMuestraExistenciaTotalPv;
                tabla_real.IntMuestraBodegaPv = TblUsuarios.IntMuestraBodegaPv;
                tabla_real.IntTiempoVistaConsultaPv = TblUsuarios.IntTiempoVistaConsultaPv;

                var color = validarColor(TblUsuarios.Color);
                var rr = System.Drawing.Color.FromArgb(color.R, color.G, color.B);
                var d = rr.ToArgb();

                tabla_real.ColorUsuario = d;

                if (tabla_real.StrIdUsuario == tabla_real.StrClave)
                {
                    throw new ApplicationException("El usuario y la clave deben ser diferentes.");
                }

                TblUsuarios Usuario = _usuario.ActualizarGeneral(tabla_real);

                var resultado = new
                {
                    auth.App_Opcion_Usuario.Ingresar,
                    auth.App_Opcion_Usuario.Editar,
                    auth.App_Opcion_Usuario.Eliminar,
                    Datos = Convertir(Usuario)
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
                    Datos = Convertir(Usuario)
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


        #region Convertir

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">Lista de TblColores</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(List<TblUsuarios> result)
        {

            object resultado = result.Select(res => new
            {
                res.IdSeguridad,
                res.StrIdUsuario,
                res.StrNombre,
                res.StrArea,
                res.StrClave,
                Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.ColorUsuario).R, System.Drawing.Color.FromArgb(res.ColorUsuario).G, System.Drawing.Color.FromArgb(res.ColorUsuario).B, System.Drawing.Color.FromArgb(res.ColorUsuario).A) + ")",
                res.StrMail,
                res.StrVendedor,
                res.IntTipoLecturaTicket,
                res.IntEstadoUsuario,
                res.OtrosUsuarios,
                res.IntMuestraImagenPv,
                res.IntMuestraListaPrPv,
                res.IntListaPrecioPv,
                res.IntMuestraExistenciaTotalPv,
                res.IntMuestraBodegaPv,
                res.IntTiempoVistaConsultaPv,
            });

            return resultado;
        }

        /// <summary>
        /// Crea el objeto de retorno para la API
        /// </summary>
        /// <param name="result">TblColores</param>
        /// <returns>Objeto de retorno de API</returns>
        private static object Convertir(TblUsuarios res)
        {
            object resultado = new
            {
                res.IdSeguridad,
                res.StrIdUsuario,
                res.StrNombre,
                res.StrArea,
                res.StrClave,
                Color = "rgba(" + string.Format("{0}, {1}, {2}, {3}", System.Drawing.Color.FromArgb(res.ColorUsuario).R, System.Drawing.Color.FromArgb(res.ColorUsuario).G, System.Drawing.Color.FromArgb(res.ColorUsuario).B, System.Drawing.Color.FromArgb(res.ColorUsuario).A) + ")",
                res.StrMail,
                res.StrVendedor,
                res.IntTipoLecturaTicket,
                res.IntEstadoUsuario,
                res.OtrosUsuarios,
                res.IntMuestraImagenPv,
                res.IntMuestraListaPrPv,
                res.IntListaPrecioPv,
                res.IntMuestraExistenciaTotalPv,
                res.IntMuestraBodegaPv,
                res.IntTiempoVistaConsultaPv,
            };

            return resultado;
        }

        #endregion

        #region ConvertirColor
        //Se crea un objeto igual al original, pero se cambia el tipo de datos del color, para que pueda recibir el codigo del color del control de colores de devextreme
        public partial class TblUsuariosJS
        {
            public System.Guid IdSeguridad { get; set; }
            public string StrIdUsuario { get; set; }
            public string StrNombre { get; set; }
            public string StrArea { get; set; }
            public string StrClave { get; set; }
            public string Color { get; set; }
            public string StrMail { get; set; }
            public string StrVendedor { get; set; }
            public int IntEstadoUsuario { get; set; }
            public int OtrosUsuarios { get; set; }
            public short IntTipoLecturaTicket { get; set; }
            public short IntMuestraImagenPv { get; set; }
            public short IntMuestraListaPrPv { get; set; }
            public short IntListaPrecioPv { get; set; }
            public short IntMuestraExistenciaTotalPv { get; set; }
            public short IntMuestraBodegaPv { get; set; }
            public short IntTiempoVistaConsultaPv { get; set; }

        }

        private retorno_objeto validarColor(string color)
        {
            retorno_objeto resultado = new retorno_objeto();

            if (color.Contains("rgba"))
            {
                int IndexIni = color.IndexOf("(") + 1;
                int IndexFin = color.IndexOf(")") - IndexIni;

                string valoresStr = color.Substring(IndexIni, IndexFin);
                string[] valores = valoresStr.Split(',');

                resultado.R = int.Parse(valores[0]);
                resultado.G = int.Parse(valores[1]);
                resultado.B = int.Parse(valores[2]);

            }
            else
            {
                int IndexIni = color.IndexOf("R=") + 2;
                int IndexFin = color.IndexOf(",", IndexIni) - IndexIni;
                resultado.R = int.Parse(color.Substring(IndexIni, IndexFin));

                IndexIni = color.IndexOf("G=") + 2;
                IndexFin = color.IndexOf(",", IndexIni) - IndexIni;
                resultado.G = int.Parse(color.Substring(IndexIni, IndexFin));

                IndexIni = color.IndexOf("B=") + 2;
                IndexFin = color.IndexOf("]", IndexIni) - IndexIni;
                resultado.B = int.Parse(color.Substring(IndexIni, IndexFin));

            }

            return resultado;

        }

        private class retorno_objeto
        {
            public int R { get; set; }
            public int G { get; set; }
            public int B { get; set; }
        }

        #endregion

        #region Servicios Web
        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/Obtener")]
        public HttpResponseMessage Obtener(string usuario, string clave, string codigo_compania)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);
                Usuario info_usuario_detallado = ctrl_Usuarios.ObtenerUsuario(usuario, clave);

                if (info_usuario_detallado == null)
                    throw new ArgumentException(string.Format("No se encontró el Usuario, verifique el nombre de Usuario y Clave."));

                if (info_usuario_detallado.Estado == 0)
                    throw new ArgumentException(string.Format("El Usuario se encuentra en estado inactivo."));

                return Request.CreateResponse(HttpStatusCode.OK, info_usuario_detallado);
            }

            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/ObtenerDetallado")]
        public HttpResponseMessage ObtenerDetallado()
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);
                UsuarioDetallado info_usuario_detallado = ctrl_Usuarios.ObtenerUsuariosDetallado(auth.App_Usuario, auth.App_Parametros.UsuarioCodigoEmpresa.ToString());

                if (info_usuario_detallado == null)
                    throw new ArgumentException(string.Format("No se encontró el usuario, verifique el nombre de usuario y clave."));

                if (info_usuario_detallado.Estado == 0)
                    throw new ArgumentException(string.Format("El usuario se encuentra en estado inactivo."));

                return Request.CreateResponse(HttpStatusCode.OK, info_usuario_detallado);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/ObtenerLista")]
        public HttpResponseMessage ObtenerLista(string codigo_usuario, string codigo_estado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo_usuario))
                    throw new Exception("El Código del usuario es obligatorio.");
                if (string.IsNullOrWhiteSpace(codigo_estado))
                    throw new Exception("El Código del estado es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);
                List<UsuarioLista> lista_usuarios = ctrl_Usuarios.ObtenerLista(codigo_usuario, codigo_estado);

                return Request.CreateResponse(HttpStatusCode.OK, lista_usuarios);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/ObtenerUsuarios")]
        public HttpResponseMessage ObtenerUsuarios(string nombre_usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombre_usuario))
                    throw new Exception("El Código del Usuario es obligatorio.");

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);
                List<TblUsuarios> usuario = ctrl_Usuarios.ObtenerUsuarios(nombre_usuario);

                Usuario new_usuario = new Usuario();
                List<Usuario> lista_usuarios = (from usuarios in usuario select new_usuario.Convertir(usuarios)).ToList();

                return Request.CreateResponse(HttpStatusCode.OK, lista_usuarios);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/ActualizarTerceroSmart")]
        public HttpResponseMessage ActualizarTerceroSmart(string tercero)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tercero))
                    throw new ArgumentException(string.Format("El Tercero es obligatorio."));

                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);
                Usuario datos_usuario = ctrl_Usuarios.ActualizarTerceroSmart(auth.App_Usuario, tercero);

                return Request.CreateResponse(HttpStatusCode.OK, datos_usuario);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/SolicitarCambioClave")]
        public HttpResponseMessage SolicitarCambioClave(string usuario, string email, string compania, short empresa, string url_redireccion, string url_logo)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Usuario usuario_actualizado = new Usuario();
                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);

                bool respuesta_solicitud = false;

                if (ctrl_Usuarios.ValidarUsuario(usuario, email))
                {
                    usuario_actualizado = ctrl_Usuarios.ActualizarIdSeguridad(usuario);

                    if (usuario_actualizado != null)
                    {
                        respuesta_solicitud = ctrl_Usuarios.EmailRecuperacionClave(usuario_actualizado, url_redireccion, url_logo);
                    }
                }
                else
                    throw new ArgumentException(string.Format("No se encontraron los datos del usuario."));

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_solicitud);
            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.consulta);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, excepcion.Message);
            }
        }

        [JwtAuthentication]
        [HttpGet]
        [Route("Api/Usuarios/RestablecerClave")]
        public HttpResponseMessage RestablecerClave(Guid id_seguridad, string clave, string compania, short empresa)
        {
            try
            {
                ModeloAutenticacion auth = ValidacionesToken.ValidarPermisosWS(CodigoOpcionWS, true, Crud.Consultar, User);

                Ctrl_Usuarios ctrl_Usuarios = new Ctrl_Usuarios(auth);
                bool respuesta_solicitud = ctrl_Usuarios.RestablecerClaves(id_seguridad, clave);

                return Request.CreateResponse(HttpStatusCode.OK, respuesta_solicitud);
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