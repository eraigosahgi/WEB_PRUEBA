using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using HGICtrlUtilidades;
using HGICtrlGeneral.Usuarios;
using HGIWebApi.Objects;
using HGIData.Modelo;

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
		//1440
		public static AutenticacionRespuesta GenerateToken(RespuestaLicenciamiento respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string usuario_clave)
		{
			AutenticacionRespuesta respuesta_token = new AutenticacionRespuesta();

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

					try
					{
						var symmetricKey = Convert.FromBase64String(Secret);
						var tokenHandler = new JwtSecurityTokenHandler();

						var now = Cl_Fecha.GetFecha();
						//Se suman 330 minutos para la creación de la fecha de expiración del token ya que este es el rango minimo de tiempo en minutos
						// Luego se restan estos minutos en la validacion de la fecha.
						var Exp = now.AddMinutes(Convert.ToInt32(1440 + 330));

						var tokenDescriptor = new SecurityTokenDescriptor
						{
							Subject = new ClaimsIdentity(new[]
									{
							new Claim("IdentificacionEmpresa",empresa_identificacion),
							new Claim("CodigoUsuario",usuario_codigo),
							new Claim("ServidorBd", info_servidor.Servidor),
							new Claim("BaseDatos",info_servidor.BaseDatos),
							new Claim("ClaveBd",info_servidor.ClaveBaseDatos),
							new Claim("UsuarioBd",info_servidor.UsuarioBd),
							new Claim("CodigoAplicativo",respuesta_licenciamiento.CodigoAplicativo.ToString()),
							new Claim("EdicionAplicativo",respuesta_licenciamiento.EdicionAplicativo.ToString()),
						}),

							Expires = Exp,
							SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
						};

						var stoken = tokenHandler.CreateToken(tokenDescriptor);
						var token = tokenHandler.WriteToken(stoken);

						if (string.IsNullOrWhiteSpace(token))
							throw new ApplicationException("Error al generar el token de acceso.");

						respuesta_token.JwtToken = token;

						Ctrl_Menu Menu = new Ctrl_Menu();
						respuesta_token.Menu = Menu.ActivarMenu(authentication, usuario_codigo);

						respuesta_token.PasswordExpiration = Cl_Fecha.GetFecha().AddMinutes(1440);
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
				respuesta_token.JwtToken = string.Empty;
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
	}
}