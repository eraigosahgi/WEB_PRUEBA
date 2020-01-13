using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using WebApi.Jwt;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{

	public class TokenApiController : ApiController
	{
		/// <summary>
		/// Método Autenticar para uso interno (aplicaciones propias de HGI SAS)
		/// </summary>
		/// <param name="usuario"></param>
		/// <param name="clave"></param>
		/// <param name="cod_compania"></param>
		/// <param name="cod_empresa"></param>
		/// <param name="id_aplicativo"></param>
		/// <returns></returns>
		[AllowAnonymous]
		[HttpPost]
		[Route("Api/Authentication")]
		public HttpResponseMessage Authentication(RespuestaLicenciamiento respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string usuario_clave)
		{
			try
			{

				if (string.IsNullOrWhiteSpace(empresa_identificacion))
					throw new ApplicationException("Identificación de la empresa inválido.");

				if (string.IsNullOrWhiteSpace(usuario_codigo))
					throw new ApplicationException("Código de usuario inválido.");

				if (string.IsNullOrWhiteSpace(usuario_clave))
					throw new ApplicationException("Clave de acceso inválida.");

				if (respuesta_licenciamiento == null)
					throw new ApplicationException("Datos de conexión inválidos.");

				AutenticacionRespuesta respuesta = new AutenticacionRespuesta();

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

					ModeloAutenticacion authentication = new ModeloAutenticacion(info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, 14, respuesta_licenciamiento.EdicionAplicativo, usuario_codigo, MotorBd.Sql);

					Ctrl_Usuarios ctrl_usuario = new Ctrl_Usuarios(authentication);
					TblUsuarios datos_usuarios = ctrl_usuario.Obtener(usuario_codigo, usuario_clave);

					if (datos_usuarios == null)
						throw new ApplicationException("Usuario o clave incorrectos.");
					else
					{
						if (datos_usuarios.IntEstadoUsuario == 0)
							throw new ApplicationException("El usuario se encuentra inactivo.");
					}

					Ctrl_Permisos ctrl_permisos = new Ctrl_Permisos(authentication);
					List<TblOpcXUsuario> lista_permisos = ctrl_permisos.ObtenerXUsuario(usuario_codigo);

					try
					{
						string json_permisos = JsonConvert.SerializeObject(lista_permisos.Select(item => new
						{
							item.Activado,
							item.Anular,
							item.Editar,
							item.Eliminar,
							item.Gestion,
							item.Imprimir,
							item.Ingresar,
							item.Opcion,
							//item.Servicios,
							//item.Usuario
						}));

						respuesta.JwtToken = JwtManager.GenerateToken(empresa_identificacion, usuario_codigo, json_permisos, info_servidor.Servidor, info_servidor.BaseDatos, info_servidor.UsuarioBd, info_servidor.ClaveBaseDatos, respuesta_licenciamiento.EdicionAplicativo);

						Ctrl_Menu Menu = new Ctrl_Menu();
						respuesta.Menu = Menu.ActivarMenu(authentication, usuario_codigo);

						respuesta.PasswordExpiration = Cl_Fecha.GetFecha().AddMinutes(1440);
					}
					catch (Exception excepcion)
					{
						respuesta.JwtToken = string.Empty;
						respuesta.Notificacion = new Notificacion(NotificacionCodigo.VALIDACION, excepcion);
					}
				}
				else
					throw new ApplicationException("No se encontraron los datos de conexión con el servidor.");


				return Request.CreateResponse(HttpStatusCode.OK, respuesta);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		/// <summary>
		/// Obtiene el tiempo en minutos de la vigencia del token.
		/// </summary>
		/// <returns></returns>
		private int TiempoToken()
		{
			int minutos_sesion = 0;

			try
			{
				minutos_sesion = 20;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}

			return minutos_sesion;
		}

		[AllowAnonymous]
		[HttpGet]
		[Route("Api/Prueba")]

		public HttpResponseMessage Prueba()
		{
			try
			{
				var identity = User?.Identity as ClaimsIdentity;
				ObjAuth ObjtToken = new ObjAuth();
				ObjtToken = ObtenerClaims(identity);

				return Request.CreateResponse(HttpStatusCode.OK, string.Format("Datos del Token: {0}", JsonConvert.SerializeObject(ObjtToken)));
			}
			catch (Exception ex)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, "");
			}
		}

		/// <summary>
		/// Almancena en el objeto de autenticación del token la información del usuario conectado.
		/// </summary>
		/// <param name="TokenClaims">Objeto de indentificación Claims</param>
		/// <returns>Retorna un objeto de tipo Objtoken</returns>
		public ObjAuth ObtenerClaims(ClaimsIdentity TokenClaims)
		{
			try
			{
				ObjAuth ObjtToken = new ObjAuth();
				ObjtToken.IdentificacionEmpresa = TokenClaims.FindFirst("IdentificacionEmpresa").Value;
				ObjtToken.CodigoUsuario = TokenClaims.FindFirst("CodigoUsuario").Value;
				ObjtToken.PermisosUsuario = TokenClaims.FindFirst("PermisosUsuario").Value;
				ObjtToken.ServidorBd = TokenClaims.FindFirst("ServidorBd").Value;
				ObjtToken.BaseDatos = TokenClaims.FindFirst("BaseDatos").Value;
				ObjtToken.ClaveBd = TokenClaims.FindFirst("ClaveBd").Value;
				ObjtToken.UsuarioBd = TokenClaims.FindFirst("UsuarioBd").Value;

				return ObjtToken;
			}
			catch (Exception)
			{
				throw;
			}

		}



	}
}