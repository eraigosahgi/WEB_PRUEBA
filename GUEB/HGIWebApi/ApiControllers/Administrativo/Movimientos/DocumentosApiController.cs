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

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocumentosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Documentos;

		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Documentos/Consultar")]
		public HttpResponseMessage Consultar(string codigo_transaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

				List<TblDocumentos> documentos = _documento.Consultar(codigo_transaccion);

				object resultado;
				//Resultado de validación con permisos
				resultado = documentos.Select(d => new
				{
					d.IntTransaccion,
					d.IntDocumento,
					d.StrTercero,
					d.DatFecha,
					d.IntDocRef,
					d.DatVencimiento,
					d.StrPlazo,
					d.IntPorDescuento,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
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
		[HttpPost]
		[Route("api/Documentos/Insertar")]
		public HttpResponseMessage Insertar(TblDocumentos TblDocumentos)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

				//Guardamos registro
				TblDocumentos documento = _documento.Insertar(TblDocumentos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					documento.IntTransaccion,
					documento.IntDocumento,
					documento.StrTercero,
					documento.DatFecha,
					documento.IntDocRef,
					documento.DatVencimiento,
					documento.StrPlazo,
					documento.IntPorDescuento,
					documento.IdSeguridad,
					detalle = documento.TblDetalleDocumentos.Select( det => new
					{
						det.IntTransaccion,
						det.IntDocumento,
						det.StrProducto
					}), 
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
					}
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



	}
}