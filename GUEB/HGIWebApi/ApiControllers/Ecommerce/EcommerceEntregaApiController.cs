using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Ecommerce;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using Newtonsoft.Json;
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
	public class EcommerceEntregaApiController : ApiController
	{
		#region Consultar

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceEntrega/ConsultarPorDoc")]
		public HttpResponseMessage Consultar(Guid id_asociado, short tipo_dependencia)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Consultar, User);

				Ctrl_EcommerceEntrega ctrl_ecommerce_entrega = new Ctrl_EcommerceEntrega(auth);
				List<TblEcommerceEntrega> datos = ctrl_ecommerce_entrega.Consultar(id_asociado, tipo_dependencia);

				Ctrl_Transportadoras ctrl_transportadoras = new Ctrl_Transportadoras(auth);

				var response = datos.Select(item => new
				{
					item.Guid,
					item.StrTelefono,
					item.IdEcommerceDoc,
					item.IdComprador,
					item.IdTransportadora,
					item.DatEntregaEstimada,
					item.DatFechaEntrega,
					item.StrNumeroGuia,
					item.StrGuiaTransportadora,
					item.StrItemsAsociados,
					item.IntTipoDependencia,
					item.StrDireccionComprador,
					item.IntValorFlete,
					item.StrPdfRotulo,
					item.StrPdfGuia,
					item.StrUsuarioDespacho,

					Programado = (string.IsNullOrWhiteSpace(item.StrNumeroGuia)) ? false : true,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
					ItemsAsociados = (!string.IsNullOrWhiteSpace(item.StrItemsAsociados)) ? JsonConvert.DeserializeObject<List<ProductoEcommerce>>(item.StrItemsAsociados) : null,
				});

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		#endregion

	}
}
