using HGICtrlAdministrativo.Productos;
using HGICtrlUtilidades;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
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



		[AllowAnonymous]
		[HttpPost]
		[Route("Api/ProcesosEcommerce/creaproductofisico")]
		public HttpResponseMessage creaproductofisico(List<string> productos)
		{
			try
			{
				ModeloAutenticacion modelo_autenticacion = new ModeloAutenticacion(Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_CodigoEmpresa"), Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_ServidorBD"), Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_NombreBD"), Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_UserBD"), Cl_InfoConfiguracionServer.ObtenerAppSettings("Ecommerce_PassBD"), 1, 1, "ECOMMERCE", MotorBd.Sql, true);
				Ctrl_Productos ctrl_ecommerce = new Ctrl_Productos(modelo_autenticacion);
				//ctrl_ecommerce.ValidarItems(lista_productos);

				List<TblProductos> Lista_Productos = ctrl_ecommerce.ConsultaProductos(productos);

				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
				string ruta_plantilla_html = string.Format(@"{0}\producto.html", ruta_fisica);

				FileInfo file = new FileInfo(ruta_plantilla_html);

				string contenido_original = file.OpenText().ReadToEnd();

				foreach (TblProductos producto in Lista_Productos)
				{
					try
					{
						string codigo_producto = producto.StrDescripcionUrlEcomerce;
						string contenido = contenido_original.Replace("ng-init=''", string.Format("ng-init=\"producto = '{0}'\"", codigo_producto));

						using (System.IO.StreamWriter archivo = new System.IO.StreamWriter(string.Format(@"{0}\item\{1}.html", ruta_fisica,codigo_producto)))
						{
							archivo.WriteLine(contenido);
						}
					}
					catch (Exception)
					{
						
					}
				}

				return Request.CreateResponse(HttpStatusCode.OK, "Si");
			}
			catch (Exception excepcion)
			{
				return Request.CreateResponse(HttpStatusCode.Conflict, excepcion.Message);
			}
		}



	}
}
