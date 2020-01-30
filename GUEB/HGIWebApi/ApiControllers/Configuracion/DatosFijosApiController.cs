using HGICtrlUtilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Configuracion
{

	public class ObjDatosFijos
	{
		public string Codigo { get; set; }
		public string Descripcion { get; set; }
	}

	public class DatosFijosApiController : ApiController
	{
		//api/DatosFijosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DatosFijosApi/ConsultarModoCon")]
		public HttpResponseMessage ConsultarModoCon()
		{
			try
			{
				List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
				ObjDatosFijos item = new ObjDatosFijos();

				foreach (var value in Enum.GetValues(typeof(ModoCon)))
				{
					string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<ModoCon>((int)value)))).Split(',');
					item = new ObjDatosFijos();
					item.Codigo = datos_enum[0].ToString();
					item.Descripcion = datos_enum[1].ToString();
					resultado.Add(item);
				}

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
