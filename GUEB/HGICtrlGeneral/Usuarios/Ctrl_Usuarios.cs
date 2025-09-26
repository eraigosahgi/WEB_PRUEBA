using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlGeneral.Administrativo;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Correos;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Utilitarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using HGIDataMigraciones;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGICtrlGeneral.Usuarios
{
    public class Ctrl_Usuarios : BaseObject<TblUsuarios>
    {
        #region Constructores 
        public Ctrl_Usuarios(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Consultar

        /// <summary>
        /// Obtiene la lista de usuarios registrados
        /// </summary>
        /// <returns></returns>
        public List<TblUsuarios> Consultar()
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de usuarios registrados
        /// </summary>
        /// <returns></returns>
        public List<TblUsuarios> ConsultarUsuariosArea(string area)
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      where item.StrArea.Equals(area)
                                      && item.IntEstadoUsuario == 1
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la lista de Usuarios registrados.
        /// </summary>
        /// <returns></returns>
        public LoadResult Obtener(DataSourceLoadOptions loadOptions)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblUsuarios, loadOptions);

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene los usuarios activos
        /// </summary>
        /// <param name="loadOptions"></param>
        /// <returns></returns>
        public LoadResult ObtenerActivos(DataSourceLoadOptions loadOptions, string area)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    if (string.IsNullOrEmpty(area))
                    {
                        resultado = DataSourceLoader.Load(context.TblUsuarios.Where(x => x.IntEstadoUsuario != 0), loadOptions);
                    }
                    else
                    {
                        var user = this.Consultar(autenticacion.App_Usuario);
                        if (user.OtrosUsuarios == 1)
                        {
                            resultado = DataSourceLoader.Load(context.TblUsuarios.Where(x => x.IntEstadoUsuario != 0 && x.StrArea.Equals(area)), loadOptions);
                        }
                        else
                        {
                            resultado = DataSourceLoader.Load(context.TblUsuarios.Where(x => x.IntEstadoUsuario != 0 && x.StrArea.Equals(area) && x.StrIdUsuario.Equals(autenticacion.App_Usuario)), loadOptions);
                        }
                    }

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la información del usuario por código
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <returns></returns>
        public TblUsuarios Consultar(string StrIdUsuario)
        {
            try
            {
                if (string.IsNullOrEmpty(StrIdUsuario))
                    throw new ApplicationException("No se encontró el código.");

                var lista_usuarios = (from item in context.TblUsuarios
                                      where item.StrIdUsuario.Equals(StrIdUsuario)
                                      select item).FirstOrDefault();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Obtiene la información del usuario por código
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <returns></returns>
        public TblUsuarios ConsultarUsuarioArea(string StrIdUsuario, string Area)
        {
            try
            {
                if (string.IsNullOrEmpty(StrIdUsuario))
                    throw new ApplicationException("No se encontró el código.");

                var lista_usuarios = (from item in context.TblUsuarios
                                      where item.StrIdUsuario.Equals(StrIdUsuario)
                                      && item.StrArea.Equals(Area)
                                      select item).FirstOrDefault();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        public TblUsuarios Consultar(Guid IdSeguridad)
        {
            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontró el código.");

                var datos_usuario = (from item in context.TblUsuarios
                                     where item.IdSeguridad == IdSeguridad
                                     select item).FirstOrDefault();

                return datos_usuario;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Obtiene los usuarios de un periodo y año especifico, según el modulo autenticado
        /// </summary>
        /// <param name="anyo"></param>
        /// <param name="periodo"></param>
        /// <returns></returns>
        public List<TblUsuarios> ConsultarPorCalendario(short anyo, short periodo)
        {
            try
            {
                //23: Admin - 24: Contable - 25: Nómina
                List<TblUsuarios> lista_usuarios = (from item in context.TblUsuarios
                                                    where (this.autenticacion.App_Codigo == 23) ? item.IntAnoAd == anyo && item.IntPeriodoAd == periodo
                                                    : (this.autenticacion.App_Codigo == 24) ? item.IntAnoCo == anyo && item.IntPeriodoCo == periodo
                                                    : (this.autenticacion.App_Codigo == 25) ? item.IntAnoNo == anyo && item.IntPeriodoNo == periodo
                                                    : (this.autenticacion.App_Codigo == 26) ? item.IntAnoAd == anyo && item.IntPeriodoAd == periodo
                                                    : (this.autenticacion.App_Codigo == 27) ? item.IntAnoAd == anyo && item.IntPeriodoAd == periodo
                                                    : (this.autenticacion.App_Codigo == 28) ? item.IntAnoAd == anyo && item.IntPeriodoAd == periodo

                                                    : item.StrIdUsuario != null
                                                    select item).ToList();
                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        /// <summary>
        /// Obtiene la información del usuario por código.
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <returns></returns>
        public TblUsuarios Consultar(string StrIdUsuario, string StrClave)
        {
            try
            {
                StrClave = Cl_Seguridad.Encripta(StrClave);

                context.Configuration.LazyLoadingEnabled = false;

                var lista_usuarios = (from item in context.TblUsuarios
                                      where item.StrIdUsuario.Equals(StrIdUsuario)
                                      && item.StrClave.Equals(StrClave)
                                      select item).FirstOrDefault();

                //Proceso para ejecución de script según necesidades adicionales al proceso de actualización
                try
                {
                    string raiz = Cl_Directorio.ObtenerDirectorioRaiz();
                    string archivo_ayuda = string.Empty;
                    string sql_script = string.Empty;

                    archivo_ayuda = string.Format(@"{0}\Diccionarios\Script_General2.txt", raiz);
                    StreamReader reader2 = new StreamReader(archivo_ayuda, Encoding.Default);
                    sql_script = reader2.ReadToEnd();
                    try
                    {
                        context.Database.ExecuteSqlCommand(sql_script);
                        reader2.Close();
                    }
                    catch (Exception ex)
                    {
                        reader2.Close();
                    }


                    if (autenticacion.App_Codigo == CodigosAplicativo.HappgiNomina.GetHashCode())
                    {
                        archivo_ayuda = string.Format(@"{0}\Diccionarios\Script_General.txt", raiz);
                        StreamReader reader = new StreamReader(archivo_ayuda, Encoding.Default);
                        sql_script = reader.ReadToEnd();
                        try
                        {
                            context.Database.ExecuteSqlCommand(sql_script);
                            reader.Close();
                        }
                        catch (Exception)
                        {
                            reader.Close();
                        }
                    }


                }
                catch (Exception)
                {

                }

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }



        /// <summary>
        /// Retorna la cantidad de usuarios conectados
        /// </summary>
        /// <param name="StrIdUsuario">Usuario</param>
        /// <returns>Numero de usuarios conectados</returns>
        public int ConsultarNumConectados(string StrIdUsuario)
        {
            try
            {


                var lista_usuarios = (from item in context.TblUsuarios
                                      where !item.StrIdUsuario.Equals(StrIdUsuario)
                                      select item.IntEstadoAdmWeb + item.IntEstadoCoWeb + item.IntEstadoNoWeb + item.IntEstadoPosWeb + item.IntEstadoCrm + item.IntEstadoWms).Sum();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }



        public List<TblUsuarios> NumUsuariosConectados(string StrIdUsuario)
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      where !item.StrIdUsuario.Equals(StrIdUsuario)
                                      && (item.IntEstadoAd == 1 || item.IntEstadoCo == 1 || item.IntEstadoNo == 1 || item.IntEstadoPo == 1 || item.IntEstadoCrm == 1 || item.IntEstadoWms == 1)
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #region UsuariosConectados
        public List<TblUsuarios> UsuariosConectadosAd(string StrIdUsuario)
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      where !item.StrIdUsuario.Equals(StrIdUsuario)
                                      && (item.IntEstadoAdmWeb == 1)
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<TblUsuarios> UsuariosConectadosCo(string StrIdUsuario)
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      where !item.StrIdUsuario.Equals(StrIdUsuario)
                                      && (item.IntEstadoCo == 1)
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<TblUsuarios> UsuariosConectadosNo(string StrIdUsuario)
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      where !item.StrIdUsuario.Equals(StrIdUsuario)
                                      && (item.IntEstadoNo == 1)
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<TblUsuarios> UsuariosConectadosPo(string StrIdUsuario)
        {
            try
            {
                var lista_usuarios = (from item in context.TblUsuarios
                                      where !item.StrIdUsuario.Equals(StrIdUsuario)
                                      && (item.IntEstadoPo == 1)
                                      select item).ToList();

                return lista_usuarios;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        /// <summary>
        /// Obtiene el modo contable segun la empresa contable en la que este el usuario
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns>entero que indica: 0-PCGA ó 1-NIIF</returns>
        public int modo_contable(TblUsuarios usuario)
        {

            if (usuario == null)
                throw new ApplicationException("El usuario no ha sido encontrado.");

            int respuesta_modo = 0;

            Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
            TblEmpresas datos_empresa = controlador_empresa.Consultar(usuario.IntEmpresaCo);

            if (datos_empresa != null)
            {
                if (datos_empresa.IntModoGral == 2)
                {
                    respuesta_modo = usuario.IntModoCo;
                }
                else
                {
                    respuesta_modo = datos_empresa.IntModoGral;
                }
            }

            return respuesta_modo;
        }

        #endregion

        #region Solicitudes

        /// <summary>
        /// Proceso para enviar correos de bienvenida al crear el cliente
        /// </summary>
        /// <param name="empresa_identificacion"></param>
        /// <param name="usuario_codigo"></param>
        /// <param name="url_plataforma"></param>
        /// <param name="destinatario_defecto"></param>
        /// <returns></returns>
        public TblUsuarios CorreoBienvenida(string empresa_identificacion, string usuario_codigo, string url_plataforma, string destinatario_defecto, string ClaveAdmin)
        {
            try
            {

                TblUsuarios datos_usuario = Consultar(usuario_codigo);

                if (datos_usuario == null)
                    throw new ApplicationException("El usuario no ha sido encontrado.");

                if (datos_usuario.IntEstadoUsuario == 0)
                    throw new ApplicationException("El usuario se encuentra inactivo.");


                datos_usuario.IdSeguridad = Guid.NewGuid();
                datos_usuario.DatFechaSeguridad = Cl_Fecha.GetFecha();

                TblUsuarios datos_nuevos = Actualizar(datos_usuario);

                Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas datos_empresa = controlador_empresa.Consultar(datos_usuario.IntEmpresaAd);

                //Si el usuario no tiene correo, entonces se busca el de la ultima empresa logeada, o la empresa en la que se registro el usuario
                if (string.IsNullOrEmpty(datos_usuario.StrMail))
                {

                    if (datos_empresa == null)
                    {
                        //Si no consigue ninguna empresa(muy improbable)
                        throw new ApplicationException("Verifique los datos e intente nuevamente.");
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(datos_empresa.StrMail))
                        {
                            //Si la empresa tampoco tiene Email.(muy improbable)
                            throw new ApplicationException("No existen correos para poder recuperar esta contraseña.");
                        }
                        else
                        {
                            //Se asigna el correo de la empresa al correo del usuario pero para continuar con el proceso ya que este correo no queda guardado en el usuario.
                            datos_usuario.StrMail = datos_empresa.StrMail;
                        }
                    }

                }

                string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_bienvenida.html");


                url_plataforma = string.Format("{0}", url_plataforma);
                if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
                {
                    FileInfo file = new FileInfo(ruta_plantilla_html);
                    string contenido_html = file.OpenText().ReadToEnd();
                    if (file != null)
                    {
                        contenido_html = contenido_html.Replace("{UsuarioNombre}", datos_empresa.StrEmpresa);
                        contenido_html = contenido_html.Replace("{IdentificacionEmpresa}", datos_empresa.StrNit);
                        contenido_html = contenido_html.Replace("{ClaveAdmin}", ClaveAdmin);
                        contenido_html = contenido_html.Replace("{UrlBienvenida}", string.Format("{0}/Views/Pages/Login/Autenticacion.html", url_plataforma));

                        string asunto_envio = "Correo de Bienvenida";

                        List<HGICtrlUtilidades.DestinatarioEmail> lista_destinatario = new List<HGICtrlUtilidades.DestinatarioEmail>();
                        HGICtrlUtilidades.DestinatarioEmail destinatario = new HGICtrlUtilidades.DestinatarioEmail();
                        destinatario.Email = datos_nuevos.StrMail;
                        destinatario.Nombre = datos_nuevos.StrNombre;
                        destinatario.Tipo = TipoDestinatario.Para;
                        lista_destinatario.Add(destinatario);
                        Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);

                        List<Adjunto> Listadjunto = new List<Adjunto>();
                        Adjunto Padjunto = new Adjunto();

                        try
                        {
                            string RutaFisicaPlataforma = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
                            Padjunto.ContenidoB64 = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(string.Format(@"{0}\manuales\Guia_de_Habilitación_Facturador_Electrónico_validación_previa_HGIdocs.pdf", RutaFisicaPlataforma)));
                            Padjunto.Nombre = "Guia_de_Habilitación_Facturador_Electrónico_validación_previa_HGIdocs.pdf";
                            Listadjunto.Add(Padjunto);

                            Padjunto = new Adjunto();
                            Padjunto.ContenidoB64 = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(string.Format(@"{0}\manuales\MANUAL_INGRESO_HAPPGI.pdf", RutaFisicaPlataforma)));
                            Padjunto.Nombre = "MANUAL_INGRESO_HAPPGI.pdf";
                            Listadjunto.Add(Padjunto);

                            Padjunto = new Adjunto();
                            Padjunto.ContenidoB64 = Convert.ToBase64String(Cl_Funciones.ConvertirArchvoByte(string.Format(@"{0}\manuales\Guia_de_Habilitación_Nomina_Electrónica_validación_previa_HGIdocs.pdf", RutaFisicaPlataforma)));
                            Padjunto.Nombre = "Guia_de_Habilitación_Nomina_Electrónica_validación_previa_HGIdocs.pdf";
                            Listadjunto.Add(Padjunto);
                        }
                        catch (Exception ex)
                        {
                            Utilitario.Almacenar(ex.Message, empresa_identificacion);
                        }

                        ctrl_mail.Enviar(datos_usuario.IntEmpresaAd, empresa_identificacion, asunto_envio, contenido_html, string.Empty, lista_destinatario, Listadjunto, true, destinatario_defecto);
                    }
                }
                else
                    throw new ApplicationException("No se encontró una plantilla para el envio del mail.");

                return datos_usuario;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Realiza el proceso de solicitud de base de datos, creando un id de seguridad, una fecha y enviando un mail con el link de acceso.
        /// </summary>
        /// <param name="empresa_identificacion">identificación de la empresa, para anexar a la url y validar licencia en la página de solicitud.</param>
        /// <param name="usuario_codigo">código del usuario a restablecer contraseña</param>
        /// <param name="url_plataforma"></param>
        /// <param name="destinatario_defecto"></param>
        /// <param name="app_origen">aplicación en ejecución (Happgi 1 - ERP Web 0)</param>
        /// <returns></returns>
        public TblUsuarios SolicitarCambioClave(string empresa_identificacion, string usuario_codigo, string url_plataforma, string destinatario_defecto, int app_origen = 1)
        {
            try
            {
                TblUsuarios datos_usuario = Consultar(usuario_codigo);

                if (datos_usuario == null)
                    throw new ApplicationException("El usuario no ha sido encontrado.");

                if (datos_usuario.IntEstadoUsuario == 0)
                    throw new ApplicationException("El usuario se encuentra inactivo.");

                datos_usuario.IdSeguridad = Guid.NewGuid();
                datos_usuario.DatFechaSeguridad = Cl_Fecha.GetFecha();

                TblUsuarios datos_nuevos = Actualizar(datos_usuario);

                //Si el usuario no tiene correo, entonces se busca el de la ultima empresa logeada, o la empresa en la que se registro el usuario
                if (string.IsNullOrEmpty(datos_usuario.StrMail))
                {
                    Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(autenticacion);
                    TblEmpresas datos_empresa = controlador_empresa.Consultar(datos_usuario.IntEmpresaAd);
                    if (datos_empresa == null)
                    {
                        //Si no consigue ninguna empresa(muy improbable)
                        throw new ApplicationException("Verifique los datos e intente nuevamente.");
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(datos_empresa.StrMail))
                        {
                            //Si la empresa tampoco tiene Email.(muy improbable)
                            throw new ApplicationException("No existen correos para poder recuperar esta contraseña.");
                        }
                        else
                        {
                            //Se asigna el correo de la empresa al correo del usuario pero para continuar con el proceso ya que este correo no queda guardado en el usuario.
                            datos_usuario.StrMail = datos_empresa.StrMail;
                        }
                    }
                }

                string ruta_plantilla_html = string.Empty;
                CodigosAplicativo codigo_app = CodigosAplicativo.Happgi;

                if (app_origen == 0)
                {
                    ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_restablecer_clave_erp_web.html");
                    codigo_app = CodigosAplicativo.ErpWebAdmin;
                }
                else if (app_origen == 1)
                {
                    ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_restablecer_clave.html");
                    codigo_app = CodigosAplicativo.Happgi;
                }

                url_plataforma = string.Format("{0}", url_plataforma);

                if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
                {
                    FileInfo file = new FileInfo(ruta_plantilla_html);

                    string contenido_html = file.OpenText().ReadToEnd();

                    if (file != null)
                    {
                        contenido_html = contenido_html.Replace("{UsuarioNombre}", datos_nuevos.StrNombre);
                        contenido_html = contenido_html.Replace("{AplicativoDescripcion}", Cl_Version.ObtenerNombreAplicacion(codigo_app.GetHashCode()));
                        contenido_html = contenido_html.Replace("{UrlRestablecimientoClave}", string.Format("{0}?Nit={1}&Id={2}", url_plataforma, empresa_identificacion, datos_nuevos.IdSeguridad));

                        string asunto_envio = "Restablecimiento de Contraseña";

                        List<HGICtrlUtilidades.DestinatarioEmail> lista_destinatario = new List<HGICtrlUtilidades.DestinatarioEmail>();
                        HGICtrlUtilidades.DestinatarioEmail destinatario = new HGICtrlUtilidades.DestinatarioEmail();
                        destinatario.Email = datos_nuevos.StrMail;
                        destinatario.Nombre = datos_nuevos.StrNombre;
                        destinatario.Tipo = TipoDestinatario.Para;

                        lista_destinatario.Add(destinatario);

                        Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);
                        ctrl_mail.Enviar(datos_usuario.IntEmpresaAd, empresa_identificacion, asunto_envio, contenido_html, string.Empty, lista_destinatario, null, true, destinatario_defecto, codigo_app);
                    }
                }
                else
                    throw new ApplicationException("No se encontró una plantilla para el envio del mail.");

                return datos_usuario;
            }
            catch (ExcepcionHgi excepcion)
            {
                throw excepcion;
            }
            catch (Exception e)
            {
                //ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EN_SERVIDOR, "Error en la solicitud.");
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }





        /// <summary>
        /// Realiza el proceso de cambio de contraseña del usuario
        /// </summary>
        /// <param name="id_seguridad">id de seguridad generado para el cambio</param>
        /// <param name="usuario_clave">clave nueva del usuario.</param>
        /// <returns></returns>
        public bool RestablecerClave(Guid id_seguridad, string usuario_clave)
        {
            try
            {
                TblUsuarios datos_usuario = Consultar(id_seguridad);

                if (datos_usuario == null)
                    throw new ApplicationException("El usuario no ha sido encontrado.");

                if (datos_usuario.StrIdUsuario == usuario_clave)
                {
                    throw new ApplicationException("El usuario y la clave deben ser diferentes.");
                }

                bool token_vigente = ValidarIdCambioClave(id_seguridad);

                datos_usuario.StrClave = Cl_Seguridad.Encripta(usuario_clave);
                datos_usuario.IdSeguridad = Guid.NewGuid();
                datos_usuario.DatFechaSeguridad = Cl_Fecha.GetFecha();

                if (token_vigente)
                    Actualizar(datos_usuario);

                return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        /// <summary>
        /// Valida la vigencia del id de seguridad del usuario.
        /// </summary>
        /// <param name="id_seguridad"></param>
        /// <returns></returns>
        public bool ValidarIdCambioClave(Guid id_seguridad)
        {
            try
            {
                TblUsuarios datos_usuario = Consultar(id_seguridad);

                if (datos_usuario == null)
                    throw new ApplicationException("El ID de seguridad no ha sido encontrado.");

                if (!(datos_usuario.DatFechaSeguridad.Value.AddHours(24.0) >= Cl_Fecha.GetFecha()))
                    throw new ApplicationException("El ID de seguridad ha expirado; por favor realice el proceso de recuperación de contraseña nuevamente.");

                return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        #endregion

        #region Editar

        public TblUsuarios Actualizar(TblUsuarios objeto)
        {
            TblUsuarios objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = this.Edit(objeto);

            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto_retorno;
        }


        /// <summary>
        /// Actualiza los datos del usuario
        /// </summary>
        /// <param name="objeto"></param>
        /// <returns></returns>
        public TblUsuarios ActualizarGeneral(TblUsuarios objeto)
        {
            TblUsuarios objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                //Validamos si tiene Id de seguridad
                if (objeto.IdSeguridad != null)
                {
                    //Si tiene guid de seguridad, entonces consultamos por guid				
                    objeto_retorno = Consultar(objeto.IdSeguridad);
                }
                else
                {
                    //De no tener guid de seguridad, entonces consultamos por StrIdUsuario
                    objeto_retorno = Consultar(objeto.StrIdUsuario);
                    if (objeto_retorno != null)
                    {
                        objeto_retorno.IdSeguridad = Guid.NewGuid();
                    }
                }

                //validamos que exista
                if (objeto_retorno == null)
                    throw new ApplicationException("Usuario No existe.");


                //Luego asignamos los datos que deseamos actualizar
                objeto_retorno.StrMail = objeto.StrMail;
                objeto_retorno.StrVendedor = objeto.StrVendedor;
                objeto_retorno.StrNombre = objeto.StrNombre;
                objeto_retorno.StrArea = objeto.StrArea;
                objeto_retorno.ColorUsuario = objeto.ColorUsuario;
                objeto_retorno.IntEstadoUsuario = objeto.IntEstadoUsuario;
                objeto_retorno.OtrosUsuarios = objeto.OtrosUsuarios;
                objeto_retorno.IntTipoLecturaTicket = objeto.IntTipoLecturaTicket;
                objeto_retorno.IntMuestraImagenPv = objeto.IntMuestraImagenPv;
                objeto_retorno.IntMuestraListaPrPv = objeto.IntMuestraListaPrPv;
                objeto_retorno.IntListaPrecioPv = objeto.IntListaPrecioPv;
                objeto_retorno.IntMuestraExistenciaTotalPv = objeto.IntMuestraExistenciaTotalPv;
                objeto_retorno.IntMuestraBodegaPv = objeto.IntMuestraBodegaPv;
                objeto_retorno.IntTiempoVistaConsultaPv = objeto.IntTiempoVistaConsultaPv;

                //Si la clave cifrada es distinta a la clave actual, entonces tomamos la clave actual y la ciframos.
                if (objeto_retorno.StrClave != objeto.StrClave)
                {
                    objeto_retorno.StrClave = Cl_Seguridad.Encripta(objeto.StrClave);
                }

                objeto_retorno = this.Edit(objeto_retorno);


            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (objeto != null)
                    mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdUsuario);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }




        /// <summary>
        /// Actualiza la información de periodo del usuario.
        /// </summary>
        /// <param name="codigo_usuario">código del usuario</param>
        /// <param name="anyo">año</param>
        /// <param name="periodo">periodo (mes)</param>
        /// <param name="empresa_codigo">código de la empresa</param>
        /// <param name="modo">modo 0:PCGA - 1:NIIF</param>
        /// <param name="valor_letras"></param>
        /// <returns></returns>
        public TblUsuarios ActualizarPeriodo(string codigo_usuario, short anyo, short periodo, short empresa_codigo, short modo, string valor_letras, out string mensaje, string codigo_app = "")
        {
            TblUsuarios datos_usuario = null;
            TblUsuarios objeto_retorno = null;
            mensaje = string.Empty;
            try
            {
                datos_usuario = Consultar(codigo_usuario);
                switch (codigo_app)
                {
                    case "24":
                        datos_usuario.IntPeriodoCo = periodo;
                        datos_usuario.IntAnoCo = anyo;
                        datos_usuario.IntEmpresaCo = empresa_codigo;
                        break;
                    case "25":
                        datos_usuario.IntPeriodoNo = periodo;
                        datos_usuario.IntAnoNo = anyo;
                        datos_usuario.IntEmpresaNo = empresa_codigo;
                        break;
                    case "26":
                        datos_usuario.IntPeriodoPo = periodo;
                        datos_usuario.IntAnoPo = anyo;
                        datos_usuario.IntEmpresaPo = empresa_codigo;
                        break;

                    default:
                        if (datos_usuario.IntPeriodoAd < periodo && datos_usuario.IntProcesos == 1)
                        {

                            //Proceso 
                            Ctrl_Procesos proceso_admin = new Ctrl_Procesos(autenticacion);
                            try
                            {
                                proceso_admin.ProcesarInvetario(1);
                            }
                            catch (Exception ex)
                            {
                                List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

                                MensajeResultado mensaje_resultado = new MensajeResultado();
                                string datos = string.Empty;

                                string[] resultado = ex.Message.Split('|');

                                foreach (var item in resultado)
                                {
                                    if (!item.Equals("Inconsistencia: "))
                                    {
                                        mensaje_resultado = new MensajeResultado();
                                        mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
                                        lista_inconsistencias.Add(mensaje_resultado);
                                    }
                                }
                                mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
                            }

                            try
                            {
                                proceso_admin.ProcesarCartera();
                            }
                            catch (Exception ex)
                            {
                                List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

                                MensajeResultado mensaje_resultado = new MensajeResultado();
                                string datos = string.Empty;

                                string[] resultado = ex.Message.Split('|');

                                foreach (var item in resultado)
                                {
                                    if (!item.Equals("Inconsistencia: "))
                                    {
                                        mensaje_resultado = new MensajeResultado();
                                        mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
                                        lista_inconsistencias.Add(mensaje_resultado);
                                    }
                                }
                                mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
                            }

                            try
                            {
                                proceso_admin.ProcesarPedidos();
                            }
                            catch (Exception ex)
                            {
                                List<MensajeResultado> lista_inconsistencias = new List<MensajeResultado>();

                                MensajeResultado mensaje_resultado = new MensajeResultado();
                                string datos = string.Empty;

                                string[] resultado = ex.Message.Split('|');

                                foreach (var item in resultado)
                                {
                                    if (!item.Equals("Inconsistencia: "))
                                    {
                                        mensaje_resultado = new MensajeResultado();
                                        mensaje_resultado.Mensaje = item.Replace("\r\n", "<br>");
                                        lista_inconsistencias.Add(mensaje_resultado);
                                    }
                                }
                                mensaje = JsonConvert.SerializeObject(lista_inconsistencias);
                            }
                        }

                        switch (codigo_app)
                        {
                            case "27":
                                datos_usuario.IntPeriodoCrm = periodo;
                                datos_usuario.IntAnoCrm = anyo;
                                datos_usuario.IntEmpresaCrm = empresa_codigo;
                                break;

                            case "28":
                                datos_usuario.IntPeriodoWms = periodo;
                                datos_usuario.IntAnoWms = anyo;
                                datos_usuario.IntEmpresaWms = empresa_codigo;
                                break;

                            default:
                                datos_usuario.IntPeriodoAd = periodo;
                                datos_usuario.IntAnoAd = anyo;
                                datos_usuario.IntEmpresaAd = empresa_codigo;
                                break;
                        }

                        break;
                }

                datos_usuario.IntModoCo = modo;
                datos_usuario.StrMoneda = (string.IsNullOrEmpty(valor_letras) || valor_letras.Equals("undefined") || valor_letras.Equals("null")) ? string.Empty : valor_letras;

                objeto_retorno = Actualizar(datos_usuario);
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (datos_usuario != null)
                    mensaje_adicional = string.Format("Código '{0}'", datos_usuario.StrIdUsuario);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
            return objeto_retorno;
        }

        //Lista de resultado para el mensaje de invetarios
        public class MensajeResultado
        {
            public string Mensaje { get; set; }

        }


        public bool CerrarSession(string StrIdUsuario)
        {
            TblUsuarios datos_usuarios = Consultar(StrIdUsuario);

            datos_usuarios.IntEstadoAdmWeb = 0;
            datos_usuarios.IntEstadoCoWeb = 0;
            datos_usuarios.IntEstadoNoWeb = 0;
            datos_usuarios.IntEstadoPosWeb = 0;
            datos_usuarios.IntEstadoCrm = 0;
            datos_usuarios.IntEstadoWms = 0;

            Edit(datos_usuarios);

            return true;
        }


        #endregion

        #region Insertar
        /// <summary>
        /// Crear
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblUsuarios Insertar(TblUsuarios objeto)
        {
            TblUsuarios objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto.StrClave = Cl_Seguridad.Encripta(objeto.StrClave);

                objeto = Completar(objeto);

                objeto_retorno = this.Add(objeto);

                try
                {
                    ObjAutenticacion auth = new ObjAutenticacion();
                    auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                    auth.bd_servidor = autenticacion.BD_Servidor;
                    auth.bd_nombre = autenticacion.BD_Nombre;
                    auth.bd_usuario = autenticacion.BD_Usuario;
                    auth.bd_clave = autenticacion.BD_Clave;
                    auth.app_codigo = autenticacion.App_Codigo;
                    auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                    auth.app_usuario = autenticacion.App_Usuario;
                    auth.modo_control_serial = 0;

                    ProcesosGenerales.PermisosXUsuarioMasivo(auth);
                }
                catch (Exception)
                {
                }



            }
            catch (Exception e)
            {
                throw e;
            }

            return objeto_retorno;
        }
        #endregion

        #region Eliminar
        /// <summary>
        /// Eliminar
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto</returns>
        public TblUsuarios Eliminar(Guid IdSeguridad)
        {
            TblUsuarios objeto_retorno = null;

            try
            {
                if (IdSeguridad == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = Consultar(IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto_retorno);

            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                //if (IdSeguridad != null)
                //    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);

                if (e.InnerException.InnerException.Message.Contains("TblUsuariosTemporales"))
                {
                    mensaje_adicional = "Asegurese de que este usuario no tenga temporales asociados";
                }
                else
                {
                    mensaje_adicional = string.Format("Código '{0}'", objeto_retorno);
                }

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }

            return objeto_retorno;
        }
        #endregion

        #region Completar

        private TblUsuarios Completar(TblUsuarios objeto)
        {
            try
            {
                objeto.IdSeguridad = Guid.NewGuid();

                objeto.StrArea = (string.IsNullOrEmpty(objeto.StrArea)) ? "0" : objeto.StrArea;
                objeto.StrVendedor = (string.IsNullOrEmpty(objeto.StrVendedor)) ? "0" : objeto.StrVendedor;
                objeto.DatUaAd = Cl_Fecha.GetFecha();
                objeto.IntEstadoAd = 0;
                objeto.IntEstadoAdmWeb = 0;
                objeto.StrEstacionAd = "0";
                objeto.IdToken = Guid.NewGuid();
                objeto.IntTipoLecturaTicket = objeto.IntTipoLecturaTicket;
                objeto.IntMuestraImagenPv = objeto.IntMuestraImagenPv;
                objeto.IntMuestraListaPrPv = objeto.IntMuestraListaPrPv;
                objeto.IntListaPrecioPv = objeto.IntListaPrecioPv;
                objeto.IntMuestraExistenciaTotalPv = objeto.IntMuestraExistenciaTotalPv;
                objeto.IntMuestraBodegaPv = objeto.IntMuestraBodegaPv;
                objeto.IntTiempoVistaConsultaPv = objeto.IntTiempoVistaConsultaPv;

                TblUsuarios usuario = new TblUsuarios();
                usuario = Consultar(autenticacion.App_Usuario);

                objeto.IntEmpresaCo = usuario.IntEmpresaCo;
                objeto.IntEmpresaNo = usuario.IntEmpresaNo;
                objeto.IntEmpresaPo = usuario.IntEmpresaPo;
                objeto.IntEmpresaAd = usuario.IntEmpresaAd;

                objeto.IntPeriodoCo = usuario.IntPeriodoCo;
                objeto.IntPeriodoNo = usuario.IntPeriodoNo;
                objeto.IntPeriodoPo = usuario.IntPeriodoPo;
                objeto.IntPeriodoAd = usuario.IntPeriodoAd;

                objeto.IntAnoCo = usuario.IntAnoCo;
                objeto.IntAnoNo = usuario.IntAnoNo;
                objeto.IntAnoPo = usuario.IntAnoPo;
                objeto.IntAnoAd = usuario.IntAnoAd;

                objeto.DatUaCo = Cl_Fecha.GetFecha();
                objeto.DatUaNo = Cl_Fecha.GetFecha();
                objeto.DatUaPo = Cl_Fecha.GetFecha();

                return objeto;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Servicios web
        /// <summary>
        ///  ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Usuario Por Código
        /// </summary>
        /// <param name="nombre_usuario">nombre_usuario</param>
        /// <returns>Usuario Por Codigo</returns>
        public Usuario ObtenerUsuarioPorCodigo(string nombre_usuario)
        {
            try
            {
                Usuario _usuario = new Usuario();

                if (!string.IsNullOrWhiteSpace(nombre_usuario))
                {
                    _usuario = (from usuario in context.TblUsuarios
                                    //left join
                                join usu_perfil in context.TblUsuariosXPerfil on usuario.StrIdUsuario equals usu_perfil.Usuario into usu
                                from usuario_perfil in usu.DefaultIfEmpty()
                                    //left join
                                join per in context.TblPerfiles on usuario_perfil.Perfil equals per.IdPerfil into perfi
                                from perfil in perfi.DefaultIfEmpty()
                                where (usuario.StrIdUsuario.Equals(nombre_usuario) || usuario.StrIdUsuario.Equals("*"))
                                select new Usuario
                                {
                                    UsuarioNombre = usuario.StrIdUsuario,
                                    Nombre = usuario.StrNombre,
                                    CodigoArea = usuario.StrArea,
                                    CodigoVendedor = usuario.StrVendedor,
                                    Correo = usuario.StrMail,
                                    Clave = usuario.StrClave,
                                    Estado = usuario.IntEstadoUsuario,
                                    CodigoPerfil = perfil.IdPerfil,
                                    TiempoSeguimientoGps = usuario.IntTiempo,
                                    UsuarioExterno = usuario.IntUsuarioExterno,
                                    TipoLecturaTicket = usuario.IntTipoLecturaTicket,
                                    MuestraUsuarios = usuario.OtrosUsuarios,
                                    TerceroSmart = usuario.StrTerceroSmart,
                                    IdToken = (usuario.IdToken.HasValue) ? usuario.IdToken.Value : Guid.Empty,
                                    FechaToken = (usuario.DatFechaToken.HasValue) ? usuario.DatFechaToken.Value : new DateTime(1900, 1, 1),
                                    ClicsConsulta = usuario.IntClick
                                }).FirstOrDefault();
                }

                return _usuario;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Usuario por el codigo del Vendedor
        /// </summary>
        /// <param name="codigo_vendedor">codigo_vendedor</param>
        /// <returns>Usuario</returns>
        public TblUsuarios ObtenerUsuarioPorVendedor(string codigo_vendedor)
        {
            try
            {
                var _usuario = from usuario in context.TblUsuarios
                               where usuario.StrVendedor.Equals(codigo_vendedor)
                               select usuario;
                return _usuario.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene Usuarios por nombre de usuario
        /// </summary>
        /// <param name="nombre_usuario">nombre_usuario</param>
        /// <returns>Usuarios por nombre de usuario</returns>
        public List<TblUsuarios> CosultarListaUsuarios(string nombre_usuario)
        {
            try
            {
                var usuarios = (from usuario in context.TblUsuarios
                                where (usuario.StrIdUsuario.Equals(nombre_usuario) || nombre_usuario.Equals("*"))
                                && usuario.IntEstadoUsuario == 1
                                select usuario).ToList();

                return usuarios;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene el usuario por usuario y clave
        /// </summary>
        /// <param name="nombre_usuario">nombre_usuario</param>
        /// <param name="clave">clave</param>
        /// <returns>Usuario por Usuario y Clave</returns>
        public Usuario ObtenerUsuario(string nombre_usuario, string clave)
        {
            try
            {
                clave = Cl_Seguridad.Encripta(clave);

                List<Usuario> _usuario = (from usuario in context.TblUsuarios
                                              //left join
                                          join usu_perfil in context.TblUsuariosXPerfil on usuario.StrIdUsuario equals usu_perfil.Usuario into usu
                                          from usuario_perfil in usu.DefaultIfEmpty()
                                              //left join
                                          join per in context.TblPerfiles on usuario_perfil.Perfil equals per.IdPerfil into perfi
                                          from perfil in perfi.DefaultIfEmpty()
                                              //inner join
                                          join vendedor in context.TblVendedores on usuario.StrVendedor equals vendedor.StrIdVendedor
                                          join area in context.TblAreas on usuario.StrArea equals area.StrIdArea
                                          where usuario.StrIdUsuario.Equals(nombre_usuario)
                                          && usuario.StrClave.Equals(clave)
                                          select new Usuario
                                          {
                                              UsuarioNombre = usuario.StrIdUsuario,
                                              Nombre = usuario.StrNombre,
                                              Estado = usuario.IntEstadoUsuario,
                                              Clave = usuario.StrClave,
                                              CodigoArea = usuario.StrArea,
                                              NombreArea = area.StrDescripcion,
                                              CodigoVendedor = vendedor.StrIdVendedor,
                                              NombreVendedor = vendedor.StrNombre,
                                              Correo = usuario.StrMail,
                                              CodigoPerfil = perfil.IdPerfil,
                                              NombrePerfil = perfil.Descripcion,
                                              TiempoSeguimientoGps = usuario.IntTiempo,
                                              UsuarioExterno = usuario.IntUsuarioExterno,
                                              TipoLecturaTicket = usuario.IntTipoLecturaTicket,
                                              MuestraUsuarios = usuario.OtrosUsuarios,
                                              TerceroSmart = usuario.StrTerceroSmart,
                                              IdToken = (usuario.IdToken.HasValue) ? usuario.IdToken.Value : Guid.Empty,
                                              FechaToken = (usuario.DatFechaToken.HasValue) ? usuario.DatFechaToken.Value : new DateTime(1900, 1, 1),
                                              ClicsConsulta = usuario.IntClick,
                                              Dato1 = (vendedor.StrVendDato1 == null) ? "0" : vendedor.StrVendDato1,
                                              ListaPrecio = (vendedor.IntListaPrecios.HasValue) ? vendedor.IntListaPrecios.Value : 0
                                          }).ToList();

                return _usuario.FirstOrDefault();
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtener un usuario con la información detallada por el Id usuario
        /// </summary>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="clave">clave</param>
        /// <param name="codigo_empresa">codigo_empresa</param>
        /// <returns>Usuario con la información detallada por el Id usuario</returns>
        public UsuarioDetallado ObtenerUsuariosDetallado(string codigo_usuario, string codigo_empresa)
        {
            Ctrl_OpcionesExtrasPorUsuario transaccion = new Ctrl_OpcionesExtrasPorUsuario(autenticacion);
            Ctrl_TiposTercero tipotercero = new Ctrl_TiposTercero(autenticacion);
            Ctrl_Bodegas bodega = new Ctrl_Bodegas(autenticacion);
            Ctrl_Terceros tercero = new Ctrl_Terceros(autenticacion);
            Ctrl_Empresas parametros_smart = new Ctrl_Empresas(autenticacion);

            string clave = null;

            if (!string.IsNullOrWhiteSpace(autenticacion.App_Usuario) && !string.IsNullOrWhiteSpace(autenticacion.App_Edicion_Nombre))
            {
                clave = (from usuario in context.TblUsuarios
                                where usuario.StrIdUsuario.Equals(codigo_usuario)
                                select usuario.StrClave).FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(clave))
                throw new Exception("La clave del usuario no existe.");

            var parametros = parametros_smart.ConsultarParametros();           
            
            List<UsuarioDetallado> _reporte = (
            from usuario in context.TblUsuarios
                //left join
            join usu_perfil in context.TblUsuariosXPerfil on usuario.StrIdUsuario equals usu_perfil.Usuario into usu
            from usuario_perfil in usu.DefaultIfEmpty()
                //left join
            join per in context.TblPerfiles on usuario_perfil.Perfil equals per.IdPerfil into perfi
            from perfil in perfi.DefaultIfEmpty()
                //inner join
            join vendedor in context.TblVendedores on usuario.StrVendedor equals vendedor.StrIdVendedor
            join area in context.TblAreas on usuario.StrArea equals area.StrIdArea
            where usuario.StrIdUsuario.Equals(codigo_usuario)
            && usuario.StrClave.Equals(clave)
            select new { usuario, usuario_perfil, perfil, vendedor, area }).AsEnumerable().Select(x => new UsuarioDetallado
                {
                    UsuarioNombre = x.usuario.StrIdUsuario,
                    Nombre = x.usuario.StrNombre,
                    CodigoArea = x.usuario.StrArea,
                    NombreArea = x.area.StrDescripcion,
                    CodigoVendedor = x.usuario.StrVendedor,
                    NombreVendedor = x.vendedor.StrNombre,
                    Correo = x.usuario.StrMail,
                    Clave = x.usuario.StrClave,
                    Estado = x.usuario.IntEstadoUsuario,
                    CodigoPerfil = x.perfil?.IdPerfil,
                    NombrePerfil = x.perfil?.Descripcion ?? "",
                    TiempoSeguimientoGps = x.usuario.IntTiempo,
                    UsuarioExterno = x.usuario.IntUsuarioExterno,
                    TipoLecturaTicket = x.usuario.IntTipoLecturaTicket,
                    MuestraUsuarios = x.usuario.OtrosUsuarios,
                    TerceroSmart = x.usuario.StrTerceroSmart,
                    IdToken = x.usuario.IdToken ?? Guid.Empty,
                    FechaToken = x.usuario.DatFechaToken ?? new DateTime(1900, 1, 1),
                    RutaInicioSmart = (x.usuario.IntUsuarioExterno == 0)
                    ? parametros.StrInicioUsuarioInterno : (x.usuario.IntUsuarioExterno == 1)
                    ? parametros.StrInicioUsuarioExterno : string.Empty,
                    ClicsConsulta = x.usuario.IntClick,

                    ListaBodegas = new List<Bodega>(),
                    ListaTerceroTipo = new List<TerceroTipo>(),
                    ListaTransaccionesExtra = new List<TransaccionOpcionExtra>(),
                    ListaTerceros = new List<Tercero>()

            }).ToList();

            foreach (UsuarioDetallado item in _reporte)
            {
                item.ListaBodegas.AddRange(bodega.ObtenerPorUsuario(item.UsuarioNombre, codigo_empresa));
                item.ListaTerceroTipo.AddRange(tipotercero.ObtenerPorUsuario(item.UsuarioNombre, codigo_empresa));
                item.ListaTransaccionesExtra.AddRange(transaccion.ObtenerPorUsuario(item.UsuarioNombre, codigo_empresa));
                item.ListaTerceros.AddRange(ObtenerTercerosAsociados(item.UsuarioNombre));

                if (!string.IsNullOrWhiteSpace(item.TerceroSmart))
                    item.DatosTerceroSmart = tercero.ObtenerTercero(item.TerceroSmart);
                else
                    item.DatosTerceroSmart = null;

                item.ListaBodegas = item.ListaBodegas
                    .GroupBy(_x => _x.Codigo)
                    .Select(g => g.First())
                    .ToList();

                item.ListaTerceroTipo = item.ListaTerceroTipo
                    .GroupBy(_x => _x.Codigo)
                    .Select(g => g.First())
                    .ToList();

                item.ListaTransaccionesExtra = item.ListaTransaccionesExtra
                    .GroupBy(_x => _x.Codigo)
                    .Select(g => g.First())
                    .ToList();
            }
            return _reporte.FirstOrDefault();
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de usuarios.
        /// </summary>
        /// <param name="nombre_usuario">nombre_usuario</param>
        /// <returns>Lista de usuarios</returns>
        public List<Tercero> ObtenerTercerosAsociados(string nombre_usuario)
        {
            try
            {
                List<Tercero> _terceros = new List<Tercero>();
                Ctrl_Terceros ctrl_Terceros = new Ctrl_Terceros(autenticacion);

                List<TblTerceros> terceros = (from tercero in context.TblTerceros
                                              join tercero_asoc in context.TblUsuarioTerceros on tercero.StrIdTercero equals tercero_asoc.StrTercero
                                              where (tercero_asoc.Usuario.Equals(nombre_usuario))
                                              select tercero).Distinct().ToList();

                foreach (var item in terceros)
                {
                    _terceros.Add(ctrl_Terceros.ConvertirWS(item));
                }

                return _terceros;
            }
            catch (Exception excepcion)
            {

                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de usuarios.
        /// </summary>
        /// <param name="codigo_usuario">codigo_usuario</param>
        /// <param name="codigo_estado">codigo_estado</param>
        /// <returns>Lista de usuarios</returns>
        public List<UsuarioLista> ObtenerLista(string codigo_usuario, string codigo_estado)
        {
            try
            {
                short id_estado = -1;
                short.TryParse(codigo_estado, out id_estado);

                char separador = ',';
                List<string> terceros = Cl_Coleccion.ConvertirLista(codigo_usuario, separador);

                List<UsuarioLista> lista_usuarios = (from usuario in context.TblUsuarios
                                                     where (terceros.Contains(usuario.StrIdUsuario) || codigo_usuario.Equals("*"))
                                                     && (usuario.IntEstadoUsuario == id_estado || codigo_estado.Equals("*"))
                                                     select new UsuarioLista
                                                     {
                                                         CodigoUsuario = usuario.StrIdUsuario,
                                                         NombreUsuario = usuario.StrNombre,
                                                         CodigoArea = usuario.StrArea
                                                     }).ToList();

                return lista_usuarios;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de Usuarios por nombre de usuario
        /// </summary>
        /// <param name="nombre_usuario">nombre_usuario</param>
        /// <returns>Lista de Usuarios por nombre de usuario</returns>
        public List<TblUsuarios> ObtenerUsuarios(string nombre_usuario)
        {
            try
            {
                List<TblUsuarios> usuarios = (from usuario in context.TblUsuarios
                                              where (usuario.StrIdUsuario.Equals(nombre_usuario) || nombre_usuario.Equals("*"))
                                              && usuario.IntEstadoUsuario == 1
                                              select usuario).ToList();

                return usuarios;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene un usuario en especifico
        /// </summary>
        /// <param name="nombre_usuario">nombre_usuario</param>
        /// <returns>Usuario en especifico</returns>
        public TblUsuarios ObtenerUsuario(string nombre_usuario)
        {
            try
            {
                var usuarios = (from usuario in context.TblUsuarios
                                where (usuario.StrIdUsuario.Equals(nombre_usuario))
                                && usuario.IntEstadoUsuario == 1
                                select usuario).FirstOrDefault();
                return usuarios;

            }
            catch (Exception excepcion)
            {

                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza el Campo StrTerceroSmart
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="tercero">tercero</param>
        /// <returns>El Campo StrTerceroSmart</returns>
        public Usuario ActualizarTerceroSmart(string usuario, string tercero)
        {
            try
            {
                TblUsuarios _usuario = new TblUsuarios();
                Usuario new_usuario = new Usuario();

                _usuario = ObtenerUsuarios(usuario).FirstOrDefault();
                _usuario.StrTerceroSmart = tercero;

                // actualiza el caso en la base de datos
                this.Edit(_usuario);

                return new_usuario.Convertir(_usuario);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// valida la existencia del usuario y el email ingresado
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="email">email</param>
        /// <returns>Existencia del usuario y el email ingresado</returns>
        public bool ValidarUsuario(string usuario, string email)
        {
            try
            {
                // obtiene el usuario
                List<TblUsuarios> usuario_bd = ObtenerUsuarios(usuario).ToList();

                // valida existencia
                if (!usuario_bd.Any())
                    throw new ApplicationException("El usuario ingresado no es válido.");

                // valida email del usuario
                if (!usuario_bd.FirstOrDefault().StrMail.Equals(email))
                    throw new ApplicationException("El e-mail ingresado no pertenece al usuario.");

                return true;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza los campos IdSeguridad y FechaSeguridad
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <returns>Campos IdSeguridad y FechaSeguridad</returns>
        public Usuario ActualizarIdSeguridad(string usuario)
        {
            try
            {
                System.Guid id_seguridad = System.Guid.NewGuid();

                TblUsuarios _usuario = new TblUsuarios();
                Usuario new_usuario = new Usuario();

                _usuario = ObtenerUsuarios(usuario).FirstOrDefault();
                _usuario.IdSeguridad = id_seguridad;
                _usuario.DatFechaSeguridad = Cl_Fecha.GetFecha();

                // actualiza el caso en la base de datos
                this.Edit(_usuario);

                return new_usuario.Convertir(_usuario);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Envia Email con el ID se Seguridad
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="url_redireccion">url_redireccion</param>
        /// <param name="codigo_app">codigo_app</param>
        /// <returns>Respuesta en Booleano</returns>
        public bool EmailRecuperacionClave(Usuario usuario, string url_redireccion, string codigo_app)
        {
            try
            {
                if (!url_redireccion.Contains("&compania="))
                    url_redireccion = string.Format("{0}&compania={1}", url_redireccion, autenticacion.App_Parametros.UsuarioCodigoEmpresa);
                if (!url_redireccion.Contains("&empresa="))
                    url_redireccion = string.Format("{0}&empresa={1}", url_redireccion, autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                Ctrl_Empresas _empresa = new Ctrl_Empresas(autenticacion);

                TblEmpresas parametros = _empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_restablecer_clave.html");

                if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
                {
                    FileInfo file = new FileInfo(ruta_plantilla_html);

                    string mensaje = file.OpenText().ReadToEnd();

                    if (file != null)
                    {
                        mensaje = mensaje.Replace("{CodigoUsuario}", usuario.UsuarioNombre);
                        mensaje = mensaje.Replace("{UsuarioNombre}", usuario.Nombre);
                        mensaje = mensaje.Replace("{UrlRestablecimientoClave}", string.Format("{0}&ID={1}", url_redireccion, usuario.IdSeguridad));
                        mensaje = mensaje.Replace("{AplicativoDescripcion}", autenticacion.App_Nombre);
                        
                        if (parametros.Logo != null)
                        {
                            byte[] logo_array = (byte[])(parametros.LogoSmart).ToArray();
                            string b64_logo = Convert.ToBase64String(logo_array);

                            mensaje = mensaje.Replace("{ImagenLogo}", "<img id='ImgLogo' src='data:image/png;base64," + b64_logo + "' style='border: none; border-radius: 0px; display: block; outline: none; text-decoration: none; width: 100%; height: auto;' width='233' />");
                        }

                        mensaje = mensaje.Replace("{EmailEmpresa}", parametros.StrMail);
                        string asunto = "Restablecimiento de Contraseña";

                        HGICtrlUtilidades.DestinatarioEmail destinatario = new HGICtrlUtilidades.DestinatarioEmail();
                        destinatario.Email = usuario.Correo;
                        destinatario.Nombre = usuario.Nombre;
                        destinatario.Tipo = TipoDestinatario.Para;
                        List<HGICtrlUtilidades.DestinatarioEmail> _lista_destinatario = new List<HGICtrlUtilidades.DestinatarioEmail>();
                        _lista_destinatario.Add(destinatario);

                        Ctrl_Mail _mail = new Ctrl_Mail(autenticacion);
                        _mail.Enviar(parametros.IntIdEmpresa, parametros.StrNit, asunto, mensaje, string.Empty, _lista_destinatario, null, true, "notificaciones@hgi.com.co", Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(Convert.ToInt32(autenticacion.App_Codigo)));

                    }
                }
                return true;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Valida la existencia del id de seguridad y actualiza la clave del usuario
        /// </summary>
        /// <param name="id_seguridad">id_seguridad</param>
        /// <param name="clave">clave</param>
        /// <returns>Bool</returns>
        public bool RestablecerClaves(System.Guid id_seguridad, string clave)
        {
            try
            {
                var usuarios = from usuario in context.TblUsuarios
                               where (usuario.IdSeguridad.Equals(id_seguridad))
                               && usuario.IntEstadoUsuario == 1
                               select usuario;

                if (usuarios.Any())
                {
                    DateTime fechaExpedicion = usuarios.FirstOrDefault().DatFechaSeguridad.Value.AddHours(24);

                    if (fechaExpedicion >= usuarios.FirstOrDefault().DatFechaSeguridad)
                    {
                        ActualizarClave(usuarios.FirstOrDefault().StrIdUsuario, clave);
                        return true;
                    }
                    else
                    {
                        throw new ApplicationException("El ID de seguridad ha expirado; realice el proceso de recuperación de contraseña nuevamente.");
                    }
                }
                else
                    throw new ApplicationException("El ID de seguridad no ha sido encontrado."); ;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Actualiza la clave del usuario
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="clave">clave</param>
        /// <param name="actualizar_guid">actualiza idSeguridad y fechaSeguridad</param>
        /// <returns></returns>
        public Usuario ActualizarClave(string usuario, string clave)
        {
            try
            {
                TblUsuarios usuario_bd = new TblUsuarios();
                Usuario usuarios = new Usuario();

                usuario_bd = ObtenerUsuarios(usuario).FirstOrDefault();

                System.Guid id_seguridad = System.Guid.NewGuid();

                usuario_bd.IdSeguridad = id_seguridad;
                usuario_bd.DatFechaSeguridad = Cl_Fecha.GetFecha();
                usuario_bd.StrClave = Cl_Seguridad.Encripta(clave);

                // actualiza el caso en la base de datos
                this.Edit(usuario_bd);

                return usuarios.Convertir(usuario_bd);
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}