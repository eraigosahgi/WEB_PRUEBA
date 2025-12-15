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
                throw new ApplicationException("No autorizado");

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

            var Claim_Empresa = identity.FindFirst("Empresa");
            var Claim_Usuario = identity.FindFirst("Usuario");
            var Claim_Clave = identity.FindFirst("Clave");
            var Claim_Ruta = identity.FindFirst("Ruta");
            var Claim_Servidor = identity.FindFirst("Servidor");
            var Claim_BaseDatos = identity.FindFirst("BaseDatos");
            var Claim_UsuarioBd = identity.FindFirst("UsuarioBd");
            var Claim_ClaveBaseDatos = identity.FindFirst("ClaveBaseDatos");
            var Claim_CodigoCompania = identity.FindFirst("CodigoCompania");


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

            ObjToken.Empresa = Claim_Empresa?.Value;
            ObjToken.Usuario = Claim_Usuario?.Value;
            ObjToken.Clave = Claim_Clave?.Value;
            ObjToken.Ruta = Claim_Ruta?.Value;
            ObjToken.Servidor = Claim_Servidor?.Value;
            ObjToken.BaseDatos = Claim_BaseDatos?.Value;
            ObjToken.UsuarioBd = Claim_UsuarioBd?.Value;
            ObjToken.ClaveBaseDatos = Claim_ClaveBaseDatos?.Value;
            ObjToken.CodigoCompania = Claim_CodigoCompania?.Value;


            if (string.IsNullOrEmpty(ObjToken.Empresa) || string.IsNullOrEmpty(ObjToken.Usuario) || string.IsNullOrEmpty(ObjToken.Clave))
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
                    new Claim(ClaimTypes.Name, TokenUsuario.Empresa) ,
                            new Claim("Empresa",TokenUsuario.Empresa),
                            new Claim("Usuario",TokenUsuario.Usuario),
                            new Claim("Clave",TokenUsuario.Clave),
                            new Claim("Ruta",TokenUsuario.Ruta),
                            new Claim("Servidor",TokenUsuario.Servidor),
                            new Claim("BaseDatos",TokenUsuario.BaseDatos),
                            new Claim("UsuarioBd",TokenUsuario.UsuarioBd),
                            new Claim("ClaveBaseDatos",TokenUsuario.ClaveBaseDatos),
                             new Claim("CodigoCompania", TokenUsuario.CodigoCompania.ToString()),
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

        public class ObjAuth
        {
            public string Empresa { get; set; }
            public string Usuario { get; set; }
            public string Clave { get; set; }
            public string Ruta { get; set; }
            public string Servidor { get; set; }
            public string BaseDatos { get; set; }
            public string UsuarioBd { get; set; }
            public string ClaveBaseDatos { get; set; }
            public string CodigoCompania { get; set; }

        }
    }
}
