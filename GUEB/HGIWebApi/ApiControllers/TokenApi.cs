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
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{

	public class TokenApi : ApiController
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
		[HttpGet]
		[Route("Api/Auth")]
		public HttpResponseMessage Auth(string usuario, string clave, string cod_compania, int cod_empresa, int id_aplicativo = 11)
		{
			try
			{
				object respuesta = null;
				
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

		[JwtAuthentication]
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
				ObjtToken.usuario = TokenClaims.FindFirst("usuario").Value;
				ObjtToken.clave = TokenClaims.FindFirst("clave").Value;
				ObjtToken.cod_compania = TokenClaims.FindFirst("cod_compania").Value;
				ObjtToken.cod_empresa = Convert.ToInt32(TokenClaims.FindFirst("cod_empresa").Value);
				ObjtToken.estado = Convert.ToInt16(TokenClaims.FindFirst("estado").Value);
				ObjtToken.id_aplicativo = Convert.ToInt32(TokenClaims.FindFirst("id_aplicativo").Value);
				ObjtToken.id_aplicativo_peticion = Convert.ToInt32(TokenClaims.FindFirst("id_aplicativo_peticion").Value);

				return ObjtToken;
			}
			catch (Exception)
			{
				throw;
			}

		}


		
	}
}