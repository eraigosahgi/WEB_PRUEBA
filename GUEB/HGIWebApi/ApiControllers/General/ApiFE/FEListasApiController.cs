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

namespace HGIWebApi.ApiControllers.General.ApiFE
{
	public class FEListasApiController : ApiController
	{
		// GET: api/FEListasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/FEListasApi/Consultar")]
		public HttpResponseMessage Consultar(string codigo_lista)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGICtrlGeneral.ApiFE.Ctrl_FEListas _objeto = new HGICtrlGeneral.ApiFE.Ctrl_FEListas(auth);

				string url_plataforma = ConfigurationManager.AppSettings["RutaPlataformaServicios"].ToString();
				List<HGInetFeAPI.ServicioListaFe.ListaFE> datos = _objeto.Consultar(url_plataforma, codigo_lista);

				//Resultado de validación sin permisos
				var resultado = datos.Select(d => new
				{
					Codigo = d.CodigoItem,
					Descripcion = d.DescripcionItem
				});

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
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
