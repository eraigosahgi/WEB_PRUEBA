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
		[HttpPost]
		[Route("Api/Licenciamiento/ValidacionLicencia")]
		public HttpResponseMessage ValidacionLicencia(JObject info_peticion)
		{
			try
			{
				var jobjeto = (dynamic)info_peticion;

				string cod_app = ConfigurationManager.AppSettings["CodigoAplicativo"].ToString();

				JObject obj_peticion = jobjeto.objeto_peticion;
				Peticion objeto_peticion = new Peticion();
				if (obj_peticion != null)
					objeto_peticion = obj_peticion.ToObject<Peticion>();
				else
					throw new ApplicationException("La peticion se encuentra vacía");

				objeto_peticion.CodigoAplicativo = cod_app;

				JObject obj_licencia = jobjeto.datos_licencia;
				ValidarLicencia datos_licencia = new ValidarLicencia();
				if (obj_licencia != null)
					datos_licencia = obj_licencia.ToObject<ValidarLicencia>();
				else
					throw new ApplicationException("Datos de validación vacíos");

				datos_licencia.CodigoAplicativo = cod_app;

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

				url_licenciamiento = "http://localhost:50721/";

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
