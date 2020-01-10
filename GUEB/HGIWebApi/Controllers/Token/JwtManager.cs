using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
<<<<<<< .mine
using Newtonsoft.Json;
using HGICtrlUtilidades;
||||||| .r30
using Newtonsoft.Json;
using HGICtrlUtilidades.Funciones;
=======
using HGICtrlUtilidades;
>>>>>>> .r31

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

		public static string GenerateToken(string identificacion_empresa, string codigo_usuario, string permisos_usuario, string servidor_bd, string base_datos, string clave_bd, string usuario_bd, int edicion_aplicativo, int expireMinutes = 1440)
		{
			var symmetricKey = Convert.FromBase64String(Secret);
			var tokenHandler = new JwtSecurityTokenHandler();

			var now = Cl_Fecha.GetFecha();
			//Se suman 330 minutos para la creación de la fecha de expiración del token ya que este es el rango minimo de tiempo en minutos
			// Luego se restan estos minutos en la validacion de la fecha.
			var Exp = now.AddMinutes(Convert.ToInt32(expireMinutes + 330));

			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(new[]
						{
							new Claim("IdentificacionEmpresa",identificacion_empresa),
							new Claim("CodigoUsuario",codigo_usuario),
							new Claim("PermisosUsuario",permisos_usuario),
							new Claim("ServidorBd", servidor_bd),
							new Claim("BaseDatos",base_datos),
							new Claim("ClaveBd",clave_bd),
							new Claim("UsuarioBd",usuario_bd),
							new Claim("EdicionAplicativo",edicion_aplicativo.ToString()),

						}),

				Expires = Exp,
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
			};

			var stoken = tokenHandler.CreateToken(tokenDescriptor);
			var token = tokenHandler.WriteToken(stoken);

			return token;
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