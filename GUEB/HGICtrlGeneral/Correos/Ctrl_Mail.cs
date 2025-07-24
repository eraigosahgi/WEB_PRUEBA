using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Correos
{
	public class Ctrl_Mail : BaseObject<TblParametrosCorreo>
	{
		#region Constructores 
		public Ctrl_Mail(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar 

		/// <summary>
		/// Obtiene los parametros de Correos por empresa y tipo
		/// </summary>
		/// <param name="IntIdEmpresa"></param>
		/// <param name="StrtipoCorreo"></param>
		/// <returns></returns>
		public TblParametrosCorreo Consultar(int IntIdEmpresa, string StrtipoCorreo)
		{
			try
			{
				var parametros_correo = (from item in context.TblParametrosCorreo
										 where (item.IntIdEmpresa == IntIdEmpresa)
										 && item.StrtipoCorreo.Equals(StrtipoCorreo)
										 select item).FirstOrDefault();

				return parametros_correo;
			}
			catch (Exception e)
			{
				string mensaje_adicional = "Error al obtener los parámetros del correo (TblParametrosCorreo).";
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}
		}


        #endregion



        #region Enviar
        public void EnviarEmail(TblParametrosCorreo parametros_mail, bool uno_a_uno, string mensaje, string asunto, bool contenido_html, List<HGICtrlUtilidades.DestinatarioEmail> correos_destino, List<HGICtrlUtilidades.DestinatarioEmail> correos_copia = null, List<HGICtrlUtilidades.DestinatarioEmail> correos_copia_oculta = null, string ruta_plantilla_html = "", string tag_mensaje = "", IEnumerable<string> rutas_adjuntos = null)
		{
			try
			{
				if (parametros_mail != null)
				{
					// convierte las direcciones de los destinatarios
					MailAddressCollection to = ConvertirDestinatarios(correos_destino);

					MailAddressCollection cc = ConvertirDestinatarios(correos_copia);

					MailAddressCollection bcc = ConvertirDestinatarios(correos_copia_oculta);

					MailAddress from = new MailAddress(parametros_mail.StrMailEnvio, parametros_mail.StrMailEnvioNombre);

					// construye el correo para el envío
					Cl_MailSmtp correo = new Cl_MailSmtp(uno_a_uno, from, to, cc, bcc);

					// configura los datos de conexión smtp
					correo.ConfigurarSmtp(parametros_mail.StrHostEnvio, parametros_mail.IntPuertoEnvio, parametros_mail.StrCuentaEnvio, parametros_mail.StrPwdMailEnvio, parametros_mail.BitSslEnvio);

					// codificación UTF8 (por defecto)
					Encoding codificacion = Encoding.UTF8;

					// envía el correo electrónico
					correo.Enviar(mensaje, asunto, contenido_html, codificacion, tag_mensaje, ruta_plantilla_html, rutas_adjuntos);
				}

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
		}


		/// <summary>
		/// Obtiene la configuración de correos para la empresa, valida puertos de envío y direcciona a los respetivos métodos.
		/// </summary>
		/// <param name="codigo_empresa">código de la empresa</param>
		/// <param name="empresa_identificacion">identificación de la empresa</param>
		/// <param name="asunto_envio">asunto del correo</param>
		/// <param name="contenido_html">contenido HTML del correo</param>
		/// <param name="contenido_texto">contenido texto del correo</param>
		/// <param name="lista_destinatarios">Lista de destinatarios (Contiene destinatarios, remitente, y copia)</param>
		/// <param name="lista_adjuntos">lista de archivos adjuntos al correo</param>
		/// 
		public void Enviar(int codigo_empresa, string empresa_identificacion, string asunto_envio, string contenido_html, string contenido_texto, List<DestinatarioEmail> lista_destinatarios, List<Adjunto> lista_adjuntos, bool envio_free = false, string correo_defecto = "", CodigosAplicativo codigo_app = CodigosAplicativo.Happgi)
		{
			try
			{

				string id_aplicacion_cloud = "";

				try
				{
					id_aplicacion_cloud = ConfigurationManager.AppSettings["AplicacionPlataformaServicios"].ToString();
				}
				catch (Exception e)
				{
					string mensaje_adicional = "Error al obtener la configuración: 'AplicacionPlataformaServicios'";
					throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
				}


				//Valida el correo origen
				//Valida que el correo no este en la lista de bloqueados

				//Obtener parametros de correo
				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = ctrl_empresas.Consultar(codigo_empresa);

				if (datos_empresa == null)
					throw new ApplicationException("No se encontraron los datos de la empresa.");

				TblParametrosCorreo parametros_correo = Consultar(datos_empresa.IntIdEmpresa, "*");

				int puerto_envio = 0;
				string remitente_nombre = string.Empty;
				string remitente_correo = string.Empty;

				if (!string.IsNullOrWhiteSpace(correo_defecto))
				{
					string nombre_app = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(codigo_app.GetHashCode()));

					remitente_nombre = nombre_app;
					remitente_correo = correo_defecto;
				}
				else
				{
					if (!envio_free && parametros_correo == null)
						Consultar(datos_empresa.IntIdEmpresa, autenticacion.App_Codigo.ToString());

					if (!envio_free && parametros_correo == null)
						throw new ApplicationException("No se encontró una configuración para el envío del correo");

					if (!envio_free && parametros_correo.IntPuertoEnvio <= 0)
						throw new ApplicationException("Puerto para envío de correo inválido");

					if (!envio_free)
					{
						puerto_envio = parametros_correo.IntPuertoEnvio;
						remitente_nombre = parametros_correo.StrMailEnvioNombre;
						remitente_correo = parametros_correo.StrMailEnvio;
					}
					else
					{
						remitente_nombre = datos_empresa.StrEmpresa;
						remitente_correo = datos_empresa.StrMail;
					}
				}

				DestinatarioEmail remitente_mail = new DestinatarioEmail();
				remitente_mail.Nombre = remitente_nombre;
				remitente_mail.Email = remitente_correo;
				remitente_mail.Tipo = TipoDestinatario.Desde;

				if (string.IsNullOrWhiteSpace(contenido_html) && string.IsNullOrWhiteSpace(contenido_texto))
					throw new ApplicationException("No se encontró un contenido para el mensaje.");

				if (string.IsNullOrEmpty(remitente_correo))
					throw new ApplicationException("Parámetro remitente_correo de tipo string inválido.");

				if (string.IsNullOrEmpty(asunto_envio))
					throw new ApplicationException("Parámetro asunto_envio de tipo string inválido.");

				if (string.IsNullOrEmpty(asunto_envio))
					throw new ApplicationException("Parámetro asunto_envio de tipo string inválido.");

				if (lista_destinatarios == null)
					throw new ApplicationException("Parámetro lista_destinatarios de tipo List<DestinatarioEmail> inválido.");

				if (lista_destinatarios.Count == 0)
					throw new ApplicationException("Parámetro lista_destinatarios de tipo List<DestinatarioEmail> inválido.");

				if (!envio_free)
				{
					if (puerto_envio == 100)
					{
						lista_destinatarios.Add(remitente_mail);
						EnvioRest(id_aplicacion_cloud, empresa_identificacion, datos_empresa.StrSerialCloudServices, asunto_envio, contenido_html, contenido_texto, lista_destinatarios, lista_adjuntos);
					}
					else
					{
						//Envío SMTP
					}
				}
				else
				{
					string serial_cloud_hgi = "";

					try
					{
						serial_cloud_hgi = ConfigurationManager.AppSettings["SerialPlataformaServicios"].ToString();
					}
					catch (Exception e)
					{
						string mensaje_adicional = "Error al obtener la configuración: 'SerialPlataformaServicios'";
						throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
					}

					lista_destinatarios.Add(remitente_mail);
					EnvioRest(id_aplicacion_cloud, empresa_identificacion, serial_cloud_hgi, asunto_envio, contenido_html, contenido_texto, lista_destinatarios, lista_adjuntos);
				}
			}
			catch (ExcepcionHgi excepcion)
			{
				throw excepcion;
			}
			catch (Exception e)
			{
				Utilitario.Almacenar("Paso 18", "900802574");
				Utilitario.Almacenar(e.Message, "900802574");
				string mensaje_adicional = "Error al enviar el correo electrónico.";
				throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
			}
		}


		/// <summary>
		/// Realiza el proceso de envio de correo con API REST.
		/// El código (IdSeguridad) de la aplicación es capturado de Librería de utilidades y se encuentran almacenados  en TblAplicacionConfig en plataforma de servicios
		/// </summary>
		/// <param name="empresa_identificacion">identificación de la empresa</param>
		/// <param name="empresa_serial">serial configurado en TblEmpresas para cloudServices</param>
		/// <param name="asunto_envio">asunto del correo</param>
		/// <param name="contenido_html">contenido HTML del correo</param>
		/// <param name="contenido_texto">contenido texto del correo</param>
		/// <param name="lista_destinatarios">Lista de destinatarios (Contiene destinatarios, remitente, y copia)</param>
		/// <param name="lista_adjuntos">lista de archivos adjuntos al correo</param>
		/// <returns></returns>
		private List<MensajeEnvio> EnvioRest(string id_aplicacion_cloud, string empresa_identificacion, string empresa_serial, string asunto_envio, string contenido_html, string contenido_texto, List<DestinatarioEmail> lista_destinatarios, List<Adjunto> lista_adjuntos)
		{
			List<MensajeEnvio> resultado = null;

			try
			{
				string url_plataforma = string.Empty;

				if (this.autenticacion.App_Parametros != null)
				{
					if (!string.IsNullOrWhiteSpace(this.autenticacion.App_Parametros.RutaPlataformaServicios))
						url_plataforma = this.autenticacion.App_Parametros.RutaPlataformaServicios;
					else
					{
						Ctrl_Compania ctrl_compania = new Ctrl_Compania(autenticacion);
						TblParametrosCia datos_cia = ctrl_compania.Consultar();

						if (datos_cia != null)
							url_plataforma = datos_cia.StrUrlPlataformaServicios;
					}
				}

				if (string.IsNullOrWhiteSpace(empresa_serial))
					throw new ApplicationException("Serial de plataforma inválido.");

				if (string.IsNullOrEmpty(url_plataforma))
					throw new ApplicationException("Parámetro url_plataforma de tipo string inválido.");

				if (string.IsNullOrEmpty(empresa_identificacion))
					throw new ApplicationException("Parámetro empresa_identificacion de tipo string inválido.");

				//Este método valida el puerto para realizar el envío de correos electrónicos.
				List<MensajeContenido> list_mensaje_contenido = new List<MensajeContenido>();
				MensajeContenido contenido_mensaje = new MensajeContenido();

				//construye el objeto de contenido para el envío del mensaje.
				contenido_mensaje.UnoaUno = false;
				contenido_mensaje.Asunto = asunto_envio;
				contenido_mensaje.Adjuntos = lista_adjuntos;
				contenido_mensaje.Emails = lista_destinatarios;
				contenido_mensaje.ContenidoHtml = contenido_html;
				contenido_mensaje.ContenidoTexto = contenido_texto;

				list_mensaje_contenido.Add(contenido_mensaje);

				//Envío API
				resultado = Cl_MailRest.Enviar(url_plataforma, empresa_serial, empresa_identificacion, list_mensaje_contenido, id_aplicacion_cloud);

				return resultado;
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
		}


		private bool EnvioSmtp()
		{
			try
			{
				return true;
			}
			catch (Exception)
			{
				throw;
			}
		}

		#endregion


		#region Convertir

		public static MailAddressCollection ConvertirDestinatarios(List<DestinatarioEmail> correos_destino)
		{
			try
			{
				MailAddressCollection destinatarios = new MailAddressCollection();

				if (correos_destino != null)
				{
					foreach (DestinatarioEmail item in correos_destino)
					{
						if (!string.IsNullOrWhiteSpace(item.Email) && !string.IsNullOrWhiteSpace(item.Nombre))
						{
							destinatarios.Add(new MailAddress(item.Email, item.Nombre));
						}
						else
							throw new ApplicationException(string.Format("Indique correctamente Nombre: '{0}' - Email: {1}"));
					}
				}
				return destinatarios;
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

		}


        #endregion

        #region Servicios Web

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los datos del tipo de correo
        /// </summary>
        /// <param name="empresa">código de la empresa</param>
        /// <param name="tipo_correo">código del tipo de correo</param>
        /// <returns></returns>

        public TblParametrosCorreo Obtener()
        {
            try
            {

                var _mail = from mail in context.TblParametrosCorreo
                            where (mail.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                            && (mail.StrtipoCorreo.Equals("11") || mail.StrtipoCorreo.Equals("4") || mail.StrtipoCorreo.Equals("*"))
                            select mail;

                if (_mail.Any())
                {
                    TblParametrosCorreo configuracion = _mail.Where(configmail => configmail.StrtipoCorreo.Equals("11")).FirstOrDefault();
                    if (configuracion != null)
                        return configuracion;

                    configuracion = _mail.Where(configmail => configmail.StrtipoCorreo.Equals("4")).FirstOrDefault();
                    if (configuracion != null)
                        return configuracion;

                    configuracion = _mail.Where(configmail => configmail.StrtipoCorreo.Equals("*")).FirstOrDefault();
                    if (configuracion != null)
                        return configuracion;

                }

                throw new ApplicationException("No se encontró una configuración para el envío de correos electrónicos.");
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Envío de correo electrónico
        /// </summary>
        /// <param name="uno_a_uno">uno_a_uno</param>
        /// <param name="mensaje">mensaje</param>
        /// <param name="asunto">asunto</param>
        /// <param name="contenido_html">contenido_html</param>
        /// <param name="correos_destino">correos_destino</param>
        /// <param name="correos_copia">correos_copia</param>
        /// <param name="correos_copia_oculta">correos_copia_oculta</param>
        /// <param name="ruta_plantilla_html">ruta_plantilla_html</param>
        /// <param name="tag_mensaje">tag_mensaje</param>
        /// <param name="rutas_adjuntos">rutas_adjuntos</param>
        public void EnviarEmails(bool uno_a_uno, string mensaje, string asunto, bool contenido_html, List<DestinatarioEmail> correos_destino, List<DestinatarioEmail> correos_copia = null, List<DestinatarioEmail> correos_copia_oculta = null, string ruta_plantilla_html = "", string tag_mensaje = "", IEnumerable<string> rutas_adjuntos = null)
        {
            try
            {
                /*// obtiene la configuración de la empresa
				EmpresaBD _empresa = new EmpresaBD();
				_empresa.Model_db = this.Model_db;

				TblEmpresas empresa = _empresa.Obtener();*/
                //obtiene los parametros del mail
                TblParametrosCorreo mail = Obtener();


                if (mail != null)
                {
                    // convierte las direcciones de los destinatarios
                    MailAddressCollection to = ConvertirDestinatarios(correos_destino);
                    MailAddressCollection cc = ConvertirDestinatarios(correos_copia);
                    MailAddressCollection bcc = ConvertirDestinatarios(correos_copia_oculta);
                    MailAddress from = new MailAddress(mail.StrMailEnvio, mail.StrMailEnvioNombre);

                    // construye el correo para el envío
                    Cl_MailSmtp correo = new Cl_MailSmtp(uno_a_uno, from, to, cc, bcc);

                    // configura los datos de conexión smtp
                    correo.ConfigurarSmtp(mail.StrHostEnvio, mail.IntPuertoEnvio, mail.StrCuentaEnvio, mail.StrPwdMailEnvio, mail.BitSslEnvio);

                    // codificación UTF8 (por defecto)
                    Encoding codificacion = Encoding.UTF8;

                    // envía el correo electrónico
                    correo.Enviar(mensaje, asunto, contenido_html, codificacion, tag_mensaje, ruta_plantilla_html, rutas_adjuntos);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
