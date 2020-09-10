using HGICtrlAdministrativo.Ecommerce;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Terceros;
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

namespace HGIWebApi.ApiControllers
{
	public class EcommerceDocApiController : ApiController
	{

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/Insertar")]
		public HttpResponseMessage Insertar(TblEcommerceDoc EcommerceDoc)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				var resultado = _ecommerceDoc.Insertar(EcommerceDoc);

				//Respuesta correcta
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
		[HttpPost]
		[Route("api/EcommerceDoc/ConfirmarCompra")]
		public HttpResponseMessage ConfirmarCompra(Guid id_seguridad)
		{

			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				TblDocumentos documento = _ecommerceDoc.CrearDocumentoCompra(id_seguridad);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, documento.IntDocumento);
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
