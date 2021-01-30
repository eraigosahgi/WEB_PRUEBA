using HGICtrlGeneral.PagosElectronicos;
using HGICtrlUtilidades;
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
				// obtiene el parámetro de configuración para almacenar los archivos físicos
				string id_comercio = Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE");

				Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();

				objeto_base.StrIdSeguridadComercio = new Guid(id_comercio);
				objeto_base.IntIdAplicativo = AplicativosPlataforma.Happgi.GetHashCode();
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

	}
}
