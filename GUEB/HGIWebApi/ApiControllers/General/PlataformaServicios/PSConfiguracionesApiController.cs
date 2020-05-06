using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.PlataformaServicios
{
	public class PSConfiguracionesApiController : ApiController

	{   // GET: api/PSConfiguracionesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/PSConfiguraciones/ObtenerUrl")]
		public HttpResponseMessage ObtenerUrl(int ambiente, int version)
		{
			try
			{
				Cl_Configuraciones _configuraciones = new Cl_Configuraciones();

				AmbientesUrl aenum_ambiente = Cl_Enumeracion.GetEnumObjectByValue<AmbientesUrl>(ambiente);

				if (aenum_ambiente == null)
					throw new ApplicationException("Ambiente no encontrado.");

				// obtiene el parámetro de configuración para consultar la URL de Plataforma
				string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				string url_retorno = _configuraciones.ObtenerUrl(ruta_plataforma_servicios, aenum_ambiente, version);


				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, url_retorno);
			}
			catch (ExcepcionHgi e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
	}
}
