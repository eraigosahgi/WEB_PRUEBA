using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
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

		#region Obtener 

		/// <summary>
		/// Obtiene los parametros de Correos por empresa y tipo
		/// </summary>
		/// <param name="IntIdEmpresa"></param>
		/// <param name="StrtipoCorreo"></param>
		/// <returns></returns>
		public TblParametrosCorreo Obtener(int IntIdEmpresa, string StrtipoCorreo)
		{
			try
			{
				var parametros_correo = (from item in context.TblParametrosCorreo
										 where (item.IntIdEmpresa == IntIdEmpresa)
										 && item.StrtipoCorreo.Equals(StrtipoCorreo)
										 select item).FirstOrDefault();

				return parametros_correo;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}


		#endregion



		#region Enviar


		public void EnviarEmail(TblParametrosCorreo parametros_mail, bool uno_a_uno, string mensaje, string asunto, bool contenido_html, List<DestinatarioEmail> correos_destino, List<DestinatarioEmail> correos_copia = null, List<DestinatarioEmail> correos_copia_oculta = null, string ruta_plantilla_html = "", string tag_mensaje = "", IEnumerable<string> rutas_adjuntos = null)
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
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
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
						if (!string.IsNullOrWhiteSpace(item.Email))
						{
							destinatarios.Add(new MailAddress(item.Email, item.Nombre));
						}
					}
				}
				return destinatarios;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}

		}


		#endregion


	}
}
