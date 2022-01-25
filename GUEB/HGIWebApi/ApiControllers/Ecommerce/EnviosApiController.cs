using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos.Envios;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Ecommerce
{
	public class EnviosApiController : ApiController
	{
		#region ApiKey
		#endregion

		#region Obtener Transportadoras (getDeliveryCompanies)
		#endregion

		#region Obtener Historial Envios (getSendings)
		#endregion

		#region Obtener Seguimiento de Envío (getSendingTracking)
		#endregion

		#region Calcelar Envío (cancelSending)
		#endregion

		#region Cotizar Envío (quoteShipping)

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Envios/quoteShipping")]
		public HttpResponseMessage quoteShipping(quoteShipping datos_peticion)
		{
			try
			{
				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				ApiKeyResponse api_key = cl_envio.GenerarApiKey(Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios"));

				List<quoteShippingResponse> response = cl_envio.quoteShipping(api_key, datos_peticion);

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Crear Envío (createSending)
		#endregion
	}
}
