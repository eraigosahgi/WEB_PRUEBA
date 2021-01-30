using HGICtrlUtilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static HGICtrlAdministrativo.Ecommerce.Ctrl_EcommerceDoc;
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

namespace HGIERPWeb.Controllers.Ecommerce
{
	public class ProcesosEcommerceController : ApiController
	{

		[AllowAnonymous]
		[HttpPost]
		[Route("Api/ProcesosEcommerce/GenerarClave")]
		public HttpResponseMessage GenerarClave(ProductoEcommerce producto)
		{
			try
			{
				Ctrl_ValidacionesEcommerce ctrl_ecommerce = new Ctrl_ValidacionesEcommerce();
				producto.ClaveSeguridad = ctrl_ecommerce.GenerarClave(producto);

				return Request.CreateResponse(HttpStatusCode.OK, producto);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}


		[AllowAnonymous]
		[HttpPost]
		[Route("Api/ProcesosEcommerce/ValidarItems")]
		public HttpResponseMessage ValidarItems(List<ProductoEcommerce> lista_productos)
		{
			try
			{
				Ctrl_ValidacionesEcommerce ctrl_ecommerce = new Ctrl_ValidacionesEcommerce();
				ctrl_ecommerce.ValidarItems(lista_productos);

				return Request.CreateResponse(HttpStatusCode.OK, lista_productos);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}
		


	}
}
