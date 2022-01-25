using HGICtrlAdministrativo.Ecommerce;
using HGICtrlGeneral.Localizacion;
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
using static HGICtrlAdministrativo.Ecommerce.Ctrl_DireccionesComprador;

namespace HGIWebApi.ApiControllers.Ecommerce
{
	public class DireccionesCompradorApiController : ApiController
	{
		#region Consultar
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DireccionesComprador/Obtener")]
		public HttpResponseMessage Obtener(Guid id_seguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_DireccionesComprador ctrl_ecommerce_doc = new Ctrl_DireccionesComprador(auth);
				TblDireccionesComprador datos = ctrl_ecommerce_doc.Consultar(id_seguridad);

				var response = new
				{
					datos.IdComprador,
					datos.IdSeguridad,
					datos.StrCiudad,
					datos.StrDireccion,
					datos.StrObservaciones
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DireccionesComprador/ObtenerPorComprador")]
		public HttpResponseMessage ObtenerPorComprador(Guid id_comprador)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Consultar, User);

				Ctrl_DireccionesComprador ctrl_ecommerce_doc = new Ctrl_DireccionesComprador(auth);
				List<DireccionDetallada> response = ctrl_ecommerce_doc.ConsultarPorComprador(id_comprador);

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
		#endregion

		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/DireccionesComprador/Insertar")]
		public HttpResponseMessage Insertar(TblDireccionesComprador TblDireccionesComprador)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Insertar, User);

				Ctrl_DireccionesComprador _objeto = new Ctrl_DireccionesComprador(auth);
				TblDireccionesComprador datos = _objeto.Insertar(TblDireccionesComprador);
				var resultado = new
				{
					datos.IdComprador,
					datos.IdSeguridad,
					datos.StrCiudad,
					datos.StrDireccion,
					datos.StrObservaciones
				};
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

		#endregion

		#region Actualizar

		// Put: api/DireccionesCompradorApi
		[JwtAuthentication]
		[HttpPut]
		[Route("api/DireccionesComprador/Actualizar")]
		public HttpResponseMessage Actualizar(TblDireccionesComprador TblDireccionesComprador)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Actualizar, User);

				Ctrl_DireccionesComprador _objeto = new Ctrl_DireccionesComprador(auth);
				TblDireccionesComprador datos = _objeto.Actualizar(TblDireccionesComprador);

				var resultado = new
				{
					datos.IdComprador,
					datos.IdSeguridad,
					datos.StrCiudad,
					datos.StrDireccion,
					datos.StrObservaciones
				};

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

		#region Eliminar

		// DELETE: api/DireccionesCompradorApi
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/DireccionesComprador/Eliminar")]
		public HttpResponseMessage Eliminar(Guid id_seguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, false, Crud.Eliminar, User);

				Ctrl_DireccionesComprador _objeto = new Ctrl_DireccionesComprador(auth);
				TblDireccionesComprador datos = _objeto.Eliminar(id_seguridad);

				var resultado = new
				{
					datos.IdComprador,
					datos.IdSeguridad,
					datos.StrCiudad,
					datos.StrDireccion,
					datos.StrObservaciones
				};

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
