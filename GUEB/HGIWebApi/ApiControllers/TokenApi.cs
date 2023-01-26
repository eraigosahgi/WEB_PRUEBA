using FworkHgi;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using WebApi.Jwt;
using WebApi.Jwt.Filters;
using static HGIDataMigraciones.Modelo.ModeloConexion;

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
		public HttpResponseMessage Authentication(RespuestaLicenciaHappgi respuesta_licenciamiento, string empresa_identificacion, string usuario_codigo, string usuario_clave)
		{
			try
			{
				//************************				
				//MigradorGenerico.ValidarCambios(respuesta_licenciamiento.InfoServidor.Servidor, respuesta_licenciamiento.InfoServidor.BaseDatos, respuesta_licenciamiento.InfoServidor.UsuarioBd, respuesta_licenciamiento.InfoServidor.ClaveBaseDatos);

				//if (1 == 1)
				//{

				//	Cl_VariablesGlobales.IdAplicativo = 23;
				//	Cl_VariablesGlobales.IdNitEmpresa = respuesta_licenciamiento.TerceroIdentificacion;

				//	Cl_VariablesGlobales.ServidorSQL = respuesta_licenciamiento.InfoServidor.Servidor;
				//	Cl_VariablesGlobales.BaseDatosSql = respuesta_licenciamiento.InfoServidor.BaseDatos;

				//	Cl_VariablesGlobales.UsrSql = respuesta_licenciamiento.InfoServidor.UsuarioBd;
				//	Cl_VariablesGlobales.PwdSql = respuesta_licenciamiento.InfoServidor.ClaveBaseDatos;



				//	//Despues de la migracion, se deben ejecutar Script adicionales
				//	//Se crean las funciones, Vistas y Procedimientos almacenados					
				//	Cl_FuncionesBD.CrearFuncionesBd();
				//	Cl_FuncionesBD.CrearQryBd(true);
				//	Cl_FuncionesBD.CrearSPBD();
				//}
				//************************


				AutenticacionRespuesta respuesta_token = JwtManager.GenerateToken(respuesta_licenciamiento, empresa_identificacion, usuario_codigo, usuario_clave, string.Empty, true);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("Api/AuthenticationEcommerce")]
		public HttpResponseMessage AuthenticationEcommerce(RespuestaLicenciamiento respuesta_licenciamiento)
		{
			try
			{
				if (respuesta_licenciamiento == null)
					throw new ApplicationException("No se encontró la licencia de uso del producto.");

				AutenticacionRespuesta respuesta_token = JwtManager.GenerateTokenEcommerce(respuesta_licenciamiento, true);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("Api/UpdateWebConfig")]
		public HttpResponseMessage UpdateWebConfig(string NombreClave, string Valor)
		{
			try
			{

				Configuration config = WebConfigurationManager.OpenWebConfiguration("/");

				if (!string.IsNullOrWhiteSpace(NombreClave))
				{
					string oldValue = config.AppSettings.Settings[NombreClave].Value;
					config.AppSettings.Settings[NombreClave].Value = Valor;
				}

				config.Save(ConfigurationSaveMode.Modified);


				return Request.CreateResponse(HttpStatusCode.OK, true);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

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
		[Route("Api/AuthenticationERP")]
		public HttpResponseMessage AuthenticationERP(string empresa_identificacion, string usuario_codigo, string usuario_clave)
		{
			try
			{

				RespuestaLicenciaHappgi respuesta_licencia = new RespuestaLicenciaHappgi();

				string cod_app = CodigosAplicativo.Happgi.GetHashCode().ToString();

				Peticion objeto_peticion = new Peticion();
				objeto_peticion.CodigoAplicativo = cod_app;
				objeto_peticion.IdentificacionEmpresa = empresa_identificacion;
				objeto_peticion.EdicionAplicativo = 99;

				ValidarLicencia datos_licencia = new ValidarLicencia();
				datos_licencia.CodigoAplicativo = cod_app;
				datos_licencia.CodigoCompania = "-1";
				datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
				datos_licencia.IdentificacionEmpresa = empresa_identificacion;

				// obtiene el parámetro de configuración para consultar la URL de Plataforma
				string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				// obtiene el parámetro de configuración para almacenar los archivos físicos
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();

				respuesta_licencia = ctl_licencia.ProcesarLicenciaHappgi(objeto_peticion, datos_licencia, ruta_plataforma_servicios, ruta_fisica);

				AutenticacionRespuesta respuesta_token = JwtManager.GenerateToken(respuesta_licencia, empresa_identificacion, usuario_codigo, usuario_clave, string.Empty, true);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta_token);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Unauthorized, excepcion.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/ObtenerAutenticacion")]
		public HttpResponseMessage ObtenerAutenticacion()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos("", false, Crud.Consultar, User);

				return Request.CreateResponse(HttpStatusCode.OK, auth);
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
				ObjtToken.ClaveUsuario = TokenClaims.FindFirst("ClaveUsuario").Value;
				ObjtToken.ServidorBd = TokenClaims.FindFirst("ServidorBd").Value;
				ObjtToken.BaseDatos = TokenClaims.FindFirst("BaseDatos").Value;
				ObjtToken.ClaveBd = TokenClaims.FindFirst("ClaveBd").Value;
				ObjtToken.UsuarioBd = TokenClaims.FindFirst("UsuarioBd").Value;
				ObjtToken.CodigoAplicativo = Convert.ToInt32(TokenClaims.FindFirst("CodigoAplicativo").Value);
				ObjtToken.EdicionAplicativo = Convert.ToInt32(TokenClaims.FindFirst("EdicionAplicativo").Value);
				ObjtToken.IpServicios = TokenClaims.FindFirst("IpServicios").Value;
				ObjtToken.CodigoCia = TokenClaims.FindFirst("CodigoCia").Value;

				ObjtToken.UsuarioCodigoEmpresa = Convert.ToInt16(TokenClaims.FindFirst("UsuarioCodigoEmpresa").Value);
				ObjtToken.UsuarioAnyo = Convert.ToInt16(TokenClaims.FindFirst("UsuarioAnyo").Value);
				ObjtToken.UsuarioPeriodo = Convert.ToInt16(TokenClaims.FindFirst("UsuarioPeriodo").Value);
				ObjtToken.UsuarioEstado = Convert.ToInt16(TokenClaims.FindFirst("UsuarioEstado").Value);
				ObjtToken.UsuarioEstacion = TokenClaims.FindFirst("UsuarioEstacion").Value;
				ObjtToken.UsuarioFechaUa = Convert.ToDateTime(TokenClaims.FindFirst("UsuarioFechaUa").Value);
				ObjtToken.UsuarioToken = TokenClaims.FindFirst("UsuarioToken").Value;
				ObjtToken.UsuarioModulo = Convert.ToInt16(TokenClaims.FindFirst("UsuarioModulo").Value);
				ObjtToken.NumeroAccesosApp = Convert.ToInt16(TokenClaims.FindFirst("NumeroAccesosApp").Value);
				ObjtToken.NumeroEmpresasApp = Convert.ToInt16(TokenClaims.FindFirst("NumeroEmpresasApp").Value);
				ObjtToken.NumeroCompaniasApp = Convert.ToInt16(TokenClaims.FindFirst("NumeroCompaniasApp").Value);


				return ObjtToken;
			}
			catch (Exception)
			{
				throw;
			}

		}



	}
}