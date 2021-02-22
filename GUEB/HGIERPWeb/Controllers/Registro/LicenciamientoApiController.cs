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
		public HttpResponseMessage ValidacionLicencia(string identificacion_empresa, bool eliminar_archivo = false)
		{
			try
			{
				string cod_app = CodigosAplicativo.Happgi.GetHashCode().ToString();

				Peticion objeto_peticion = new Peticion();
				objeto_peticion.CodigoAplicativo = cod_app;
				objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
				objeto_peticion.EdicionAplicativo = 99;

				ValidarLicencia datos_licencia = new ValidarLicencia();
				datos_licencia.CodigoAplicativo = cod_app;
				datos_licencia.CodigoCompania = "-1";
				datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
				datos_licencia.IdentificacionEmpresa = identificacion_empresa;

				// obtiene el parámetro de configuración para consultar la URL de Plataforma
				string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				// obtiene el parámetro de configuración para almacenar los archivos físicos
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();

				RespuestaLicenciaHappgi respuesta_licencia = ctl_licencia.ProcesarLicenciaHappgi(objeto_peticion, datos_licencia, ruta_plataforma_servicios, ruta_fisica, eliminar_archivo);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}


		[AllowAnonymous]
		[HttpGet]
		[Route("Api/Licenciamiento/ValidacionLicenciaEcommerce")]
		public HttpResponseMessage ValidacionLicenciaEcommerce()
		{
			try
			{
				string identificacion_empresa = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaEcommerce");

				string cod_app = CodigosAplicativo.HGIEcommerce.GetHashCode().ToString();

				Peticion objeto_peticion = new Peticion();
				objeto_peticion.CodigoAplicativo = cod_app;
				objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
				objeto_peticion.EdicionAplicativo = 1;

				ValidarLicencia datos_licencia = new ValidarLicencia();
				datos_licencia.CodigoAplicativo = cod_app;
				datos_licencia.CodigoCompania = "1";
				datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
				datos_licencia.IdentificacionEmpresa = identificacion_empresa;

				// obtiene el parámetro de configuración para consultar la URL de Plataforma
				string ruta_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				// obtiene el parámetro de configuración para almacenar los archivos físicos
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");

				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
				RespuestaLicenciamiento respuesta_licencia = ctl_licencia.ProcesarLicenciaEcommerce(objeto_peticion, datos_licencia, ruta_plataforma_servicios, identificacion_empresa, ruta_fisica);

				return Request.CreateResponse(HttpStatusCode.OK, respuesta_licencia);
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}


	}
}
