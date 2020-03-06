using HGICtrlGeneral.ImpuestosUnidades;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.ImpuestosUnidades
{
	public class TarifasCreeApiController : ApiController
	{

		#region Consultar
		// GET: api/ActividadesEconomicasApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/TarifasCree/Consultar")]
		public HttpResponseMessage Consultar()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_TarifasCree _objeto = new Ctrl_TarifasCree(auth);

				List<TblTarifasCree> datos = _objeto.Consultar();

				object resultado = datos.Select(d => new
				{
					Codigo = d.IntIdTarifaCree.ToString(),
					Descripcion = d.StrDescripcion,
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


		#endregion

	}
}
