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


		private static bool ValidateToken(string token, out ObjAuth ObjToken)
		{

			ObjToken = new ObjAuth();

			var simplePrinciple = JwtManager.GetPrincipal(token);
			var identity = simplePrinciple?.Identity as ClaimsIdentity;

			if (identity == null)
				return false;

			if (!identity.IsAuthenticated)
				return false;

			var Claim_IdentificacionEmpresa = identity.FindFirst("IdentificacionEmpresa");
			var Claim_CodigoUsuario = identity.FindFirst("CodigoUsuario");
			var Claim_ClaveUsuario = identity.FindFirst("ClaveUsuario");
			var Claim_ServidorBd = identity.FindFirst("ServidorBd");
			var Claim_BaseDatos = identity.FindFirst("BaseDatos");
			var Claim_ClaveBd = identity.FindFirst("ClaveBd");
			var Claim_UsuarioBd = identity.FindFirst("UsuarioBd");
			var Claim_CodigoAplicativo = identity.FindFirst("CodigoAplicativo");
			var Claim_EdicionAplicativo = identity.FindFirst("EdicionAplicativo");
			var Claim_IpServicios = identity.FindFirst("IpServicios");
			var Claim_CodigoCia = identity.FindFirst("CodigoCia");

			var Claim_UsuarioCodigoEmpresa = identity.FindFirst("UsuarioCodigoEmpresa");
			var Claim_UsuarioAnyo = identity.FindFirst("UsuarioAnyo");
			var Claim_UsuarioPeriodo = identity.FindFirst("UsuarioPeriodo");
			var Claim_UsuarioEstado = identity.FindFirst("UsuarioEstado");
			var Claim_UsuarioEstacion = identity.FindFirst("UsuarioEstacion");
			var Claim_UsuarioFechaUa = identity.FindFirst("UsuarioFechaUa");
			var Claim_UsuarioToken = identity.FindFirst("UsuarioToken");
			var Claim_UsuarioModulo = identity.FindFirst("UsuarioModulo");
			var Claim_NumeroAccesosApp = identity.FindFirst("NumeroAccesosApp");
			var Claim_NumeroEmpresasApp = identity.FindFirst("NumeroEmpresasApp");
			var Claim_NumeroCompaniasApp = identity.FindFirst("NumeroCompaniasApp");
            var Claim_PeriodoGracia = identity.FindFirst("PeriodoDeGracia");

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

			ObjToken.IdentificacionEmpresa = Claim_IdentificacionEmpresa?.Value;
			ObjToken.CodigoUsuario = Claim_CodigoUsuario?.Value;
			ObjToken.ClaveUsuario = Claim_ClaveUsuario?.Value;
			ObjToken.ServidorBd = Claim_ServidorBd?.Value;
			ObjToken.BaseDatos = Claim_BaseDatos?.Value;
			ObjToken.ClaveBd = Claim_ClaveBd?.Value;
			ObjToken.UsuarioBd = Claim_UsuarioBd?.Value;
			ObjToken.CodigoAplicativo = Convert.ToInt32(Claim_CodigoAplicativo.Value);
			ObjToken.EdicionAplicativo = Convert.ToInt32(Claim_EdicionAplicativo.Value);
			ObjToken.IpServicios = Claim_IpServicios?.Value;
			ObjToken.CodigoCia = Claim_CodigoCia?.Value;

			ObjToken.UsuarioCodigoEmpresa = Convert.ToInt16(Claim_UsuarioCodigoEmpresa.Value);
			ObjToken.UsuarioAnyo = Convert.ToInt16(Claim_UsuarioAnyo.Value);
			ObjToken.UsuarioPeriodo = Convert.ToInt16(Claim_UsuarioPeriodo.Value);
			ObjToken.UsuarioEstado = Convert.ToInt16(Claim_UsuarioEstado.Value);
			ObjToken.UsuarioEstacion = Claim_UsuarioEstacion?.Value;
			ObjToken.UsuarioFechaUa = Convert.ToDateTime(Claim_UsuarioFechaUa.Value);
			ObjToken.UsuarioToken = Claim_UsuarioToken?.Value;
			ObjToken.UsuarioModulo = Convert.ToInt16(Claim_UsuarioModulo?.Value);
			ObjToken.NumeroAccesosApp = Convert.ToInt16(Claim_NumeroAccesosApp.Value);
			ObjToken.NumeroEmpresasApp = Convert.ToInt16(Claim_NumeroEmpresasApp.Value);
			ObjToken.NumeroCompaniasApp = Convert.ToInt16(Claim_NumeroCompaniasApp.Value);
            ObjToken.PeriodoDeGracia = Convert.ToBoolean(Claim_PeriodoGracia.Value);

            if (string.IsNullOrEmpty(ObjToken.IdentificacionEmpresa) || string.IsNullOrEmpty(ObjToken.CodigoUsuario) || string.IsNullOrEmpty(ObjToken.ServidorBd) || string.IsNullOrEmpty(ObjToken.BaseDatos) || string.IsNullOrEmpty(ObjToken.ClaveBd) || string.IsNullOrEmpty(ObjToken.UsuarioBd))
				return false;

			return true;
		}

		protected Task<IPrincipal> AuthenticateJwtToken(string token)
		{
			ObjAuth TokenUsuario;

			if (ValidateToken(token, out TokenUsuario))
			{
				var claims = new List<Claim>
				{
					new Claim(ClaimTypes.Name, TokenUsuario.CodigoUsuario) ,
							new Claim("IdentificacionEmpresa",TokenUsuario.IdentificacionEmpresa),
							new Claim("CodigoUsuario",TokenUsuario.CodigoUsuario),
							new Claim("ClaveUsuario",TokenUsuario.ClaveUsuario),
							new Claim("ServidorBd", TokenUsuario.ServidorBd),
							new Claim("BaseDatos",TokenUsuario.BaseDatos),
							new Claim("ClaveBd",TokenUsuario.ClaveBd),
							new Claim("UsuarioBd",TokenUsuario.UsuarioBd),
							new Claim("CodigoAplicativo",TokenUsuario.CodigoAplicativo.ToString()),
							new Claim("EdicionAplicativo",TokenUsuario.EdicionAplicativo.ToString()),
							new Claim("IpServicios",TokenUsuario.IpServicios),
							new Claim("CodigoCia",TokenUsuario.CodigoCia),

							new Claim("UsuarioCodigoEmpresa",TokenUsuario.UsuarioCodigoEmpresa.ToString()),
							new Claim("UsuarioAnyo",TokenUsuario.UsuarioAnyo.ToString()),
							new Claim("UsuarioPeriodo",TokenUsuario.UsuarioPeriodo.ToString()),
							new Claim("UsuarioEstado",TokenUsuario.UsuarioEstado.ToString()),
							new Claim("UsuarioEstacion",TokenUsuario.UsuarioEstacion.ToString()),
							new Claim("UsuarioFechaUa",TokenUsuario.UsuarioFechaUa.ToString()),
							new Claim("UsuarioToken",TokenUsuario.UsuarioToken.ToString()),
							new Claim("UsuarioModulo",TokenUsuario.UsuarioModulo.ToString()),
							new Claim("NumeroAccesosApp",TokenUsuario.NumeroAccesosApp.ToString()),
							new Claim("NumeroEmpresasApp",TokenUsuario.NumeroEmpresasApp.ToString()),
							new Claim("NumeroCompaniasApp",TokenUsuario.NumeroCompaniasApp.ToString()),
                            new Claim("PeriodoDeGracia",TokenUsuario.PeriodoDeGracia.ToString()),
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
