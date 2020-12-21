using MailKit;
using MailKit.Net.Imap;
using MimeKit;
using MimeKit.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public class Cl_MailImap
	{

		public ImapClient cliente = null;
		public string Servidor { get; set; }
		public int Puerto { get; set; }
		public string Usuario { get; set; }
		public string Clave { get; set; }
		public bool Habilitar_ssl { get; set; }

		/// <summary>
		/// Configurar los datos del servidor de correo electrónico
		/// </summary>
		/// <param name="servidor"></param>
		/// <param name="puerto"></param>
		/// <param name="usuario"></param>
		/// <param name="clave"></param>
		/// <param name="habilitar_ssl"></param>
		public Cl_MailImap(string servidor, int puerto, string usuario, string clave, bool habilitar_ssl = false)
		{
			try
			{

				this.Servidor = servidor;
				this.Puerto = puerto;
				this.Usuario = usuario;
				this.Clave = clave;
				this.Habilitar_ssl = habilitar_ssl;

				this.Conectar();
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error conectando con el servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


		/// <summary>
		/// Conectar el servidor de correo electrónico
		/// </summary>
		public void Conectar()
		{
			try
			{
				if (this.cliente == null)
					this.cliente = new ImapClient();

				if (!this.cliente.IsConnected)
				{
					this.cliente = new ImapClient();
					this.cliente.Connect(this.Servidor, this.Puerto, this.Habilitar_ssl);
					this.cliente.Authenticate(this.Usuario, this.Clave);
					this.cliente.Timeout = 600000;
				}

			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error desconectando con el servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}

		/// <summary>
		/// Desconectar el servidor de correo electrónico
		/// </summary>
		public void Desconectar()
		{
			try
			{
				if (cliente != null && cliente.IsConnected)
					cliente.Disconnect(true);

			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error desconectando con el servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}

		/// <summary>
		/// Obtener los ids de los correos electrónicos
		/// </summary>
		/// <returns></returns>
		public List<UniqueId> ObtenerIds()
		{
			try
			{
				IMailFolder inbox = cliente.Inbox;
				inbox.Open(FolderAccess.ReadWrite);

				List<UniqueId> ids_mensajes = cliente.Inbox.Search(MailKit.Search.SearchQuery.All).ToList();

				return ids_mensajes;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al obtener los correos electrónicos del servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


		/// <summary>
		/// Obtener los correos electrónicos
		/// </summary>
		/// <returns></returns>
		public List<MimeMessage> Obtener()
		{
			try
			{
				List<MimeMessage> mensajes = new List<MimeMessage>();

				IMailFolder inbox = cliente.Inbox;
				inbox.Open(FolderAccess.ReadWrite);

				var uids = cliente.Inbox.Search(MailKit.Search.SearchQuery.All);

				int messageCount = inbox.Count;

				foreach (var uid in uids)
				{
					var mensaje = cliente.Inbox.GetMessage(uid);
					mensajes.Add(mensaje);
				}

				return mensajes;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al obtener los correos electrónicos del servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}

		/// <summary>
		/// Obtener un correo electrónico por uid
		/// </summary>
		/// <param name="id_mensaje">id</param>
		/// <param name="marcar_leido">indica si lo marca como leído en el servidor</param>
		/// <returns></returns>
		public MimeMessage Obtener(UniqueId id_mensaje, bool marcar_leido = false)
		{
			try
			{
				IMailFolder inbox = cliente.Inbox;
				inbox.Open(FolderAccess.ReadWrite);

				MimeMessage mensaje = cliente.Inbox.GetMessage(id_mensaje);

				if (marcar_leido)
				{
					cliente.Inbox.AddFlags(new UniqueId[] { id_mensaje }, MessageFlags.Seen, false);
				}

				return mensaje;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al obtener el correo electrónico '{0}' del servidor Imap", id_mensaje);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}

		/// <summary>
		/// Obtiene los archivos de un mensaje
		/// </summary>
		/// <param name="mensaje">datos de mensaje</param>
		/// <returns></returns>
		public List<MimeEntity> ObtenerAdjuntos(MimeMessage mensaje)
		{
			try
			{
				List<MimeEntity> adjuntos = mensaje.BodyParts.ToList();

				return adjuntos;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al obtener los adjuntos del mensaje con id:'{0}'", mensaje.MessageId);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


		/// <summary>
		/// Obtiene el tamaño total de los archivos de un mensaje
		/// </summary>
		/// <param name="mensaje">datos de mensaje</param>
		/// <returns></returns>
		public long ObtenerTamanoAdjuntos(MimeMessage mensaje)
		{
			try
			{
				long tamano = 0;

				List<MimeEntity> adjuntos = ObtenerAdjuntos(mensaje);

				foreach (MimeEntity adjunto in adjuntos)
				{

					if (adjunto.IsAttachment)
					{
						using (var stream = new MeasuringStream())
						{
							if (adjunto is MessagePart)
							{
								MessagePart rfc822 = (MessagePart)adjunto;
								rfc822.Message.WriteTo(stream);
							}
							else
							{
								MimePart part = (MimePart)adjunto;
								part.Content.DecodeTo(stream);
							}

							tamano += stream.Length;
						}
					}
				}

				return tamano;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al obtener los adjuntos del mensaje con id:'{0}'", mensaje.MessageId);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


		/// <summary>
		/// Obtiene propiedades de los archivos adjuntos de un mensaje
		/// </summary>
		/// <param name="mensaje">datos de mensaje</param>
		/// <returns></returns>
		public Cl_MailAdjuntos ObtenerPropiedadesAdjuntos(MimeMessage mensaje)
		{
			try
			{
				Cl_MailAdjuntos obj_adjunto = new Cl_MailAdjuntos();

				long tamano = 0;
				int cantidad = 0;

				List<MimeEntity> adjuntos = ObtenerAdjuntos(mensaje);

				foreach (MimeEntity adjunto in adjuntos)
				{
					if (adjunto.IsAttachment)
					{
						using (var stream = new MeasuringStream())
						{
							if (adjunto is MessagePart)
							{
								MessagePart rfc822 = (MessagePart)adjunto;
								rfc822.Message.WriteTo(stream);
							}
							else
							{
								MimePart part = (MimePart)adjunto;
								part.Content.DecodeTo(stream);
							}

							tamano += stream.Length;
						}

						cantidad++;
					}
				}

				obj_adjunto.Cantidad = cantidad;
				obj_adjunto.TamanoTotal = tamano;

				return obj_adjunto;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al obtener los adjuntos del mensaje con id:'{0}'", mensaje.MessageId);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}



		/// <summary>
		/// Valida las extensiones de los archivos de un mensaje
		/// </summary>
		/// <param name="mensaje">datos de mensaje</param>
		/// <param name="extensiones">extensiones permitidas</param>
		public void ValidarExtensionesAdjuntos(MimeMessage mensaje, List<string> extensiones)
		{

			List<MimeEntity> adjuntos = mensaje.BodyParts.ToList();

			foreach (MimeEntity adjunto in adjuntos)
			{
				if (adjunto.IsAttachment)
				{
					string archivo = adjunto.ContentDisposition?.FileName ?? adjunto.ContentType.Name;

					string extension = Path.GetExtension(archivo).Replace(".", "");

					string extension_punto = Path.GetExtension(archivo);

					if (!extensiones.Contains(extension) && !extensiones.Contains(extension_punto))
					{
						string msg = string.Format("La extensión {0} del archivo {1} no es permitida.", extension, Path.GetFileName(archivo));
						throw new ExcepcionHgi(msg);
					}
				}
			}
		}


		/// <summary>
		/// Almacena el mensaje
		/// </summary>
		/// <param name="mensaje">datos de mensaje</param>
		/// <param name="carpeta">nombre carpeta física de almacenamiento</param>
		/// <param name="archivo">nombre archivo de almacenamiento</param>
		/// <returns></returns>
		public string Guardar(MimeMessage mensaje, string carpeta, string archivo = "")
		{
			try
			{
				string ruta_fisica = "";

				if (string.IsNullOrEmpty(archivo))
					archivo = Guid.NewGuid().ToString();

				Cl_Directorio.CrearDirectorio(carpeta);

				ruta_fisica = string.Format(@"{0}{1}.mail", carpeta, archivo);

				mensaje.WriteTo(ruta_fisica);

				return ruta_fisica;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error almacenando el mensaje con id:'{0}' en la carpeta:'{1}'", mensaje.MessageId, carpeta);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}

		/// <summary>
		/// Almacena los archivos de un mensaje
		/// </summary>
		/// <param name="mensaje">datos de mensaje</param>
		/// <param name="carpeta">carpeta física de almacenamiento</param>
		/// <returns></returns>
		public List<string> GuardarAdjuntos(MimeMessage mensaje, string carpeta)
		{
			try
			{
				List<string> rutas_fisicas = new List<string>();

				List<MimeEntity> adjuntos = ObtenerAdjuntos(mensaje);

				Cl_Directorio.CrearDirectorio(carpeta);

				foreach (MimeEntity adjunto in adjuntos)
				{
					string archivo = adjunto.ContentDisposition?.FileName ?? adjunto.ContentType.Name;

					archivo = string.Format(@"{0}{1}", carpeta, archivo);

					bool guarda = false;

					if (adjunto.IsAttachment)
					{
						using (var stream = File.Create(archivo))
						{
							if (adjunto is MessagePart)
							{
								MessagePart rfc822 = (MessagePart)adjunto;
								rfc822.Message.WriteTo(stream);
								guarda = true;
							}
							else
							{
								MimePart part = (MimePart)adjunto;
								part.Content.DecodeTo(stream);
								guarda = true;
							}
						}
					}

					if (guarda)
						rutas_fisicas.Add(archivo);
				}

				return rutas_fisicas;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error almacenando los adjuntos del mensaje con id:'{0}' en la carpeta:'{1}'", mensaje.MessageId, carpeta);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}

		/// <summary>
		/// Eliminar mensaje por Id
		/// </summary>
		/// <param name="id_mensaje"></param>
		public bool Eliminar(UniqueId id_mensaje)
		{
			try
			{
				IMailFolder inbox = cliente.Inbox;
				inbox.Open(FolderAccess.ReadWrite);

				MimeMessage mensaje = cliente.Inbox.GetMessage(id_mensaje);

				cliente.Inbox.AddFlags(new UniqueId[] { id_mensaje }, MessageFlags.Deleted, false);

				if (cliente.Capabilities.HasFlag(ImapCapabilities.UidPlus))
					cliente.Inbox.Expunge(new UniqueId[] { id_mensaje });

				return true;
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al eliminar el correo electrónico '{0}' del servidor Imap", id_mensaje);
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


		/// <summary>
		/// Elimina todos los correos electrónicos
		/// </summary>
		public void EliminarTodo()
		{
			try
			{
				IMailFolder inbox = cliente.Inbox;
				inbox.Open(FolderAccess.ReadWrite);

				var uids = cliente.Inbox.Search(MailKit.Search.SearchQuery.All);

				int messageCount = inbox.Count;

				foreach (var uid in uids)
				{
					cliente.Inbox.AddFlags(new UniqueId[] { uid }, MessageFlags.Deleted, false);

					if (cliente.Capabilities.HasFlag(ImapCapabilities.UidPlus))
						cliente.Inbox.Expunge(new UniqueId[] { uid });
				}

			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error al eliminar los correos electrónicos del servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


	}
}
