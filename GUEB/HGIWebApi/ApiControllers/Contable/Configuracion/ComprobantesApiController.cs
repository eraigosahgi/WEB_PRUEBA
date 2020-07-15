using HGICtrlContable.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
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

namespace HGIWebApi.ApiControllers.Contable.Configuracion
{
	public class ComprobantesApiController : ApiController
	{
		private string CodigoOpcion = "20133"; //CodigosPermisos.Configuración;

		#region Consultar

		// GET: api/ComprobantesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Comprobantes/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
				List<TblComprobantes> datos = ctrl_comprobantes.Consultar();

				Ctrl_Transacciones _transacciones = new Ctrl_Transacciones(auth);

				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = datos.Select(item => new
						{
							item.IdSeguridad,
							item.IntConsecutivo,
							item.IntContFecha,
							item.IntDiferencia,
							item.IntEmpresa,
							item.IntFinal,
							item.IntInicial,
							item.IntManConsecutivo,
							item.IntRegistros,
							item.StrDescripcion,
							item.StrIdComprobante,
							transaccion = (!string.IsNullOrEmpty(item.StrIdComprobante)) ? _transacciones.ConsultarTransaccionPorComprobante(item.StrIdComprobante) : ""
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = datos.Select(item => new
					{
						Codigo = item.StrIdComprobante,
						Descripcion = item.StrDescripcion
					});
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


		//// GET: api/ComprobantesApi
		//[JwtAuthentication]
		//[HttpGet]
		//[Route("api/Comprobantes/ConsultarPorCodigo")]
		//public HttpResponseMessage ConsultarPorCodigo(string codigo_comprobante)
		//{
		//	try
		//	{
		//		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);
		//		Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
		//		TblComprobantes datos = ctrl_comprobantes.Consultar(codigo_comprobante);
		//		Ctrl_Transacciones _transacciones = new Ctrl_Transacciones(auth);
		//		var transaccion = _transacciones.ConsultarPorComprobante(datos.StrIdComprobante);
		//		Ctrl_ParametrosContabilidadAdm _paramentroscontabilidad = new Ctrl_ParametrosContabilidadAdm(auth);
		//		var encabezado = _paramentroscontabilidad.Consultar(transaccion.IntIdTransaccion, 1);
		//		var detalle = _paramentroscontabilidad.Consultar(transaccion.IntIdTransaccion, 0);
		//		var resultado = new
		//		{
		//			auth.App_Opcion_Usuario.Ingresar,
		//			auth.App_Opcion_Usuario.Editar,
		//			auth.App_Opcion_Usuario.Eliminar,
		//			Datos = new
		//			{
		//				datos.IdSeguridad,
		//				datos.IntConsecutivo,
		//				datos.IntContFecha,
		//				datos.IntDiferencia,
		//				datos.IntEmpresa,
		//				datos.IntFinal,
		//				datos.IntInicial,
		//				datos.IntManConsecutivo,
		//				datos.IntRegistros,
		//				datos.StrDescripcion,
		//				datos.StrIdComprobante,
		//				transaccion = transaccion.IntIdTransaccion,
		//				tipo_comprobante = transaccion.IntTipoComprobante,
		//				encabezado = encabezado.Select(e => new
		//				{
		//					e.IdSeguridad,
		//					e.IntValor,
		//					e.IntResp05,
		//					e.IntRegimenTercero,
		//					e.StrNaturaleza,
		//					e.IntPorcentaje,
		//					e.StrCuentaPCGA,
		//					e.StrCuentaNIIF,
		//					e.StrDocumento,
		//					e.StrDocRef,
		//					e.StrNit,
		//					e.IntBase,
		//					e.StrDetalle,
		//					e.StrAgrupar,
		//					e.IntId
		//					//e.grupo
		//				}),
		//				detalle = detalle.Select(d => new
		//				{
		//					d.IdSeguridad,
		//					d.IntValor,
		//					d.IntResp05,
		//					d.IntRegimenTercero,
		//					d.StrNaturaleza,
		//					d.IntPorcentaje,
		//					d.StrCuentaPCGA,
		//					d.StrCuentaNIIF,
		//					d.StrDocumento,
		//					d.StrDocRef,
		//					d.StrNit,
		//					d.IntBase,
		//					d.StrDetalle,
		//					d.StrAgrupar,
		//					d.IntId
		//					//e.grupo
		//				})
		//			}
		//		};
		//		//Respuesta exitosa
		//		return Request.CreateResponse(HttpStatusCode.OK, resultado);
		//	}
		//	catch (ExcepcionHgi e)
		//	{
		//		//Aqui debemos colocar el objeto con el que se va a responder
		//		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.MensajeResultado);
		//	}
		//	catch (Exception e)
		//	{
		//		//Aqui debemos colocar el objeto con el que se va a responder
		//		return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
		//	}
		//}

		// GET: api/ComprobantesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Comprobantes/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_comprobante)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
				TblComprobantes datos = ctrl_comprobantes.Consultar(codigo_comprobante);

				Ctrl_Transacciones _transacciones = new Ctrl_Transacciones(auth);
				var transaccion = _transacciones.ConsultarPorComprobante(datos.StrIdComprobante);

				Ctrl_ParametrosContabilidadAdm _paramentroscontabilidad = new Ctrl_ParametrosContabilidadAdm(auth);

				List<TblParametrosContabilidadAdm> encabezado = null;
				List<TblParametrosContabilidadAdm> detalle = null;

				if (transaccion != null)
				{
					encabezado = _paramentroscontabilidad.Consultar(transaccion.IntIdTransaccion, 1);
					detalle = _paramentroscontabilidad.Consultar(transaccion.IntIdTransaccion, 0);
				}

				var resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						datos.IdSeguridad,
						datos.IntConsecutivo,
						datos.IntContFecha,
						datos.IntDiferencia,
						datos.IntEmpresa,
						datos.IntFinal,
						datos.IntInicial,
						datos.IntManConsecutivo,
						datos.IntRegistros,
						datos.StrDescripcion,
						datos.StrIdComprobante,
						transaccion = transaccion.IntIdTransaccion,
						tipo_comprobante = transaccion.IntTipoComprobante,
						//encabezado = encabezado.Select(e => new
						//{
						//	e.IdSeguridad,
						//	e.IntValor,
						//	e.IntResp05,
						//	e.IntRegimenTercero,
						//	e.StrNaturaleza,
						//	e.IntPorcentaje,
						//	e.StrCuentaPCGA,
						//	e.StrCuentaNIIF,
						//	e.StrDocumento,
						//	e.StrDocRef,
						//	e.StrNit,
						//	e.IntBase,
						//	e.StrDetalle,
						//	e.StrAgrupar,
						//	e.IntId
						//	//e.grupo
						//}),
						//detalle = detalle.Select(d => new
						//{
						//	d.IdSeguridad,
						//	d.IntValor,
						//	d.IntResp05,
						//	d.IntRegimenTercero,
						//	d.StrNaturaleza,
						//	d.IntPorcentaje,
						//	d.StrCuentaPCGA,
						//	d.StrCuentaNIIF,
						//	d.StrDocumento,
						//	d.StrDocRef,
						//	d.StrNit,
						//	d.IntBase,
						//	d.StrDetalle,
						//	d.StrAgrupar,
						//	d.IntId
						//	//e.grupo
						//})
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
		[HttpGet]
		[Route("api/Comprobantes/ConsultarConfiguracion")]
		public HttpResponseMessage ConsultarConfiguracion(string codigo_comprobante)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Comprobantes _comprobante = new Ctrl_Comprobantes(auth);

				TblComprobantes comprobante = _comprobante.Consultar(codigo_comprobante);

				if (comprobante == null)
					throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "el comprobante ", codigo_comprobante));


				//Se obtiene el consecutivo de esta transaccion para no tener que consultarlo cuando se va empezar hacer el documento
				Ctrl_ConDocumentos _documento = new Ctrl_ConDocumentos(auth);
				int consecutivo = _documento.ConsultarDocumentoConsecutivo(codigo_comprobante);

				//Obtenemos los datos del periodo actual
				HGICtrlGeneral.Configuracion.Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
				TblCalendarioAdm calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

				//Obtenemos el modo de la empresa
				Ctrl_Empresas controlador_empresa = new Ctrl_Empresas(auth);
				TblEmpresas datos_empresa = controlador_empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);

				var resultado = new
				{
					//retorna el ultimo consecutivo del comprobante seleccionado y permite mostrarlo en el formulario
					ultimo_consecutivo = consecutivo,
					maneja_consecutivo = (comprobante.IntManConsecutivo == 1) ? true : false,

					fecha_inicial_periodo = calendario.DatFechaInicial,
					fecha_final_periodo = calendario.DatFechaFinal,
					modo_contable_usuario = auth.App_Parametros.UsuarioModoContable,
					modo_contable_empresa = datos_empresa.IntModoGral,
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


		#endregion

		#region Actualizar

		[JwtAuthentication]
		[HttpPut]
		[Route("api/Comprobantes/Actualizar")]
		public HttpResponseMessage Actualizar(string codigo_transaccion, TblComprobantes comprobante)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
				TblComprobantes datos = ctrl_comprobantes.Actualizar(comprobante);

				Ctrl_Transacciones ctrlTransacciones = new Ctrl_Transacciones(auth);
				//actualiza el comprobante en la transaccion
				var comprobanteactualizado = ctrlTransacciones.ActualizarComprobante(comprobante.StrIdComprobante, codigo_transaccion);

				var resultado = new
				{
					datos.IdSeguridad,
					datos.IntConsecutivo,
					datos.IntContFecha,
					datos.IntDiferencia,
					datos.IntEmpresa,
					datos.IntFinal,
					datos.IntInicial,
					datos.IntManConsecutivo,
					datos.IntRegistros,
					datos.StrDescripcion,
					datos.StrIdComprobante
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

		#endregion

		#region Insertar

		[JwtAuthentication]
		[HttpPost]
		[Route("api/Comprobantes/Insertar")]
		public HttpResponseMessage Insertar(string codigo_transaccion, TblComprobantes comprobante)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
				TblComprobantes datos = ctrl_comprobantes.Insertar(comprobante);

				Ctrl_Transacciones ctrlTransacciones = new Ctrl_Transacciones(auth);
				//actualiza el comprobante en la transaccion
				var comprobanteactualizado = ctrlTransacciones.ActualizarComprobante(comprobante.StrIdComprobante, codigo_transaccion);

				var resultado = new
				{
					datos.IdSeguridad,
					datos.IntConsecutivo,
					datos.IntContFecha,
					datos.IntDiferencia,
					datos.IntEmpresa,
					datos.IntFinal,
					datos.IntInicial,
					datos.IntManConsecutivo,
					datos.IntRegistros,
					datos.StrDescripcion,
					datos.StrIdComprobante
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
		#endregion

		#region Eliminar

		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Comprobantes/Eliminar")]
		public HttpResponseMessage Eliminar(Guid IdSeguridad)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_Comprobantes ctrl_comprobantes = new Ctrl_Comprobantes(auth);
				TblComprobantes datos = ctrl_comprobantes.Eliminar(IdSeguridad);

				Ctrl_Transacciones ctrlTransacciones = new Ctrl_Transacciones(auth);
				//actualiza el comprobante en la transaccion
				var comprobanteactualizado = ctrlTransacciones.limpiarComprobante(datos.StrIdComprobante);

				var resultado = new
				{
					datos.IdSeguridad,
					datos.IntConsecutivo,
					datos.IntContFecha,
					datos.IntDiferencia,
					datos.IntEmpresa,
					datos.IntFinal,
					datos.IntInicial,
					datos.IntManConsecutivo,
					datos.IntRegistros,
					datos.StrDescripcion,
					datos.StrIdComprobante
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

	}
}
