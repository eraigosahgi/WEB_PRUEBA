using MailKit;
using MailKit.Net.Imap;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlUtilidades
{
	public class Cl_MailImap
	{

		public ImapClient cliente = null;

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
				this.cliente = new ImapClient();
				this.cliente.Connect(servidor, puerto, habilitar_ssl);
				this.cliente.Authenticate(usuario, clave);
			}
			catch (Exception excepcion)
			{
				string msg = string.Format("Error conectando con el servidor POP3");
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
				if (cliente != null && cliente.IsConnected)
					cliente.Disconnect(true);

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

				if(marcar_leido)
				{
					cliente.Inbox.AddFlags(new UniqueId[] { id_mensaje }, MessageFlags.Seen, false);
				}

				cliente.Disconnect(true);

				return mensaje;
			}
			catch (Exception excepcion)
			{
				if(cliente != null && cliente.IsConnected)
					cliente.Disconnect(true);

				string msg = string.Format("Error al obtener el correo electrónico '{0}' del servidor Imap", id_mensaje);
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

				cliente.Disconnect(true);

				return true;				
			}
			catch (Exception excepcion)
			{
				if (cliente != null && cliente.IsConnected)
					cliente.Disconnect(true);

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
				if (cliente != null && cliente.IsConnected)
					cliente.Disconnect(true);

				string msg = string.Format("Error al eliminar los correos electrónicos del servidor Imap");
				throw new ExcepcionHgi(excepcion, NotificacionCodigo.ERROR_EN_SERVIDOR, msg);
			}
		}


	}
}
