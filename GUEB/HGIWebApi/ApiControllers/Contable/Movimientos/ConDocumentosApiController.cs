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

namespace HGIWebApi.ApiControllers.Contable.Movimientos
{
	public class ConDocumentosApiController : ApiController
	{

		//****Validar permiso que se va a manejar para agregarlo o va ser el mismo de contabilidad
		private string CodigoOpcion = CodigosPermisos.Contabilidad;

		// GET: api/ConDocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConDocumentos/Consultar")]
		public HttpResponseMessage Consultar(string codigo_comprobante)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				List<TblConDocumentos> documentos = _documento.Consultar(codigo_comprobante);

				object resultado;
				//Resultado de validación con permisos
				resultado = documentos.Select(d => new
				{
					d.StrComprobante,
					d.IntDocumento,
					d.DatFecha,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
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

		// GET: api/ConDocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/ConDocumentos/ConsultarPorDocumento")]
		public HttpResponseMessage ConsultarPorDocumento(Guid id_seguridad)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				TblConDocumentos documento = _documento.ConsultarPorCodigo(id_seguridad);

				if (documento == null)
					throw new ApplicationException("Documento no encontrado");

				//Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
				//**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
				//Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				//Resultado de validación con permisos
				var resultado = new
				{
					habilitar_documento,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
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
		}


		[JwtAuthentication]
		[HttpPost]
		[Route("api/ConDocumentos/Insertar")]
		public HttpResponseMessage Insertar(TblConDocumentos TblconDocumentos)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				//Guardamos registro
				TblConDocumentos documento = _documento.Insertar(TblconDocumentos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
					}
				};
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (ExcepcionHgi e)
			{
				//Cl_RegistroLog.Guardar(string.Format("{0}-{1}", TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento), "Api", e.Message, e.InnerException.Message);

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
		[HttpPut]
		[Route("api/ConDocumentos/Actualizar")]
		public HttpResponseMessage Actualizar(TblConDocumentos TblConDocumentos)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				//Guardamos registro
				TblConDocumentos documento = _documento.Actualizar(TblConDocumentos);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						det.StrCuentaNIIF,
						det.StrDetalle,
						det.StrTercero,
						det.StrReferencia,
						det.IntDebito,
						det.IntCredito,
						det.IntBase,
						det.IntBase2,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						auth.App_Opcion_Usuario.Imprimir,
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

		[JwtAuthentication]
		[HttpDelete]
		[Route("api/ConDocumentos/Eliminar")]
		public HttpResponseMessage Eliminar(Guid doc_idSeguridad)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);

				TblConDocumentos documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

				_documento.Eliminar(documento);

				return Request.CreateResponse(HttpStatusCode.OK, _documento);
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