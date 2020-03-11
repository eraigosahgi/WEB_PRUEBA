using HGICtrlAdministrativo;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGInetFeAPI.ServicioResolucion;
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
	public class FEResolucionApiController : ApiController
	{
		// GET: api/FEResolucion
		[JwtAuthentication]
		[HttpPost]
		[Route("api/FEResolucion/Consultar")]
		public HttpResponseMessage Consultar(TblTransacciones datos_transaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				HGICtrlGeneral.ApiFE.Ctrl_Resolucion _transaccion = new HGICtrlGeneral.ApiFE.Ctrl_Resolucion(auth);

				string url_plataforma = ConfigurationManager.AppSettings["RutaPlataformaServicios"].ToString();

				Resolucion datos_resolucion = _transaccion.ConsultarResolucionPlataforma(url_plataforma, datos_transaccion);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, datos_resolucion);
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
