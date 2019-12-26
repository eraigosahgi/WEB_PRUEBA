using HGIWebApi.Objects;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace WebApi.Jwt.Filters
{
	public class JwtAuthenticationAttribute : Attribute, IAuthenticationFilter
	{
		public string Realm { get; set; }
		public bool AllowMultiple => false;

		public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
		{
			var request = context.Request;
			var authorization = request.Headers.Authorization;

			if (authorization == null || authorization.Scheme != "Bearer")
				return;

			if (string.IsNullOrEmpty(authorization.Parameter))
			{
				context.ErrorResult = new AuthenticationFailureResult("Missing Jwt Token", request);
				return;
			}

			var token = authorization.Parameter;
			var principal = await AuthenticateJwtToken(token);

			if (principal == null)
				context.ErrorResult = new AuthenticationFailureResult("Invalid token", request);

			else
				context.Principal = principal;
		}


		private static bool ValidateToken(string token, out ObjTokenAuth ObjToken)
		{

			ObjToken = new ObjTokenAuth();

			var simplePrinciple = JwtManager.GetPrincipal(token);
			var identity = simplePrinciple?.Identity as ClaimsIdentity;

			if (identity == null)
				return false;

			if (!identity.IsAuthenticated)
				return false;

			var Claim_usuario = identity.FindFirst("usuario");
			var Claim_clave = identity.FindFirst("clave");
			var Caim_cod_compania = identity.FindFirst("cod_compania");
			var Caim_cod_empresa = identity.FindFirst("cod_empresa");
			var Caim_cod_estado = identity.FindFirst("estado");
			var Caim_id_aplicativo = identity.FindFirst("id_aplicativo");
			var Caim_id_aplicativo_peticion = identity.FindFirst("id_aplicativo_peticion");

			//Se agrega este codigo para validar la fecha de expiración del token ya que no permite menos de 305 minutos, por lo que se le suma en la creación
			//y luego se le resta en la validación.

			var Fecha = identity.FindFirst("exp");
			double ValorFecha = Convert.ToInt64(Fecha.Value);
			double timestamp = ValorFecha;
			System.DateTime dateTime = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
			dateTime = dateTime.AddSeconds(timestamp).AddMinutes(-330).AddHours(-5);
			//Si la fecha de expiración es mayor a la fecha actual, entonces retur false para indicar que el token es invalido
			if (dateTime < DateTime.Now)
			{
				return false;
			}

			ObjToken.usuario = Claim_usuario?.Value;
			ObjToken.clave = Claim_clave?.Value;
			ObjToken.cod_compania = Caim_cod_compania?.Value;
			ObjToken.cod_empresa = Caim_cod_empresa?.Value;
			ObjToken.estado = Caim_cod_estado?.Value;
			ObjToken.id_aplicativo = Caim_id_aplicativo?.Value;
			ObjToken.id_aplicativo_peticion = Caim_id_aplicativo_peticion?.Value;

			if (string.IsNullOrEmpty(ObjToken.usuario) || string.IsNullOrEmpty(ObjToken.clave) || string.IsNullOrEmpty(ObjToken.cod_compania) || string.IsNullOrEmpty(ObjToken.cod_empresa) || string.IsNullOrEmpty(ObjToken.id_aplicativo_peticion))
				return false;

			return true;
		}
		
		protected Task<IPrincipal> AuthenticateJwtToken(string token)
		{
			ObjTokenAuth TokenUsuario;

			if (ValidateToken(token, out TokenUsuario))
			{
				var claims = new List<Claim>
				{
					new Claim(ClaimTypes.Name, TokenUsuario.usuario) ,
							new Claim("usuario",TokenUsuario.usuario),
							new Claim("clave",TokenUsuario.clave),
							new Claim("cod_compania",TokenUsuario.cod_compania),
							new Claim("cod_empresa", TokenUsuario.cod_empresa),
							new Claim("estado", TokenUsuario.estado),
							new Claim("id_aplicativo",TokenUsuario.id_aplicativo),
							new Claim("id_aplicativo_peticion",TokenUsuario.id_aplicativo_peticion)

				};

				var identity = new ClaimsIdentity(claims, "Jwt");
				IPrincipal user = new ClaimsPrincipal(identity);

				return Task.FromResult(user);
			}

			return Task.FromResult<IPrincipal>(null);
		}

		public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
		{
			Challenge(context);
			return Task.FromResult(0);
		}

		private void Challenge(HttpAuthenticationChallengeContext context)
		{
			string parameter = null;

			if (!string.IsNullOrEmpty(Realm))
				parameter = "realm=\"" + Realm + "\"";

			context.ChallengeWith("Bearer", parameter);
		}
	}
}
