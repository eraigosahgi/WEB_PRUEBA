using HGICtrlAdministrativo;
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
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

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
		[HttpPost]
		[Route("api/Envios/CotizarEnvio")]
		public HttpResponseMessage CotizarEnvio(List<ProductoEcommerce> carro_de_compras, Guid id_asociado, short tipo_dependencia, string ciudad_destino)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				quoteShippingResponse response = ctrl_envios.CotizarEnvio(carro_de_compras, id_asociado, tipo_dependencia, ciudad_destino);

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Envios/CotizadorPaquetes")]
		public HttpResponseMessage CotizadorPaquetes(quoteShipping datos_cotizacion)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				List<quoteShippingResponse> response = ctrl_envios.CotizadorPaquetes(datos_cotizacion);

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
