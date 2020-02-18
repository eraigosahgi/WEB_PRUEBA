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
		[Route("api/DatosFijos/ConsultarModoCon")]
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


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DatosFijos/TipoIdentificacion")]
		public HttpResponseMessage ConsultarTipoId()
		{
			try
			{
				List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
				ObjDatosFijos item = new ObjDatosFijos();

				foreach (var value in Enum.GetValues(typeof(TipoIdentificacion)))
				{
					string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoIdentificacion>((int)value)))).Split(',');
					item = new ObjDatosFijos();
					item.Codigo = value.ToString();//datos_enum[0].ToString();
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


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DatosFijos/TipoPersona")]
		public HttpResponseMessage ConsultarTipoPersona()
		{
			try
			{
				List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
				ObjDatosFijos item = new ObjDatosFijos();

				foreach (var value in Enum.GetValues(typeof(TipoPersona)))
				{
					string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoPersona>((int)value)))).Split(',');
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


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DatosFijos/AIU")]
		public HttpResponseMessage ConsultarAIU()
		{
			try
			{
				List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
				ObjDatosFijos item = new ObjDatosFijos();

				foreach (var value in Enum.GetValues(typeof(AIU)))
				{
					string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<AIU>((int)value)))).Split(',');
					item = new ObjDatosFijos();
					item.Codigo = datos_enum[0].ToString();//value.ToString();//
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


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DatosFijos/ConsultarTipoUsuario")]
		public HttpResponseMessage ConsultarTipoUsuario()
		{
			try
			{
				List<ObjDatosFijos> resultado = new List<ObjDatosFijos>();
				ObjDatosFijos item = new ObjDatosFijos();

				foreach (var value in Enum.GetValues(typeof(TipoUsuario)))
				{
					string[] datos_enum = string.Format("{0},{1}", (int)value, (Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoUsuario>((int)value)))).Split(',');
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
