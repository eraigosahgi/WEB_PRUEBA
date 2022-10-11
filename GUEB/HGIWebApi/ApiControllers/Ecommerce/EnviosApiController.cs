using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Ecommerce;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos.Envios;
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
	public class EnviosApiController : ApiController
	{
		#region ApiKey
		#endregion

		#region Usuario

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Envios/CrearCuenta")]
		public HttpResponseMessage CrearCuenta(CreateUser datos_peticion)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				CreateUser response = ctrl_envios.CrearCuenta(datos_peticion);

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/Envios/CuentaEnvios")]
		public HttpResponseMessage CuentaEnvios()
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				ApiKey response = ctrl_envios.CuentaEnvios();

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/ActualizarClaveEnvios")]
		public HttpResponseMessage ActualizarClaveEnvios(string clave)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				ApiKey response = ctrl_envios.ActualizarClaveEnvios(clave);

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Obtener Transportadoras (getDeliveryCompanies)
		#endregion

		#region Obtener Historial Envios (getSendings)
		#endregion

		#region Obtener Seguimiento de Envío (getSendingTracking)
		#endregion

		#region Actualizar Entregas

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/ActualizarEntregas")]
		public HttpResponseMessage ActualizarEntregas(Guid id_asociado, short tipo_dependencia)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				List<TblEcommerceEntrega> datos = ctrl_envios.ActualizarEntregas(id_asociado, tipo_dependencia);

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
					item.StrEstadoEnvio,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
					ItemsAsociados = (!string.IsNullOrWhiteSpace(item.StrItemsAsociados)) ? JsonConvert.DeserializeObject<List<ProductoEcommerce>>(item.StrItemsAsociados) : null,
				});

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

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

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/ProgramarEnvio")]
		public HttpResponseMessage ProgramarEnvio(List<TblEcommerceEntrega> lista_entregas, short tipo_dependencia)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				List<TblEcommerceEntrega> datos = ctrl_envios.ProgramarEnvio(lista_entregas, tipo_dependencia, Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp"));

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
					item.StrEstadoEnvio,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
				});

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Calcelar Envío (cancelSending)

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/CancelarEnvio")]
		public HttpResponseMessage CancelarEnvio(Guid id_entrega, short tipo_dependencia, Guid id_usuario)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				TblEcommerceEntrega item = ctrl_envios.CancelarEnvio(id_entrega, tipo_dependencia, id_usuario);

				Ctrl_Transportadoras ctrl_transportadoras = new Ctrl_Transportadoras(auth);

				var response = new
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
					item.StrEstadoEnvio,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Reprogramar Envío

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/ReprogramarEnvio")]
		public HttpResponseMessage ReprogramarEnvio(Guid id_entrega, short tipo_dependencia, Guid id_usuario)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				List<TblEcommerceEntrega> datos = ctrl_envios.ReprogramarEnvio(id_entrega, tipo_dependencia, id_usuario, Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp"));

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
					item.StrEstadoEnvio,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
				});

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Recoger en Tienda

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/ProgramarRecogerTienda")]
		public HttpResponseMessage ProgramarRecogerTienda(Guid id_asociado, short tipo_dependencia, Guid id_usuario)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);

				TblEcommerceEntrega item = ctrl_envios.ProgramarRecogerTienda(Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp"), id_asociado, tipo_dependencia, id_usuario);

				Ctrl_Transportadoras ctrl_transportadoras = new Ctrl_Transportadoras(auth);

				var response = new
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
					item.StrEstadoEnvio,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		#region Actualizar Envio (TblEntrega)

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Envios/ValidarProgramacionEnvio")]
		public HttpResponseMessage ValidarProgramacionEnvio(Guid id_entrega, short tipo_dependencia, Guid id_usuario)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_Envios ctrl_envios = new Ctrl_Envios(auth);
				TblEcommerceEntrega item = ctrl_envios.ValidarProgramacionEnvio(id_entrega, tipo_dependencia, id_usuario, Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp"));

				Ctrl_Transportadoras ctrl_transportadoras = new Ctrl_Transportadoras(auth);

				var response = new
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
					item.StrEstadoEnvio,
					Transportadora = ctrl_transportadoras.Consultar(item.IdTransportadora),
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

	}
}
