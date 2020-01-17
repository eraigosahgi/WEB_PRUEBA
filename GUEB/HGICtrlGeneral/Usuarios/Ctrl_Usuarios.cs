using HGICtrlGeneral.Correos;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.Usuarios
{
	public class Ctrl_Usuarios : BaseObject<TblUsuarios>
	{
		#region Constructores 
		public Ctrl_Usuarios(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion


		#region Obtener

		/// <summary>
		/// Obtiene la lista de usuarios registrados
		/// </summary>
		/// <returns></returns>
		public List<TblUsuarios> Obtener()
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
		/// Obtiene la información del usuario por código
		/// </summary>
		/// <param name="StrIdUsuario"></param>
		/// <returns></returns>
		public TblUsuarios Obtener(string StrIdUsuario)
		{
			try
			{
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


		public TblUsuarios Obtener(Guid IdSeguridad)
		{
			try
			{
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
		/// Obtiene la información del usuario por código.
		/// </summary>
		/// <param name="StrIdUsuario"></param>
		/// <returns></returns>
		public TblUsuarios Obtener(string StrIdUsuario, string StrClave)
		{
			try
			{
				StrClave = Cl_Seguridad.Encripta(StrClave);

				var lista_usuarios = (from item in context.TblUsuarios
									  where item.StrIdUsuario.Equals(StrIdUsuario)
									  && item.StrClave.Equals(StrClave)
									  select item).FirstOrDefault();

				return lista_usuarios;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		#endregion


		#region Solicitudes

		/// <summary>
		/// Realiza el proceso de solicitud de base de datos, creando un id de seguridad, una fecha y enviando un mail con el link de acceso.
		/// </summary>
		/// <param name="empresa_identificacion">identificación de la empresa, para anexar a la url y validar licencia en la página de solicitud.</param>
		/// <param name="usuario_codigo"></param>
		/// <param name="url_plataforma"></param>
		/// <returns></returns>
		public TblUsuarios SolicitarCambioClave(string empresa_identificacion, string usuario_codigo, string url_plataforma)
		{
			try
			{
				TblUsuarios datos_usuario = Obtener(usuario_codigo);

				if (datos_usuario == null)
					throw new ApplicationException("El usuario no ha sido encontrado.");

				if (datos_usuario.IntEstadoUsuario == 0)
					throw new ApplicationException("El usuario se encuentra inactivo.");


				datos_usuario.IdSeguridad = Guid.NewGuid();
				datos_usuario.DatFechaSeguridad = Cl_Fecha.GetFecha();

				TblUsuarios datos_nuevos = Actualizar(datos_usuario);

				string ruta_plantilla_html = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_restablecer_clave.html");


				url_plataforma = string.Format("{0}", url_plataforma);

				if (!string.IsNullOrWhiteSpace(ruta_plantilla_html))
				{
					FileInfo file = new FileInfo(ruta_plantilla_html);

					string mensaje = file.OpenText().ReadToEnd();

					if (file != null)
					{
						mensaje = mensaje.Replace("{UsuarioNombre}", datos_nuevos.StrNombre);
						mensaje = mensaje.Replace("{AplicativoDescripcion}", Cl_Version.ObtenerNombreAplicacion(autenticacion.App_Codigo));
						mensaje = mensaje.Replace("{UrlRestablecimientoClave}", string.Format("{0}?Nit={1}&Id={2}", url_plataforma, empresa_identificacion, datos_nuevos.IdSeguridad));
					string asunto = "Restablecimiento de Contraseña";

						DestinatarioEmail destinatario = new DestinatarioEmail();
						destinatario.Email = datos_nuevos.StrMail;
						destinatario.Nombre = datos_nuevos.StrNombre;

						List<DestinatarioEmail> _lista_destinatario = new List<DestinatarioEmail>();
						_lista_destinatario.Add(destinatario);

						Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);

						TblParametrosCorreo parametros_mail = ctrl_mail.Obtener(1, "*");

						if (parametros_mail == null)
							parametros_mail = ctrl_mail.Obtener(1, CodigosAplicativo.Happgi.GetHashCode().ToString());

						if (parametros_mail == null)
							throw new ApplicationException("No se encontraron datos para enviar el mail.");

						ctrl_mail.EnviarEmail(parametros_mail, false, mensaje, asunto, true, _lista_destinatario);
					}
				}
				else
					throw new ApplicationException("No se encontró una plantilla para el envio del mail.");

				return datos_usuario;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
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
				TblUsuarios datos_usuario = Obtener(id_seguridad);

				if (datos_usuario == null)
					throw new ApplicationException("El usuario no ha sido encontrado.");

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
				TblUsuarios datos_usuario = Obtener(id_seguridad);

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
			TblUsuarios objeto_actual = this.Edit(objeto);

			return objeto_actual;
		}

		#endregion


	}
}
