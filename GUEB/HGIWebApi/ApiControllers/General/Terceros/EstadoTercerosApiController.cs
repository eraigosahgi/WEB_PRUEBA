using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class EstadoTercerosApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.Terceros;


		#region Consultar
		// GET: api/EstadoTerceros
		[JwtAuthentication]
		[HttpGet]
		[Route("api/EstadoTerceros/Consultar")]
		public HttpResponseMessage Consultar()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_EstadoTerceros _estado = new Ctrl_EstadoTerceros(auth);

				List<TblEstados> _estados = _estado.Consultar();

				object resultado;
				
				//Resultado de validación sin permisos
				resultado = _estados.Select(d => new
				{
					Codigo = d.IntIdEstado.ToString(),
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


		// GET: api/EstadoTerceros
		[JwtAuthentication]
		[HttpGet]
		[Route("api/EstadoTerceros/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(short codigo_Estado)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Terceros.Ctrl_EstadoTerceros _estado = new HGICtrlGeneral.Terceros.Ctrl_EstadoTerceros(auth);

				TblEstados estado = _estado.Consultar(codigo_Estado);
				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						estado.IntIdEstado,
						estado.StrDescripcion,
					}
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

			//select datos).OrderByDescending(x => x.DatFechaDocumento).Skip(Desde).Take(Hasta).ToList();			
		}

		#endregion

	}
}