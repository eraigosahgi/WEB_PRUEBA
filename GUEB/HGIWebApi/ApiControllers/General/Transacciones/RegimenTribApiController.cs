using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.General.Transacciones
{
	public class RegimenTribApiController : ApiController
	{


		// GET: api/RegimenTribApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/RegimenTribApi/Consultar")]
		public HttpResponseMessage Consultar()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_RegimenTrib _formatosNet = new Ctrl_RegimenTrib(auth);

				List<TblRegimenTrib> formatos = _formatosNet.Consultar();

				object resultado;
				resultado = formatos.Select(d => new
				{
					Codigo = d.IntIdRegimen.ToString(),
					Descripcion = d.StrDescripcion,
					d.PorRetIva,
					d.StrCodigoDian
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



		[JwtAuthentication]
		[HttpGet]
		[Route("api/RegimenTribApi/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(int codigo_regimen)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_RegimenTrib _RegimenTrib = new Ctrl_RegimenTrib(auth);

				TblRegimenTrib regimen = _RegimenTrib.Consultar(codigo_regimen);

				var resultado = new
				{
					IntIdRegimen = regimen.IntIdRegimen.ToString(),
					regimen.StrDescripcion,
					regimen.PorRetIva,
					regimen.StrCodigoDian
				};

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
