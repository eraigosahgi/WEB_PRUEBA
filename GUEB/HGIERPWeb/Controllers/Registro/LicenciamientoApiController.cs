using HGICtrlUtilidades;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIERPWeb.Controllers.Registro
{
	public class LicenciamientoApiController : ApiController
	{
		[AllowAnonymous]
		[HttpGet]
		[Route("Api/Licenciamiento/ValidacionLicencia")]
		public HttpResponseMessage ValidacionLicencia(string identificacion_empresa)
		{
			try
			{

				string cod_app = ConfigurationManager.AppSettings["CodigoAplicativo"].ToString();

				Peticion objeto_peticion = new Peticion();
				objeto_peticion.CodigoAplicativo = cod_app;
				objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
				objeto_peticion.EdicionAplicativo = 0;

				ValidarLicencia datos_licencia = new ValidarLicencia();
				datos_licencia.CodigoAplicativo = cod_app;
				datos_licencia.CodigoCompania = "1";
				datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
				datos_licencia.IdentificacionEmpresa = identificacion_empresa;

				string url_plataforma = ConfigurationManager.AppSettings["RutaPlataformaServicios"].ToString();

				string url_licenciamiento = string.Empty;

				Cl_ClienteRest<string> cliente_rest = new Cl_ClienteRest<string>(string.Format("{0}/api/ObtenerUrl?ambiente={1}&version={2}", url_plataforma, AmbientesUrl.HGInetLicencia.GetHashCode(), 1), 1, "");
				try
				{
					url_licenciamiento = cliente_rest.GET();
				}
				catch (Exception ex)
				{
					var cod = cliente_rest.CodHttp;
					throw new ApplicationException(ex.Message, ex.InnerException);
				}

				if (string.IsNullOrWhiteSpace(url_licenciamiento))
					throw new ApplicationException("Ruta principal de licencia vacía.");

				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
				RespuestaLicenciamiento respuesta_licencia = ctl_licencia.ValidarLicencia(objeto_peticion, datos_licencia, url_licenciamiento);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}

	}
}
