using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using HGICtrlUtilidades;
using HGICtrlGeneral.Usuarios;
using HGIWebApi.Objects;
using HGIData.Modelo;
using HGICtrlGeneral;
using System.Collections.Generic;
using System.Linq;
using HGIWebApi.ApiControllers;
using HGIWebApi.Controllers.Autenticacion;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades.Recursos;
using System.Net;
using System.IO;
using HGICtrlUtilidades.Funciones;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades.Objetos;

namespace WebApi.Jwt
{
    public static class JwtManager
    {
        /// <summary>
        /// Use the below code to generate symmetric Secret Key
        ///     var hmac = new HMACSHA256();
        ///     var key = Convert.ToBase64String(hmac.Key);
        /// </summary>
        private const string Secret = "db3OIsj+BXE9NZDy0t8W3TcNekrF+2d/1sFnWG4HnV8TZY30iTOdtVWJG8abWvB1GlOgJuQZdcF2Luqm/hccMw==";


        /// <summary>
        /// Genera el token de autenticación del usuario
        /// </summary>
        /// <param name="respuesta_licenciamiento"></param>
        /// <param name="empresa_identificacion"></param>
        /// <param name="usuario_codigo"></param>
        /// <param name="usuario_clave"></param>
        /// <param name="codigo_app"></param>
        /// <param name="almacenar_licencia"></param>
        /// <param name="cambio_modulo"></param>
        /// <param name="usuario_add">para generar un segundo token con cambio de usuario</param> 
        /// <returns></returns>
        public static AutenticacionRespuesta GenerateToken(RespuestaLicenciaHappgi respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string usuario_clave, string codigo_app = "", bool almacenar_licencia = false, bool cambio_modulo = false, bool usuario_add = false)
        {
            AutenticacionRespuesta respuesta_token = new AutenticacionRespuesta();

            try
            {
                if (almacenar_licencia)
                {
                    try
                    {
                        string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                        string ruta_licencia = string.Format(@"{0}\{1}\{2}", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");
                        string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, empresa_identificacion);
                        Cl_ValidacionesLicencia.AlmacenarLicencia(ruta_licencia, ruta_licencia_completa, respuesta_licenciamiento);
                    }
                    catch (Exception)
                    {
                    }
                }

                if (string.IsNullOrWhiteSpace(empresa_identificacion))
                    throw new ApplicationException("Identificación de la empresa inválido.");

                if (string.IsNullOrWhiteSpace(usuario_codigo))
                    throw new ApplicationException("Código de usuario inválido.");

                if (string.IsNullOrWhiteSpace(usuario_clave))
                    throw new ApplicationException("Clave de acceso inválida.");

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

                    Licencia licencia_autenticacion = new Licencia();

                    if (string.IsNullOrWhiteSpace(codigo_app))
                    {
                        licencia_autenticacion = respuesta_licenciamiento.LicenciasRegistradas.Where(x => x.Notificacion.Codigo == NotificacionCodigo.OK).FirstOrDefault();
                    }
                    else
                    {
                        licencia_autenticacion = respuesta_licenciamiento.LicenciasRegistradas.Where(x => x.AplicacionCodigo.Equals(codigo_app)).FirstOrDefault();
                        if (licencia_autenticacion.Notificacion.Codigo != NotificacionCodigo.OK)
                            throw new ApplicationException(licencia_autenticacion.Notificacion.Mensaje);
                    }

                    if (licencia_autenticacion == null)
                        throw new ApplicationException("No se encontró la licencia de uso del producto.");

                    ModeloAutenticacion authentication = new ModeloAutenticacion(empresa_identificacion, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, Convert.ToInt32(licencia_autenticacion.AplicacionCodigo), licencia_autenticacion.EdicionAplicativo, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.IP);

                    Ctrl_Usuarios ctrl_usuario = new Ctrl_Usuarios(authentication);
                    TblUsuarios datos_usuarios = ctrl_usuario.Consultar(usuario_codigo, usuario_clave);
                    if (datos_usuarios == null)
                        throw new ApplicationException("Usuario o clave incorrectos.");

                    if (datos_usuarios.IntEstadoUsuario == 0)
                        throw new ApplicationException("El usuario se encuentra inactivo.");

                    if (usuario_codigo == usuario_clave)
                    {
                        throw new ApplicationException("Es necesario cambiar la contraseña.");
                    }

                    ///Esta validacion es para que no se cambie el aplicativo cuando se esta cambiando de periodo o empresa
                    if (!string.IsNullOrEmpty(codigo_app))
                    {
                        try
                        {
                            datos_usuarios.IntUltAppAuth = Convert.ToInt16(codigo_app);
                        }
                        catch (Exception)
                        {                            
                        }
                    }

                    if (datos_usuarios.IntUltAppAuth != null)
                    {
                        if ((datos_usuarios.IntUltAppAuth != authentication.App_Codigo) && !usuario_add)
                        {
                            licencia_autenticacion = respuesta_licenciamiento.LicenciasRegistradas.Where(x => x.AplicacionCodigo.Equals(datos_usuarios.IntUltAppAuth.ToString())).FirstOrDefault();


                            if (licencia_autenticacion == null)
                                licencia_autenticacion = respuesta_licenciamiento.LicenciasRegistradas.FirstOrDefault();

                            authentication = new ModeloAutenticacion(empresa_identificacion, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, Convert.ToInt16(datos_usuarios.IntUltAppAuth), licencia_autenticacion.EdicionAplicativo, usuario_codigo, MotorBd.Sql, true, respuesta_licenciamiento.IP);

                        }
                    }
                    List<TblUsuarios> lista_usuario = new List<TblUsuarios>();
                    lista_usuario.Add(datos_usuarios);

                    short Modulo = Convert.ToInt16(licencia_autenticacion.AplicacionCodigo);

                    ///*********************************
                    //obtenemos los usuarios conectados					
                    var numero_usuarios_conectados = ctrl_usuario.NumUsuariosConectados(usuario_codigo);
                    short periodo_actual_modulo = 0, anyo_actual_modulo = 0, empresa_actual_modulo = 0;
                    Guid id_token = Guid.NewGuid();

                    int total_usuarios_conectados = numero_usuarios_conectados.Count();

                    Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(authentication);
                    Ctrl_Calendario ctrl_calendario_ad = new Ctrl_Calendario(authentication);
                    TblCalendarioAdm datos_calendario_ad = null;

                    Ctrl_CalendarioNom ctrl_calendario_nom = new Ctrl_CalendarioNom(authentication);
                    TblCalendarioNom datos_calendario_nom = null;

                    try
                    {
                        //creamos un nuevo guid en el campo idToken, para validar en los permisos si ingreso el mismo usuario en otra sesión.
                        if (!cambio_modulo && !usuario_add)
                        {
                            datos_usuarios.IntEstadoAdmWeb = 0;
                            datos_usuarios.IntEstadoCoWeb = 0;
                            datos_usuarios.IntEstadoNoWeb = 0;
                            datos_usuarios.IntEstadoPosWeb = 0;
                            datos_usuarios.IntEstadoCrm = 0;
                            datos_usuarios.IntEstadoWms = 0;
                            datos_usuarios.IntEstadoPh = 0;
                        }


                        //Creamos una lista para valida rcual fue el ultimo modulo usado
                        /*List<UltimoIngreso> Lista_UltimoIngreso = new List<UltimoIngreso>()  {
							new UltimoIngreso { modulo= 23,  fecha=datos_usuarios.DatUaAd},
							new UltimoIngreso { modulo= 24,  fecha=datos_usuarios.DatUaCo},
							new UltimoIngreso { modulo= 25,  fecha=datos_usuarios.DatUaNo},
							new UltimoIngreso { modulo= 26,  fecha=datos_usuarios.DatUaPo }
						};

						//Validamos cual fue el ultimo modulo al que ingreso el usuario
						Modulo = Lista_UltimoIngreso.OrderByDescending(x => x.fecha).FirstOrDefault().modulo;*/


                        //Colocamos todos los modulos usados en cero(0) para colocar en 1(en uso o conectado) solo al modulo actual
                        switch (Modulo)
                        {
                            case 23:
                                //Administración Web
                                datos_usuarios.IdToken = id_token;
                                periodo_actual_modulo = datos_usuarios.IntPeriodoAd;
                                anyo_actual_modulo = datos_usuarios.IntAnoAd;
                                empresa_actual_modulo = datos_usuarios.IntEmpresaAd;
                                datos_usuarios.IntEstadoAdmWeb = 1;
                                datos_usuarios.DatUaAd = Cl_Fecha.GetFecha();
                                break;

                            case 24:
                                //Contabilidad Web
                                datos_usuarios.IdTokenCo = id_token;
                                periodo_actual_modulo = datos_usuarios.IntPeriodoCo;
                                anyo_actual_modulo = datos_usuarios.IntAnoCo;
                                empresa_actual_modulo = datos_usuarios.IntEmpresaCo;
                                datos_usuarios.IntEstadoCoWeb = 1;
                                datos_usuarios.DatUaCo = Cl_Fecha.GetFecha();
                                break;

                            case 25:
                                //Contabilidad Nómina
                                datos_usuarios.IdTokenNo = id_token;
                                periodo_actual_modulo = datos_usuarios.IntPeriodoNo;
                                anyo_actual_modulo = datos_usuarios.IntAnoNo;
                                empresa_actual_modulo = datos_usuarios.IntEmpresaNo;
                                datos_usuarios.IntEstadoNoWeb = 1;
                                datos_usuarios.DatUaNo = Cl_Fecha.GetFecha();
                                break;

                            case 26:
                                //Pos Web
                                if (datos_usuarios.IntPeriodoPo == 0 || datos_usuarios.IntAnoPo == 0 || datos_usuarios.IntEmpresaPo == 0)
                                {
                                    DateTime fechaActual = DateTime.Now;

                                    short añoActual = Convert.ToInt16(fechaActual.Year);
                                    short periodoActual = Convert.ToInt16(fechaActual.Month);

                                    datos_calendario_ad = ctrl_calendario_ad.Consultar(añoActual, periodoActual);

                                    if (datos_calendario_ad == null)
                                    {
                                        TblCalendarioAdm nuevoRegistro = new TblCalendarioAdm
                                        {
                                            IntAno = añoActual,
                                            IntPeriodo = periodoActual,
                                        };

                                        ctrl_calendario_ad.Insertar(nuevoRegistro);

                                        periodo_actual_modulo = periodoActual;
                                        anyo_actual_modulo = añoActual;

                                    }
                                    else
                                    {
                                        periodo_actual_modulo = datos_calendario_ad.IntPeriodo;
                                        anyo_actual_modulo = datos_calendario_ad.IntAno;
                                    }

                                    if (datos_usuarios.IntEmpresaPo == 0)
                                    {
                                        var empresas = ctrl_empresas.Consultar();
                                        if (empresas != null && empresas.Count > 0)
                                        {
                                            datos_usuarios.IntEmpresaPo = empresas[0].IntIdEmpresa;
                                        }
                                        else
                                            throw new ApplicationException("No se encontraron empresas");
                                    }

                                    empresa_actual_modulo = datos_usuarios.IntEmpresaPo;
                                    datos_usuarios.IntAnoPo = anyo_actual_modulo;
                                    datos_usuarios.IntPeriodoPo = periodo_actual_modulo;
                                    datos_usuarios.IntEstadoPosWeb = 1;
                                    datos_usuarios.DatUaPo = Cl_Fecha.GetFecha();
                                }
                                else
                                {
                                    periodo_actual_modulo = datos_usuarios.IntPeriodoPo;
                                    anyo_actual_modulo = datos_usuarios.IntAnoPo;
                                    empresa_actual_modulo = datos_usuarios.IntEmpresaPo;
                                    datos_usuarios.IntEstadoPosWeb = 1;
                                    datos_usuarios.DatUaPo = Cl_Fecha.GetFecha();
                                }

                                datos_usuarios.IdTokenPos = id_token;

                                break;

                            case 27:
                                //CRM Web
                                datos_usuarios.IdTokenCrm = id_token;
                                periodo_actual_modulo = datos_usuarios.IntPeriodoCrm;
                                anyo_actual_modulo = datos_usuarios.IntAnoCrm;
                                empresa_actual_modulo = datos_usuarios.IntEmpresaCrm;
                                datos_usuarios.IntEstadoCrm = 1;
                                datos_usuarios.DatUaAd = Cl_Fecha.GetFecha();
                                break;

                            case 28:
                                //WMS Web
                                datos_usuarios.IdTokenWms = id_token;
                                periodo_actual_modulo = datos_usuarios.IntPeriodoWms;
                                anyo_actual_modulo = datos_usuarios.IntAnoWms;
                                empresa_actual_modulo = datos_usuarios.IntEmpresaWms;
                                datos_usuarios.IntEstadoWms = 1;
                                datos_usuarios.DatUaAd = Cl_Fecha.GetFecha();
                                break;

                            default:
                                break;
                        }

                        //Actualizamos la información del usaurio
                        ctrl_usuario.Actualizar(datos_usuarios);

                        //Proceso para validar la existencia de la empresa asociada al usuario según el modulo.
                        TblEmpresas empresa_usuario = ctrl_empresas.Consultar(empresa_actual_modulo);

                        if (empresa_usuario == null)
                            respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.ERROR_EMPRESA_INEXISTENTE, new Exception(string.Format("No se encontró registrada la empresa {0} asociada al usuario para {1}.", empresa_actual_modulo, licencia_autenticacion.AplicacionDescripcion)));
                        else
                        {
                            //Proceso para validar la existencia del calendario
                            switch (Modulo)
                            {
                                case 23:
                                case 24:
                                case 26:
                                case 27:
                                case 28:
                                    {
                                        datos_calendario_ad = ctrl_calendario_ad.Consultar(anyo_actual_modulo, periodo_actual_modulo);

                                        if (datos_calendario_ad == null)
                                            respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.ERROR_CALENDARIO_INEXISTENTE, new Exception(string.Format("No se encontró registrado el periodo {0} para el año {1}.", periodo_actual_modulo, anyo_actual_modulo)));

                                        break;
                                    }
                                case 25:
                                    {
                                        authentication.App_Parametros = new AutenticacionParametros();
                                        authentication.App_Parametros.UsuarioCodigoEmpresa = empresa_actual_modulo;
                                        datos_calendario_nom = ctrl_calendario_nom.Consultar(anyo_actual_modulo, periodo_actual_modulo);
                                        if (datos_calendario_nom == null)
                                            respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.ERROR_CALENDARIO_INEXISTENTE, new Exception(string.Format("No se encontró registrado el periodo {0} para el año {1}.", periodo_actual_modulo, anyo_actual_modulo)));

                                        break;
                                    }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        throw new ApplicationException(e.Message);
                    }
                    //***********************************					
                    string json_usuario = JsonConvert.SerializeObject(lista_usuario.Select(item => new
                    {
                        item.StrIdUsuario,
                        item.StrNombre,
                        item.StrMail,
                        item.IntPerfil,
                        IntEmpresaAd = empresa_actual_modulo,
                        IntAnoAd = anyo_actual_modulo,
                        IntPeriodoAd = periodo_actual_modulo,
                        item.IntModoCo,
                        item.StrMoneda,
                        Aplicacion = licencia_autenticacion.AplicacionCodigo,
                        DescripcionPeriodoNomia = (licencia_autenticacion.AplicacionCodigo == "25") ? Cl_Versiones.DetallesPeriodoNomina(empresa_actual_modulo, authentication.BD_Servidor, authentication.BD_Nombre, authentication.BD_Usuario, authentication.BD_Clave, authentication.App_Usuario, anyo_actual_modulo, periodo_actual_modulo) : string.Empty,

                        FechaIPeriodo = (Modulo == 25) ? ((datos_calendario_nom != null) ? datos_calendario_nom.DatFechaInicial : Cl_Fecha.GetFecha()) :
                        ((datos_calendario_ad != null) ? datos_calendario_ad.DatFechaInicial : Cl_Fecha.GetFecha()),

                        FechaFPeriodo = (Modulo == 25) ? ((datos_calendario_nom != null) ? datos_calendario_nom.DatFechaFinal : Cl_Fecha.GetFecha()) :
                        ((datos_calendario_ad != null) ? datos_calendario_ad.DatFechaFinal : Cl_Fecha.GetFecha()),
                        item.IntTipoLecturaTicket
                    }));
                    respuesta_token.DatosUsuario = json_usuario;

                    List<TblEmpresas> listado_empresas = ctrl_empresas.Consultar();
                    string json_empresas = JsonConvert.SerializeObject(listado_empresas.Select(item => new
                    {
                        item.IntIdEmpresa,
                        item.StrEmpresa,
                        item.StrTipoId,
                        item.StrNit,
                        item.Logo
                    }));

                    respuesta_token.ListadoEmpresas = json_empresas;

                    string json_modulos = JsonConvert.SerializeObject(respuesta_licenciamiento.LicenciasRegistradas.Select(item => new
                    {
                        item.AplicacionCodigo,
                        item.AplicacionDescripcion,
                        item.EdicionAplicativo,
                        item.EdicionDescripcion,
                        item.EstadoLicencia,
                        item.Notificacion,
                        AplicacionIcono = (item.AplicacionCodigo.Equals(CodigosAplicativo.Happgi.GetHashCode().ToString())) ? "icon-cogs"
                        : (item.AplicacionCodigo.Equals(CodigosAplicativo.HappgiContable.GetHashCode().ToString())) ? "icon-stats-growth"
                        : (item.AplicacionCodigo.Equals(CodigosAplicativo.HappgiNomina.GetHashCode().ToString())) ? "icon-coins"
                        : (item.AplicacionCodigo.Equals(CodigosAplicativo.HappgiPos.GetHashCode().ToString())) ? "icon-typewriter"
                        : (item.AplicacionCodigo.Equals(CodigosAplicativo.HappgiCRM.GetHashCode().ToString())) ? "icon-users4"
                        : (item.AplicacionCodigo.Equals(CodigosAplicativo.HappgiWMS.GetHashCode().ToString())) ? "icon-truck" : ""
                    }));

                    respuesta_token.ListadoModulos = json_modulos;

                    try
                    {
                        var symmetricKey = Convert.FromBase64String(Secret);
                        var tokenHandler = new JwtSecurityTokenHandler();

                        var now = Cl_Fecha.GetFecha();
                        //Se suman 330 minutos para la creación de la fecha de expiración del token ya que este es el rango minimo de tiempo en minutos
                        // Luego se restan estos minutos en la validacion de la fecha.

                        TblEmpresas empresa_actual = listado_empresas.Where(item => item.IntIdEmpresa == datos_usuarios.IntEmpresaAd).FirstOrDefault();

                        int tiempo_token = 1440;

                        //Validamos que la ultima empresa donde estaba el usuario logeado exista, de lo contrario el tiempo del token debe quedar por defecto ya que si no esto genera un error.
                        if (empresa_actual != null)
                        {
                            if (empresa_actual.IntTiempoToken > 720)
                                tiempo_token = empresa_actual.IntTiempoToken;
                        }

                        var Exp = now.AddMinutes(Convert.ToInt32(tiempo_token + 330));

                        bool periodo_de_gracia = false;
                        ////Se valida si el cliente esta en periodo de gracia
                        if (DateTime.Now > respuesta_licenciamiento.FechaVencimiento.AddDays(1))
                        {
                            authentication.Periodo_de_gracia = true;
                            periodo_de_gracia = true;
                        }

                        var tokenDescriptor = new SecurityTokenDescriptor
                        {
                            Subject = new ClaimsIdentity(new[]
                                    {
                            new Claim("IdentificacionEmpresa",empresa_identificacion),
                            new Claim("CodigoUsuario",usuario_codigo),
                            new Claim("ClaveUsuario",usuario_clave),
                            new Claim("ServidorBd", info_servidor.Servidor),
                            new Claim("BaseDatos",info_servidor.BaseDatos),
                            new Claim("ClaveBd",info_servidor.ClaveBaseDatos),
                            new Claim("UsuarioBd",info_servidor.UsuarioBd),
                            new Claim("CodigoAplicativo",licencia_autenticacion.AplicacionCodigo.ToString()),
                            new Claim("EdicionAplicativo",licencia_autenticacion.EdicionAplicativo.ToString()),
                            new Claim("IpServicios",respuesta_licenciamiento.IP),
                            new Claim("CodigoCia","-1"),

                            new Claim("UsuarioCodigoEmpresa",empresa_actual_modulo.ToString()),
                            new Claim("UsuarioAnyo",anyo_actual_modulo.ToString()),
                            new Claim("UsuarioPeriodo",periodo_actual_modulo.ToString()),
                            new Claim("UsuarioEstado", datos_usuarios.IntEstadoAd.ToString()),
                            new Claim("UsuarioEstacion",(datos_usuarios.StrEstacionAd == null) ? string.Empty:datos_usuarios.StrEstacionAd.ToString()),
                            new Claim("UsuarioFechaUa",(datos_usuarios.DatUaAd==null)? Cl_Fecha.GetFecha().ToString():datos_usuarios.DatUaAd.ToString()),
                            new Claim("UsuarioToken", id_token.ToString()),
                            new Claim("UsuarioModulo",Modulo.ToString()),
                            new Claim("NumeroAccesosApp",licencia_autenticacion.NumeroAccesos.ToString()),
                            new Claim("NumeroEmpresasApp",licencia_autenticacion.NumeroEmpresas.ToString()),
                            new Claim("NumeroCompaniasApp",licencia_autenticacion.NumeroCompanias.ToString()),
                            new Claim("PeriodoDeGracia",periodo_de_gracia.ToString()),


                        }),

                            Expires = Exp,
                            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
                        };

                        var stoken = tokenHandler.CreateToken(tokenDescriptor);
                        var token = tokenHandler.WriteToken(stoken);

                        if (string.IsNullOrWhiteSpace(token))
                            throw new ApplicationException("Error al generar el token de acceso.");

                        respuesta_token.JwtToken = token;

                        if (!usuario_add)
                        {
                            Ctrl_Menu Menu = new Ctrl_Menu();

                            respuesta_token.Menu = Menu.ActivarMenu(authentication, usuario_codigo);
                        }
                        respuesta_token.PasswordExpiration = Cl_Fecha.GetFecha().AddMinutes(tiempo_token);

                    }
                    catch (Exception excepcion)
                    {
                        respuesta_token.JwtToken = string.Empty;
                        respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
                    }

                    ////Validamos si la cantidad de usuarios conectados es mayor o igual a la cantidad de usuarios de la licencia.
                    //if (total_usuarios_conectados >= licencia_autenticacion.NumeroAccesos)
                    //{
                    //    //Si el usuario tiene el permiso de asignar permisos, entonces le permitimos desconectar usuarios.(Se debe definir el permiso)
                    //    string opc_permisos_usuario = string.Empty;

                    //    switch (Modulo)
                    //    {
                    //        case 23:
                    //            opc_permisos_usuario = "2310512";
                    //            break;
                    //        case 24:
                    //            opc_permisos_usuario = "2420512";
                    //            break;
                    //        case 25:
                    //            opc_permisos_usuario = "2530512";
                    //            break;
                    //        case 26:
                    //            opc_permisos_usuario = "2640512";
                    //            break;
                    //        case 27:
                    //            opc_permisos_usuario = "2710612";
                    //            break;
                    //        case 28:
                    //            opc_permisos_usuario = "2310512";
                    //            break;
                    //        default:
                    //            break;
                    //    }

                    //    Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(authentication);
                    //    PermisoUsuario permiso = ctrl_permisos.ConsultarPorUsuario(datos_usuarios.StrIdUsuario, opc_permisos_usuario).FirstOrDefault();
                    //    //var permiso = datos_usuarios.TblOpcXUsuario.Where(x => x.Opcion == opc_permisos_usuario && x.Activado == true).FirstOrDefault();
                    //    if (permiso != null)
                    //    {
                    //        if (permiso.Activado)
                    //        {
                    //            var result = new
                    //            {
                    //                Mensaje = "No hay accesos disponibles",
                    //                respuesta_token,
                    //                Usuarios = numero_usuarios_conectados.Select(d => new
                    //                {
                    //                    Codigo = d.StrIdUsuario,
                    //                    Usuario = d.StrNombre

                    //                })
                    //            };
                    //            //throw new ApplicationException(JsonConvert.SerializeObject(result));

                    //            respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.ERROR_ACCESSO_NO_DISPONIBLE, new ApplicationException(JsonConvert.SerializeObject(result)));
                    //        }
                    //    }
                    //    else
                    //    {
                    //        throw new ApplicationException("No hay accesos disponibles");
                    //    }
                    //}

                }
                else
                    throw new ApplicationException("No se encontraron los datos de conexión con el servidor.");



            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar(excepcion.StackTrace, "8888");

                respuesta_token.JwtToken = string.Empty;
                respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
            }

            return respuesta_token;
        }

        /// <summary>
        /// Genera el token de autenticación para los usuarios de HGI Servicios Web (incluye proceso HGI CRM y HGI Móvil)
        /// </summary>
        /// <param name="empresa_identificacion">Identificación de la empresa</param>
        /// <param name="usuario">Código de usuario a autenticar</param>
        /// <param name="clave">Clave de acceso del usuario a autenticar</param>
        /// <param name="cod_compania">Código de la compañía</param>
        /// <param name="cod_empresa">Código de la empresa</param>
        /// <param name="id_aplicativo"></param>
        /// <returns></returns>
        public static AutenticacionRespuestaWS GenerateTokenWS(string empresa_identificacion, string usuario, string clave, string cod_compania, int cod_empresa, int id_aplicativo = 11)
        {
            AutenticacionRespuestaWS respuesta_token = new AutenticacionRespuestaWS();

            try
            {
                if (string.IsNullOrWhiteSpace(empresa_identificacion))
                    throw new ApplicationException("Identificación de la empresa inválido.");

                if (string.IsNullOrWhiteSpace(usuario))
                    throw new ApplicationException("Código de usuario inválido.");

                if (string.IsNullOrWhiteSpace(clave))
                    throw new ApplicationException("Clave de acceso inválida.");


                //Obtiene la licencia del aplicativo
                RespuestaLicenciamiento respuesta_licenciamiento = new RespuestaLicenciamiento();

                ValidarLicencia objeto_licencia = new ValidarLicencia();
                objeto_licencia.CodigoAplicativo = id_aplicativo.ToString();
                objeto_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                objeto_licencia.IdentificacionEmpresa = empresa_identificacion;
                objeto_licencia.CodigoCompania = cod_compania;

                Peticion objeto_peticion = new Peticion();
                objeto_peticion.CodigoAplicativo = id_aplicativo.ToString();
                objeto_peticion.IdentificacionEmpresa = empresa_identificacion;

                string RutaPlataformaServicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

                try
                {
                    Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
                    respuesta_licenciamiento = ctl_licencia.ValidarLicencia(objeto_peticion, objeto_licencia, RutaPlataformaServicios);

                    if (respuesta_licenciamiento != null)
                    {
                        // si la respuesta es Ok, se almacena la información de la licencia.
                        if (respuesta_licenciamiento.Notificacion != null)
                        {
                            if (respuesta_licenciamiento.Notificacion.Codigo != NotificacionCodigo.OK)
                            {
                                throw new ApplicationException(respuesta_licenciamiento.Notificacion.Mensaje);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    string mensaje_adicional = string.Format("Error al obtener la licencia de la empresa con identificación '{0}'.", empresa_identificacion);
                    throw new ApplicationException(string.Format("{0} - {1}", e.Message, mensaje_adicional), e.InnerException);
                }

                if (respuesta_licenciamiento == null)
                    throw new ApplicationException("No se encontró la licencia de uso del producto.");

                InformacionServidor info_servidor = new InformacionServidor();

                if (respuesta_licenciamiento.DatosAdicionales.InfoServidor != null)
                {
                    info_servidor = respuesta_licenciamiento.DatosAdicionales.InfoServidor;

                    if (string.IsNullOrWhiteSpace(info_servidor.Servidor))
                        throw new ApplicationException("Servidor Requerido.");

                    if (string.IsNullOrWhiteSpace(info_servidor.BaseDatos))
                        throw new ApplicationException("Base de Datos Requerida.");

                    if (string.IsNullOrWhiteSpace(info_servidor.UsuarioBd))
                        throw new ApplicationException("Usuario de Base de Datos Requerido.");

                    if (string.IsNullOrWhiteSpace(info_servidor.ClaveBaseDatos))
                        throw new ApplicationException("Clave de Base de Datos Requerida.");

                    //Si desde la licencia, viene el usuario o la clave en null, se coloca la clave generica de base de datos de hgi
                    if (string.IsNullOrWhiteSpace(respuesta_licenciamiento.DatosAdicionales.InfoServidor.UsuarioBd))
                    {
                        respuesta_licenciamiento.DatosAdicionales.InfoServidor.UsuarioBd = "Hgi";
                    }
                    if (string.IsNullOrWhiteSpace(respuesta_licenciamiento.DatosAdicionales.InfoServidor.ClaveBaseDatos))
                    {
                        respuesta_licenciamiento.DatosAdicionales.InfoServidor.ClaveBaseDatos = "Hgi";
                    }

                    ModeloAutenticacion authentication = new ModeloAutenticacion(empresa_identificacion, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, Convert.ToInt32(respuesta_licenciamiento.CodigoAplicativo), respuesta_licenciamiento.EdicionAplicativo, usuario, MotorBd.Sql, true, respuesta_licenciamiento.DatosAdicionales.RutaServiciosWeb);

                    Ctrl_Usuarios ctrl_usuario = new Ctrl_Usuarios(authentication);
                    TblUsuarios datos_usuarios = ctrl_usuario.Consultar(usuario, clave);

                    if (datos_usuarios == null)
                        throw new ApplicationException("Usuario o clave incorrectos.");

                    if (datos_usuarios.IntEstadoUsuario == 0)
                        throw new ApplicationException("El usuario se encuentra inactivo.");

                    List<TblUsuarios> lista_usuario = new List<TblUsuarios>();
                    lista_usuario.Add(datos_usuarios);

                    //***********************************					
                    string json_usuario = JsonConvert.SerializeObject(lista_usuario.Select(item => new
                    {
                        item.StrIdUsuario,
                        item.StrNombre,
                        item.StrMail,
                        item.IntPerfil,
                        item.IntModoCo,
                        item.StrMoneda,
                        Aplicacion = respuesta_licenciamiento.CodigoAplicativo,
                    }));

                    try
                    {
                        var symmetricKey = Convert.FromBase64String(Secret);
                        var tokenHandler = new JwtSecurityTokenHandler();

                        var fecha_actual = Cl_Fecha.GetFecha();
                        int tiempo_token = 1440;

                        Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(authentication);
                        TblEmpresas empresa_actual = ctrl_empresas.Consultar(cod_empresa);

                        if (empresa_actual == null)
                            throw new ApplicationException(string.Format("No se encontró la Empresa con código {0}", cod_empresa));
                        else
                        {

                            if (datos_usuarios.DatExpiracionTokenWS != null)
                            {
                                if (datos_usuarios.DatExpiracionTokenWS > fecha_actual)
                                    throw new ApplicationException(string.Format("El Token aún se encuentra vigente para el usuario {0}.", usuario));
                            }

                            if (id_aplicativo != CodigosAplicativo.HGInetMovil.GetHashCode() && id_aplicativo != CodigosAplicativo.HGInetSmart.GetHashCode())
                            {
                                if (empresa_actual.IntTiempoToken > 0)
                                    tiempo_token = empresa_actual.IntTiempoToken;
                                else
                                    tiempo_token = 20;
                            }
                        }

                        var Exp = fecha_actual.AddMinutes(Convert.ToInt32(tiempo_token + 330));

                        var tokenDescriptor = new SecurityTokenDescriptor
                        {
                            Subject = new ClaimsIdentity(new[]
                                    {
                            new Claim("IdentificacionEmpresa", empresa_identificacion),
                            new Claim("CodigoUsuario", usuario),
                            new Claim("ClaveUsuario", clave),
                            new Claim("ServidorBd", info_servidor.Servidor),
                            new Claim("BaseDatos", info_servidor.BaseDatos),
                            new Claim("ClaveBd", info_servidor.ClaveBaseDatos),
                            new Claim("UsuarioBd", info_servidor.UsuarioBd),
                            new Claim("CodigoAplicativo", respuesta_licenciamiento.CodigoAplicativo.ToString()),
                            new Claim("EdicionAplicativo", respuesta_licenciamiento.EdicionAplicativo.ToString()),
                            new Claim("IpServicios", respuesta_licenciamiento.DatosAdicionales.RutaServiciosWeb),
                            new Claim("CodigoCia", cod_compania),
                            new Claim("UsuarioCodigoEmpresa", cod_empresa.ToString()),
                            new Claim("UsuarioAnyo",fecha_actual.Year.ToString()),
                            new Claim("UsuarioPeriodo",fecha_actual.Month.ToString()),
                            new Claim("UsuarioEstado", datos_usuarios.IntEstadoAd.ToString()),
                            new Claim("UsuarioEstacion", (datos_usuarios.StrEstacionAd==null)?string.Empty:datos_usuarios.StrEstacionAd.ToString()),
                            new Claim("UsuarioFechaUa", (datos_usuarios.DatUaAd==null)? Cl_Fecha.GetFecha().ToString():datos_usuarios.DatUaAd.ToString()),
                            new Claim("UsuarioToken", datos_usuarios.IdToken.ToString()),
                            new Claim("UsuarioModulo", id_aplicativo.ToString()),
                            new Claim("NumeroAccesosApp", respuesta_licenciamiento.DatosAdicionales.NumeroAccesosApp.ToString()),
                            new Claim("NumeroEmpresasApp", respuesta_licenciamiento.DatosAdicionales.NumeroEmpresasApp.ToString()),
                            new Claim("NumeroCompaniasApp", respuesta_licenciamiento.DatosAdicionales.NumeroCompaniasApp.ToString()),
                            new Claim("PeriodoDeGracia", "false"),
                        }),
                            Expires = Exp,
                            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
                        };

                        var stoken = tokenHandler.CreateToken(tokenDescriptor);
                        var token = tokenHandler.WriteToken(stoken);

                        if (string.IsNullOrWhiteSpace(token))
                            throw new ApplicationException("Error al generar el token de acceso.");

                        respuesta_token.JwtToken = token;
                        respuesta_token.PasswordExpiration = Cl_Fecha.GetFecha().AddMinutes(tiempo_token);

                    }
                    catch (Exception excepcion)
                    {
                        respuesta_token.JwtToken = string.Empty;
                        respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
                    }
                }
                else
                    throw new ApplicationException("No se encontraron los datos de conexión con el servidor.");

            }
            catch (Exception excepcion)
            {
                Cl_RegistroLog.EscribirLog(excepcion, MensajeCategoria.HGIServiciosWeb, MensajeTipo.Error, MensajeAccion.autenticacion);
                respuesta_token.JwtToken = string.Empty;
                respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
            }

            return respuesta_token;
        }


        //public static void Almacenar(object mensaje)
        //{


        //	StreamWriter sw = null;

        //	try
        //	{
        //		// obtiene la ruta del archivo de auditoria
        //		string ruta_log = string.Format(@"{0}\logs\", Cl_Directorio.ObtenerDirectorioRaiz());

        //		// asegura la existencia del archivo
        //		Cl_Directorio.CrearDirectorio(ruta_log);

        //		// ruta completa del archivo de auditoria
        //		ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, "happgi_2_", Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));

        //		// asegura la creación del archivo de auditoría
        //		Cl_Archivo.Crear(ruta_log);

        //		// valida la existencia del archivo
        //		if (!Cl_Archivo.ValidarExistencia(ruta_log))
        //			throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

        //		sw = new StreamWriter(ruta_log, true);

        //		sw.WriteLine(string.Format("{0}", mensaje));
        //		// sw.Flush(); para borrar lo que ya esta escrito
        //		sw.Close();

        //	}
        //	catch (Exception)
        //	{

        //	}

        //}
        public static AutenticacionRespuesta GenerateTokenEcommerce(RespuestaLicenciamiento respuesta_licenciamiento, bool almacenar_licencia = false)
        {
            AutenticacionRespuesta respuesta_token = new AutenticacionRespuesta();

            Utilitario.Almacenar("GenerateTokenEcommerce ", "8888");
            try
            {
                if (respuesta_licenciamiento == null)
                    throw new ApplicationException("Datos de conexión inválidos.");

                if (almacenar_licencia)
                {
                    try
                    {
                        string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                        string ruta_licencia = string.Format(@"{0}\{1}\{2}\Ecommerce\", ruta_fisica, RecursoDms.CarpetaPrincipal, RecursoDms.CarpetaLicencia).Replace("\\", @"\");
                        string ruta_licencia_completa = string.Format(@"{0}\{1}.json", ruta_licencia, respuesta_licenciamiento.IdentificacionEmpresa);
                        Cl_ValidacionesLicencia.AlmacenarLicencia(ruta_licencia, ruta_licencia_completa, respuesta_licenciamiento);
                    }
                    catch (Exception)
                    {
                    }
                }

                InformacionServidor info_servidor = new InformacionServidor();

                if (respuesta_licenciamiento.DatosAdicionales.InfoServidor != null)
                {
                    info_servidor = respuesta_licenciamiento.DatosAdicionales.InfoServidor;

                    if (string.IsNullOrWhiteSpace(info_servidor.Servidor))
                        throw new ApplicationException("Servidor Requerido.");

                    if (string.IsNullOrWhiteSpace(info_servidor.BaseDatos))
                        throw new ApplicationException("Base de Datos Requerida.");

                    if (string.IsNullOrWhiteSpace(info_servidor.UsuarioBd))
                        throw new ApplicationException("Usuario de Base de Datos Requerido.");

                    if (string.IsNullOrWhiteSpace(info_servidor.ClaveBaseDatos))
                        throw new ApplicationException("Clave de Base de Datos Requerida.");

                    ModeloAutenticacion authentication = new ModeloAutenticacion(respuesta_licenciamiento.IdentificacionEmpresa, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, Convert.ToInt32(respuesta_licenciamiento.CodigoAplicativo), respuesta_licenciamiento.EdicionAplicativo, string.Empty, MotorBd.Sql, true, respuesta_licenciamiento.DatosAdicionales.RutaServiciosWeb, respuesta_licenciamiento.CompaniaCodigo);

                    Ctrl_Compania ctrl_cia = new Ctrl_Compania(authentication);
                    TblParametrosCia prm_cia = ctrl_cia.Consultar();

                    if (string.IsNullOrWhiteSpace(prm_cia.StrUsuarioHgi))
                        throw new ApplicationException("No se encontró un usuario configurado en los parametros de la compañía.");

                    authentication.App_Usuario = prm_cia.StrUsuarioHgi;

                    Ctrl_Usuarios ctrl_usuario = new Ctrl_Usuarios(authentication);
                    TblUsuarios datos_usuarios = ctrl_usuario.Consultar(prm_cia.StrUsuarioHgi);

                    if (datos_usuarios == null)
                        throw new ApplicationException("Usuario o clave incorrectos.");

                    if (datos_usuarios.IntEstadoUsuario == 0)
                        throw new ApplicationException("El usuario se encuentra inactivo.");

                    try
                    {
                        var symmetricKey = Convert.FromBase64String(Secret);
                        var tokenHandler = new JwtSecurityTokenHandler();

                        var now = Cl_Fecha.GetFecha();
                        //Se suman 330 minutos para la creación de la fecha de expiración del token ya que este es el rango minimo de tiempo en minutos
                        // Luego se restan estos minutos en la validacion de la fecha.

                        int tiempo_token = 14400;

                        var Exp = now.AddMinutes(Convert.ToInt32(tiempo_token + 330));


                        var tokenDescriptor = new SecurityTokenDescriptor
                        {
                            Subject = new ClaimsIdentity(new[]
                                    {
                            new Claim("IdentificacionEmpresa",respuesta_licenciamiento.IdentificacionEmpresa),
                            new Claim("CodigoUsuario",datos_usuarios.StrIdUsuario),
                            new Claim("ClaveUsuario",datos_usuarios.StrClave),
                            new Claim("ServidorBd", info_servidor.Servidor),
                            new Claim("BaseDatos",info_servidor.BaseDatos),
                            new Claim("ClaveBd",info_servidor.ClaveBaseDatos),
                            new Claim("UsuarioBd",info_servidor.UsuarioBd),
                            new Claim("CodigoAplicativo",respuesta_licenciamiento.CodigoAplicativo.ToString()),
                            new Claim("EdicionAplicativo",respuesta_licenciamiento.EdicionAplicativo.ToString()),
                            new Claim("IpServicios",respuesta_licenciamiento.DatosAdicionales.RutaServiciosWeb),
                            new Claim("CodigoCia",respuesta_licenciamiento.CompaniaCodigo),

                            new Claim("UsuarioCodigoEmpresa",respuesta_licenciamiento.DatosAdicionales.InfoServidor.CodigoEmpresaEcommerce.ToString()),
                            new Claim("UsuarioAnyo",now.Year.ToString()),
                            new Claim("UsuarioPeriodo",now.Month.ToString()),
                            new Claim("UsuarioEstado",datos_usuarios.IntEstadoAd.ToString()),
                            new Claim("UsuarioEstacion",(datos_usuarios.StrEstacionAd==null)?string.Empty:datos_usuarios.StrEstacionAd.ToString()),
                            new Claim("UsuarioFechaUa",(datos_usuarios.DatUaAd==null)? Cl_Fecha.GetFecha().ToString():datos_usuarios.DatUaAd.ToString()),
                            new Claim("UsuarioToken",datos_usuarios.IdToken.ToString()),
                            new Claim("UsuarioModulo","0"),
                            new Claim("NumeroAccesosApp",respuesta_licenciamiento.DatosAdicionales.NumeroAccesosApp.ToString()),
                            new Claim("NumeroEmpresasApp",respuesta_licenciamiento.DatosAdicionales.NumeroEmpresasApp.ToString()),
                            new Claim("NumeroCompaniasApp",respuesta_licenciamiento.DatosAdicionales.NumeroCompaniasApp.ToString()),
                            new Claim("PeriodoDeGracia","false"),
                        }),
                            Expires = Exp,
                            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
                        };

                        var stoken = tokenHandler.CreateToken(tokenDescriptor);
                        var token = tokenHandler.WriteToken(stoken);

                        if (string.IsNullOrWhiteSpace(token))
                            throw new ApplicationException("Error al generar el token de acceso.");

                        respuesta_token.JwtToken = token;
                        respuesta_token.PasswordExpiration = Cl_Fecha.GetFecha().AddMinutes(tiempo_token);
                    }
                    catch (Exception excepcion)
                    {
                        respuesta_token.JwtToken = string.Empty;
                        respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
                    }
                }
                else
                    throw new ApplicationException("No se encontraron los datos de conexión con el servidor.");
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("Error: GenerateTokenEcommerce " + excepcion.Message, "8888");
                Utilitario.Almacenar("Error: GenerateTokenEcommerce " + excepcion.StackTrace, "8888");
                respuesta_token.JwtToken = string.Empty;
                respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
            }

            return respuesta_token;
        }

        public class UltimoIngreso
        {
            public short modulo { get; set; }
            public DateTime? fecha { get; set; }
        }

        /// <summary>
        /// Metodo para logear usuario supervisor
        /// </summary>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        /// <param name="empresa_codigo"></param>
        /// <param name="modo"></param>
        /// <param name="valor_letras"></param>
        /// <param name="User"></param>
        /// <param name="codigo_app"></param>
        /// <returns></returns>
        public static AutenticacionRespuesta CambiarSupervisor(string usuario, string pass, System.Security.Principal.IPrincipal User = null)
        {
            AutenticacionRespuesta respuesta_token = new AutenticacionRespuesta();

            string mensaje = string.Empty;
            try
            {
                TokenApiController clase = new TokenApiController();
                var identity = User?.Identity as ClaimsIdentity;

                ObjAuth datos_token = new ObjAuth();
                datos_token = clase.ObtenerClaims(identity);

                ModeloAutenticacion modelo_autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

                if (!string.IsNullOrEmpty(usuario))
                {
                    RespuestaLicenciaHappgi respuesta_licenciamiento = ObtenerLicencia(datos_token.IdentificacionEmpresa);
                    respuesta_token = GenerateToken(respuesta_licenciamiento, datos_token.IdentificacionEmpresa, usuario, pass, modelo_autenticacion.App_Codigo.ToString(), false, false, true);

                    if (String.IsNullOrEmpty(respuesta_token.JwtToken))
                    {
                        throw new ApplicationException(respuesta_token.Notificacion.Mensaje);
                    }
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);

            }

            return respuesta_token;
        }

        /// <summary>
        /// Realiza la actualización de la empresa en el usuario y refresca el token de usuario.
        /// </summary>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        /// <param name="empresa_codigo"></param>
        /// <param name="modo"></param>
        /// <param name="valor_letras"></param>
        /// <param name="User"></param>
        /// <returns></returns>
        public static AutenticacionRespuesta CambiarEmpresa(short anyo, short periodo, short empresa_codigo, short modo, string valor_letras, System.Security.Principal.IPrincipal User = null, string codigo_app = "")
        {
            AutenticacionRespuesta respuesta_token = new AutenticacionRespuesta();

            string mensaje = string.Empty;
            try
            {
                TokenApiController clase = new TokenApiController();
                var identity = User?.Identity as ClaimsIdentity;

                ObjAuth datos_token = new ObjAuth();
                datos_token = clase.ObtenerClaims(identity);

                ModeloAutenticacion modelo_autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);
                Ctrl_Usuarios ctrl_usuarios = new Ctrl_Usuarios(modelo_autenticacion);

                //Actualizar información cambio de periodo usuario.
                TblUsuarios usuario_actualizado = ctrl_usuarios.ActualizarPeriodo(datos_token.CodigoUsuario, anyo, periodo, empresa_codigo, modo, valor_letras, out mensaje, codigo_app);

                if (usuario_actualizado != null)
                {
                    RespuestaLicenciaHappgi respuesta_licenciamiento = ObtenerLicencia(datos_token.IdentificacionEmpresa);
                    respuesta_token = GenerateToken(respuesta_licenciamiento, datos_token.IdentificacionEmpresa, datos_token.CodigoUsuario, datos_token.ClaveUsuario, codigo_app);

                    if (!string.IsNullOrEmpty(mensaje))
                    {
                        try
                        {
                            throw new ApplicationException(mensaje);
                        }
                        catch (Exception ex)
                        {
                            respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, ex);
                        }
                    }
                }
            }
            catch (Exception excepcion)
            {
                respuesta_token.JwtToken = string.Empty;
                respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
            }

            return respuesta_token;
        }

        public static AutenticacionRespuesta CambiarAplicacion(string codigo_app, System.Security.Principal.IPrincipal User = null)
        {
            AutenticacionRespuesta respuesta_token = new AutenticacionRespuesta();

            try
            {
                TokenApiController clase = new TokenApiController();
                var identity = User?.Identity as ClaimsIdentity;

                ObjAuth datos_token = new ObjAuth();
                datos_token = clase.ObtenerClaims(identity);

                ModeloAutenticacion modelo_autenticacion = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);
                Ctrl_Usuarios ctrl_usuarios = new Ctrl_Usuarios(modelo_autenticacion);
                TblUsuarios datos_usuarios = ctrl_usuarios.Consultar(datos_token.CodigoUsuario, datos_token.ClaveUsuario);

                if (datos_usuarios != null)
                {
                    datos_usuarios.IntUltAppAuth = Convert.ToInt16(codigo_app);
                    ctrl_usuarios.Edit(datos_usuarios);
                }

                RespuestaLicenciaHappgi respuesta_licenciamiento = ObtenerLicencia(datos_token.IdentificacionEmpresa);
                respuesta_token = GenerateToken(respuesta_licenciamiento, datos_token.IdentificacionEmpresa, datos_token.CodigoUsuario, datos_token.ClaveUsuario, codigo_app, false, true);
            }
            catch (Exception excepcion)
            {
                respuesta_token.JwtToken = excepcion.StackTrace;
                respuesta_token.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
            }
            return respuesta_token;
        }

        public static ClaimsPrincipal GetPrincipal(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;


                if (jwtToken == null)
                    return null;

                var symmetricKey = Convert.FromBase64String(Secret);

                var validationParameters = new TokenValidationParameters()
                {
                    RequireExpirationTime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(symmetricKey)
                };

                SecurityToken securityToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out securityToken);

                return principal;
            }

            catch (Exception)
            {
                return null;
            }
        }


        public static RespuestaLicenciaHappgi ObtenerLicencia(string identificacion_empresa)
        {
            try
            {

                string cod_app = CodigosAplicativo.Happgi.GetHashCode().ToString();

                Peticion objeto_peticion = new Peticion();
                objeto_peticion.CodigoAplicativo = cod_app;
                objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
                objeto_peticion.EdicionAplicativo = 99;

                ValidarLicencia datos_licencia = new ValidarLicencia();
                datos_licencia.CodigoAplicativo = cod_app;
                datos_licencia.CodigoCompania = "-1";
                datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                datos_licencia.IdentificacionEmpresa = identificacion_empresa;

                // obtiene el parámetro de configuración para consultar la URL de Plataforma
                string url_plataforma_licencia = Cl_InfoConfiguracionServer.ObtenerAppSettings("UrlPortalLicenciamiento");


                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();

                RespuestaLicenciaHappgi respuesta_licencia = ctl_licencia.ProcesarLicenciaHappgi(objeto_peticion, datos_licencia, url_plataforma_licencia, ruta_fisica);

                return respuesta_licencia;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static RespuestaLicenciamiento ObtenerLicenciaEcommerce(string identificacion_empresa)
        {
            try
            {
                RespuestaLicenciamiento respuesta_licencia = null;

                // obtiene el parámetro de configuración para almacenar los archivos físicos
                string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

                try
                {
                    string url_ecommerce_principal = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPrincipalEcommerce");
                    string url_licencia = string.Format("{0}/dms/Licencias/Ecommerce/{1}.json", url_ecommerce_principal, identificacion_empresa);

                    var webRequest = WebRequest.Create(url_licencia);

                    using (var response = webRequest.GetResponse())
                    using (var content = response.GetResponseStream())
                    using (var reader = new StreamReader(content))
                    {
                        var strContent = reader.ReadToEnd();
                        if (strContent != null)
                        {
                            respuesta_licencia = JsonConvert.DeserializeObject<RespuestaLicenciamiento>(strContent);
                        }
                    }
                }
                catch (Exception)
                {
                    respuesta_licencia = null;
                }

                if (respuesta_licencia == null)
                {
                    string cod_app = CodigosAplicativo.HGIEcommerce.GetHashCode().ToString();

                    Peticion objeto_peticion = new Peticion();
                    objeto_peticion.CodigoAplicativo = cod_app;
                    objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
                    objeto_peticion.EdicionAplicativo = 1;

                    ValidarLicencia datos_licencia = new ValidarLicencia();
                    datos_licencia.CodigoAplicativo = cod_app;
                    datos_licencia.CodigoCompania = "1";
                    datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
                    datos_licencia.IdentificacionEmpresa = identificacion_empresa;

                    // obtiene el parámetro de configuración para consultar la URL de Plataforma
                    string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
                    Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
                    respuesta_licencia = ctl_licencia.ProcesarLicenciaEcommerce(objeto_peticion, datos_licencia, ruta_plataforma_servicios, identificacion_empresa, ruta_fisica);
                }

                return respuesta_licencia;
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}