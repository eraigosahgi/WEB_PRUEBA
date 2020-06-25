using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using HGIData.Modelo;
using WebApi.Jwt.Filters;
using HGIWebApi.Controllers.Autenticacion;
using HGICtrlUtilidades;
using System.Net;
using HGICtrlContable.Movimientos;

namespace HGIWebApi.ApiControllers.Contable.Movimientos
{
	public class ConDocumentosDetalleApiController : ApiController
	{

		//****Validar permiso que se va a manejar para agregarlo o va ser el mismo de contabilidad
		private string CodigoOpcion = "20211";



		[JwtAuthentication]
		[HttpPost]
		[Route("api/ConDocumentosDetalle/Consultar")]
		public HttpResponseMessage Consultar(string codigo_comprobante, int codigo_documento)
		{

			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
				
				HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle _detalle = new HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle(auth);
				

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);
				TblConDocumentos documento = _documento.ConsultarPorCodigo(codigo_comprobante, codigo_documento);								

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						DescripcionPCGA = det.TblPlanContablePCGA.StrDescripcion,
						det.StrCuentaNIIF,
						DescripcionNIIF = det.TblPlanContableNIIF.StrDescripcion,
						det.StrDetalle,
						det.StrTercero,
						det.TblTerceros.StrNombre,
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
		[HttpPost]
		[Route("api/ConDocumentosDetalle/Insertar")]
		public HttpResponseMessage Insertar(TblConDetalleDocumentos TblConDetalleDocumentos)
		{

			try
			{

				ModeloAutenticacion auth = null;
				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
				}

				HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle _detalle = new HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle(auth);

				//Guardamos registro
				TblConDetalleDocumentos.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
				TblConDetalleDocumentos detalle = _detalle.Insertar(TblConDetalleDocumentos);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);
				TblConDocumentos documento = _documento.ConsultarPorCodigo(detalle.StrComprobante, detalle.IntDocumento);

				//Proceso que hace ERP
				//_documento.TotalesDocumento(ref documento);

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					documento.IdSeguridad,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						DescripcionPCGA = det.TblPlanContablePCGA.StrDescripcion,
						det.StrCuentaNIIF,
						DescripcionNIIF = det.TblPlanContableNIIF.StrDescripcion,
						det.StrDetalle,
						det.StrTercero,
						det.TblTerceros.StrNombre,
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
		[Route("api/ConDocumentosDetalle/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{
				ModeloAutenticacion auth = null;
				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
				}

				HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle _detalle = new HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle(auth);
				TblConDetalleDocumentos detalle = _detalle.ConsultarPorCodigo(IdSeguridad);

				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);
				TblConDocumentos documento_validacion = _documento.ConsultarPorCodigo(detalle.StrComprobante, detalle.IntDocumento);

				if (_documento.Validar(documento_validacion, 2, 2) == true)
				{
					_detalle.Eliminar(detalle);
					
				}

				var habilitar_documento = (documento_validacion.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


				//Se consulta nuevamente para poder actualizar realmente el encabezado y detalles en la vista
				HGICtrlContable.Movimientos.Ctrl_ConDocumentos _documento_consulta = new HGICtrlContable.Movimientos.Ctrl_ConDocumentos(auth);
				TblConDocumentos documento = _documento_consulta.ConsultarPorCodigo(detalle.StrComprobante, detalle.IntDocumento);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					documento.IdSeguridad,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						DescripcionPCGA = det.TblPlanContablePCGA.StrDescripcion,
						det.StrCuentaNIIF,
						DescripcionNIIF = det.TblPlanContableNIIF.StrDescripcion,
						det.StrDetalle,
						det.StrTercero,
						det.TblTerceros.StrNombre,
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
		[HttpPut]
		[Route("api/ConDocumentosDetalle/Actualizar")]
		public HttpResponseMessage Actualizar(TblConDetalleDocumentos TblConDetalleDocumentos)
		{
			try
			{

				ModeloAutenticacion auth = null;
				try
				{
					auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);
				}
				catch (Exception)
				{
					auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);
				}

				HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle _detalle = new HGICtrlContable.Movimientos.Ctrl_ConDocumentosDetalle(auth);

				Ctrl_ConDocumentos _documento = new Ctrl_ConDocumentos(auth);
				

				//Guardamos registro
				TblConDetalleDocumentos.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

				TblConDocumentos documento = _detalle.ActualizarDocumentoDet(TblConDetalleDocumentos);

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


				documento = _documento.ConsultarPorCodigo(TblConDetalleDocumentos.StrComprobante, TblConDetalleDocumentos.IntDocumento);


				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento,
					documento.StrComprobante,
					documento.IntDocumento,
					documento.DatFecha,
					documento.IdSeguridad,
					Comprobante = documento.TblComprobantes.StrDescripcion,
					debito = documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					credito = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito),
					diferencia = documento.TblConDetalleDocumentos.Sum(x => x.IntCredito) - documento.TblConDetalleDocumentos.Sum(x => x.IntDebito),
					detalles = documento.TblConDetalleDocumentos.Select(det => new
					{
						det.StrComprobante,
						det.IntDocumento,
						det.StrCuentaPCGA,
						DescripcionPCGA = det.TblPlanContablePCGA.StrDescripcion,
						det.StrCuentaNIIF,
						DescripcionNIIF = det.TblPlanContableNIIF.StrDescripcion,
						det.StrDetalle,
						det.StrTercero,
						det.TblTerceros.StrNombre,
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



	}
}