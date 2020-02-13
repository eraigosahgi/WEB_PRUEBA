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
	public class DocumentosDetalleApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Documentos;


		[JwtAuthentication]
		[HttpPost]
		[Route("api/DocumentosDetalle/Insertar")]
		public HttpResponseMessage Insertar(TblDetalleDocumentos TblDocumentosDetalle)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

				//Guardamos registro
				TblDocumentosDetalle.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
				TblDetalleDocumentos detalle = _detalle.Insertar(TblDocumentosDetalle);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion,detalle.IntDocumento);

				//Proceso que hace ERP
				_documento.TotalesDocumento(ref documento);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento=true,
					documento.IntTransaccion,
					documento.IntDocumento,
					documento.StrTercero,
					documento.DatFecha,
					documento.IntTranAux,
					documento.IntDocRef,
					documento.DatVencimiento,
					documento.StrPlazo,
					documento.IntPorDescuento,
					documento.IntValor,
					documento.IntSubtotal,
					documento.IntDDescuento,
					documento.IntIva,
					documento.IntVrImpuesto1,
					documento.IntTotal,
					documento.IntRetFte,
					documento.IntRetIva,
					documento.IntRetCree,
					documento.IntRetIca,
					documento.IntNeto,
					documento.IdSeguridad,
					documento.IntConceptoNotasDian,
					documento.StrConceptoDocAdicional,
					documento.StrObservaciones,					
					documento.DatFecha1,
					documento.DatFecha2,
					documento.DatFecha3,
					documento.DatFecha4,
					detalles = documento.TblDetalleDocumentos.Select(det => new
					{
						det.IntTransaccion,
						det.IntDocumento,
						det.StrProducto,
						det.TblProductos.StrDescripcion,
						det.IntGratis,
						det.IntCantidad,
						det.IntValorUnitario,
						det.IntValorIva,
						det.IntValorTotal,
						IntPorDescuento = det.IntPorDescuento,
						det.IntValorDescuento,
						det.IntVrImpuesto1,
						det.IntVlrBaseImpto,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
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


		[JwtAuthentication]
		[HttpPut]
		[Route("api/DocumentosDetalle/Actualizar")]
		public HttpResponseMessage Actualizar(TblDetalleDocumentos TblDocumentosDetalle)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

				//Guardamos registro
				TblDocumentosDetalle.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;

				/*
				TblDetalleDocumentos detalle_calculado = new TblDetalleDocumentos();

				detalle_calculado.StrProducto = TblDocumentosDetalle.StrProducto;
				detalle_calculado.IntCantidad = TblDocumentosDetalle.IntCantidad;
				detalle_calculado.IntValorUnitario = TblDocumentosDetalle.IntValorUnitario;
				detalle_calculado.IntPorDescuento = TblDocumentosDetalle.IntPorDescuento;
				detalle_calculado.IntValorDescuento = TblDocumentosDetalle.IntValorDescuento;
				detalle_calculado.IntGratis = TblDocumentosDetalle.IntGratis;
				detalle_calculado.IdSeguridad = TblDocumentosDetalle.IdSeguridad;
				detalle_calculado.IntTransaccion = TblDocumentosDetalle.IntTransaccion;
				detalle_calculado.IntEmpresa = TblDocumentosDetalle.IntEmpresa;
				//detalle_calculado.TblProductos.TblRetencionFte = TblDocumentosDetalle.TblProductos.TblRetencionFte;

				detalle_calculado = _detalle.Convertir(detalle_calculado);
				detalle_calculado = _detalle.CalcularDetalleAct(detalle_calculado);
				//detalle_calculado = _detalle.CalcularValores(TblDocumentosDetalle);*/

				_detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);
				TblDetalleDocumentos detalle = new TblDetalleDocumentos();
				detalle = _detalle.Actualizar(TblDocumentosDetalle);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				//detalle_calculado.TblProductos = detalle.TblProductos;

				//Proceso que hace ERP
				_documento.TotalesDocumento(ref documento);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.IntTransaccion,
					documento.IntDocumento,
					documento.StrTercero,
					documento.DatFecha,
					documento.IntTranAux,
					documento.IntDocRef,
					documento.DatVencimiento,
					documento.StrPlazo,
					documento.IntPorDescuento,
					documento.IntValor,
					documento.IntSubtotal,
					documento.IntDDescuento,
					documento.IntIva,
					documento.IntVrImpuesto1,
					documento.IntTotal,
					documento.IntRetFte,
					documento.IntRetIva,
					documento.IntRetCree,
					documento.IntRetIca,
					documento.IntNeto,
					documento.IdSeguridad,
					documento.IntConceptoNotasDian,
					documento.StrConceptoDocAdicional,
					documento.StrObservaciones,
					documento.DatFecha1,
					documento.DatFecha2,
					documento.DatFecha3,
					documento.DatFecha4,
					detalles = documento.TblDetalleDocumentos.Select(det => new
					{
						det.IntTransaccion,
						det.IntDocumento,
						det.StrProducto,
						det.TblProductos.StrDescripcion,
						det.IntGratis,
						det.IntCantidad,
						det.IntValorUnitario,
						det.IntValorIva,
						det.IntValorTotal,
						IntPorDescuento = det.IntPorDescuento,
						det.IntValorDescuento,
						det.IntVrImpuesto1,
						det.IntVlrBaseImpto,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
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


		[JwtAuthentication]
		[HttpDelete]
		[Route("api/DocumentosDetalle/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalle(auth);

				//Guardamos registro				
				TblDetalleDocumentos detalle = _detalle.ConsultarPorCodigo(IdSeguridad);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				//Proceso que hace ERP
				_documento.TotalesDocumento(ref documento);

				_detalle.Eliminar(detalle);

				//Generamos respuesta de la petición
				var resultado = new
				{
					habilitar_documento = true,
					documento.IntTransaccion,
					documento.IntDocumento,
					documento.StrTercero,
					documento.DatFecha,
					documento.IntTranAux,
					documento.IntDocRef,
					documento.DatVencimiento,
					documento.StrPlazo,
					documento.IntPorDescuento,
					documento.IntValor,
					documento.IntSubtotal,
					documento.IntDDescuento,
					documento.IntIva,
					documento.IntVrImpuesto1,
					documento.IntTotal,
					documento.IntRetFte,
					documento.IntRetIva,
					documento.IntRetCree,
					documento.IntRetIca,
					documento.IntNeto,
					documento.IdSeguridad,
					documento.IntConceptoNotasDian,
					documento.StrConceptoDocAdicional,
					documento.StrObservaciones,
					detalles = documento.TblDetalleDocumentos.Select(det => new
					{
						det.IntTransaccion,
						det.IntDocumento,
						det.StrProducto,
						det.TblProductos.StrDescripcion,
						det.IntGratis,
						det.IntCantidad,
						det.IntValorUnitario,
						det.IntValorIva,
						det.IntValorTotal,
						IntPorDescuento = det.IntPorDescuento,
						det.IntValorDescuento,
						det.IntVrImpuesto1,
						det.IntVlrBaseImpto,
						det.IdSeguridad,
						det.IntId
					}).OrderBy(d => d.IntId),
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