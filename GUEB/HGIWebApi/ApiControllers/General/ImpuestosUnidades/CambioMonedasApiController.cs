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
    public class CambioMonedasApiController : ApiController
    {

		private string CodigoOpcion = CodigosPermisos.Monedas;

		[JwtAuthentication]
		[HttpPut]
		[Route("api/CambioMonedas/Actualizar")]
		public HttpResponseMessage Actualizar(DateTime fecha_cambio,TblCambioMonedas objeto)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_MonedasCambio _objeto = new Ctrl_MonedasCambio(auth);

				TblCambioMonedas datos = _objeto.Actualizar(objeto, fecha_cambio);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrMoneda,
						datos.DatFecha,
						datos.IntCambio
					}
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


		[JwtAuthentication]
		[HttpPost]
		[Route("api/CambioMonedas/Insertar")]
		public HttpResponseMessage Insertar(TblCambioMonedas objeto)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_MonedasCambio _objeto = new Ctrl_MonedasCambio(auth);

				TblCambioMonedas datos = _objeto.Insertar(objeto);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrMoneda,
						datos.DatFecha,
						datos.IntCambio
					}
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

		[JwtAuthentication]
		[HttpDelete]
		[Route("api/CambioMonedas/Eliminar")]
		public HttpResponseMessage Eliminar(DateTime fecha_cambio,string moneda)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				Ctrl_MonedasCambio _objeto = new Ctrl_MonedasCambio(auth);


				TblCambioMonedas datos = _objeto.Consultar(moneda,fecha_cambio);

				datos = _objeto.Eliminar(datos);

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.StrMoneda,
						datos.DatFecha,
						datos.IntCambio
					}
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

	}
}
