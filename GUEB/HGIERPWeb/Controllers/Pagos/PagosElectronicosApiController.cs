using HGICtrlGeneral.PagosElectronicos;
using HGICtrlUtilidades;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace HGIERPWeb.Controllers.Pagos
{
	public class PagosElectronicosApiController : ApiController
	{

		[AllowAnonymous]
		[HttpPost]
		[Route("Api/PagosElectronicos/IniciarPago")]
		public HttpResponseMessage IniciarPago(TblPasarelaPagosPI objeto_base, bool completar)
		{
			try
			{
				Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();

				objeto_base.IntIdAplicativo = AplicativosPlataforma.Happgi.GetHashCode();
				objeto_base.StrIdSeguridadComercio = Guid.Parse(Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE"));
				objeto_base.StrAuthToken = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");

				string datos_peticion = ctrl_pagos.IniciarPago(objeto_base, completar);

				string ruta_plataforma = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");



				string ruta_completa = string.Format("{0}/Views/Pago.aspx?IdSeguridad={1}", ruta_plataforma, datos_peticion);

				return Request.CreateResponse(HttpStatusCode.OK, ruta_completa);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("Api/PagosElectronicos/IniciarPagoHGIPay")]
		public HttpResponseMessage IniciarPagoHGIPay(TblPasarelaPagosPI objeto_base, bool completar)
		{
			try
			{
				Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();

				objeto_base.IntIdAplicativo = AplicativosPlataforma.Happgi.GetHashCode();
				objeto_base.StrIdSeguridadComercio = Guid.Parse(Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE"));
				objeto_base.StrAuthToken = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaPagos");

				string datos_peticion = ctrl_pagos.IniciarPagoHGIPay(objeto_base, completar);

				return Request.CreateResponse(HttpStatusCode.OK, datos_peticion);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("api/HgipayActualizarPago")]
		public IHttpActionResult HgipayActualizarPago(ObjSondaHGIpay Objeto)
		{
			try
			{
				//Almacena la peticion tal y como llega de Payvalida
				try
				{

					
					Ctrl_Pagos ctrl = new Ctrl_Pagos();					

					var datos = ctrl.ConsultarEstadoPagoHGIPay(Objeto.payment_identifier);					

					ctrl.NotificacionCompra(datos);					

				}
				catch (Exception) { }

				return Ok();
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		[AllowAnonymous]
		[HttpPost]
		[Route("api/HgipayActualizarPago2")]
		public IHttpActionResult HgipayActualizarPago2(string payment_identifier)
		{
			try
			{
				//Almacena la peticion tal y como llega de Payvalida
				try
				{

					Utilitario.Almacenar("LLego", "900802574", "HgipayActualizarPago");
					Ctrl_Pagos ctrl = new Ctrl_Pagos();
					
					var datos = ctrl.ConsultarEstadoPagoHGIPay(payment_identifier);

					Utilitario.Almacenar(JsonConvert.SerializeObject(datos), "900802574", "HgipayActualizarPago");

					ctrl.NotificacionCompra(datos);
					Utilitario.Almacenar("Salio de la notificacion", "900802574", "HgipayActualizarPago");

				}
				catch (Exception) { }

				return Ok();
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

	}
}
