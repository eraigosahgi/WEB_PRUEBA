using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using HGInetFeAPI.ServicioResolucion;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class TransaccionesApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Transacciones;

		// POST: api/TransaccionesApi
		[JwtAuthentication]
		[HttpPost]
		[Route("api/Transacciones/Insertar")]
		public HttpResponseMessage Insertar(TblTransacciones TblTransaccion)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				//Guardamos registro
				TblTransacciones transaccion = _transaccion.Insertar(TblTransaccion);

				object resultado = null;

				//Generamos respuesta de la petición
				if (transaccion != null)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = new
						{
							//GENERAL
							transaccion.IntEmpresa,
							transaccion.IntIdTransaccion,
							transaccion.StrDescripcion,
							transaccion.IntPuntoVenta,
							transaccion.IntCuadre,
							transaccion.IntOperacionDoc,
							transaccion.IntTipoDocumentoElectronico,
							transaccion.IntEstado,
							transaccion.IntManConsecutivo,
							transaccion.IntVisible,
							transaccion.IntPrecioUnitario,
							transaccion.IntImprimeCant0,

							//DOCUMENTOS
							transaccion.IntDctoRef,
							transaccion.IntManMoneda,
							transaccion.IntIvaIncluido,
							transaccion.IntManImpuesto1,
							transaccion.IntIva,
							transaccion.IntFactura,
							transaccion.IntDecimalesDet,
							transaccion.IntDecimalesCartera,
							transaccion.IntDecimalesTotales,
							transaccion.IntPlazoDoc,
							transaccion.IntUtilidad,
							transaccion.IntActualizaConsecutivo,
							transaccion.StrObservaciones,
							transaccion.IntDescuento,
							transaccion.IntCapPorDescuento,
							transaccion.IntCapturaDescuento,
							transaccion.IntCasos,
							transaccion.IntParametro1,
							transaccion.IntOpControlReferencia,
							transaccion.IntPagos,
							transaccion.IntForPagoDIAN,
							transaccion.IntConceptoDocAdicional,
							transaccion.IntGratis,
							transaccion.IntVlrBaseImpto,
							transaccion.IntTalla,
							transaccion.IntColor,
							transaccion.IntLote,
							transaccion.StrTerceroDef,
							transaccion.StrClaseDef,
							transaccion.StrFPAnticiposDef,
							transaccion.StrValParametro1,
							transaccion.StrValParametro2,
							transaccion.StrValParametro3,
							transaccion.StrValParametro4,
							transaccion.IntEditableValor1,
							transaccion.IntEditableValor2,
							transaccion.IntEditableValor3,
							transaccion.IntEditableValor4,
							transaccion.IntManPresupuesto,

							//CARTERA
							transaccion.IntDefaultCartera,
							transaccion.IntDescuentoFinProd,
							transaccion.IntTipoReciboPago,

							//INVENTARIOS
							transaccion.StrFactorTexto,
							transaccion.IntTipoTransaccion,
							transaccion.IntTipoCosteo,
							transaccion.IntIncrementaSerie,
							transaccion.IntTrEnsamble,
							transaccion.StrBodegaDef,
							transaccion.StrBodegaDDef,
							transaccion.StrCCostoDef,
							transaccion.StrSubCCostoDef,
							transaccion.StrSucursalesDef,
							transaccion.IntCambiaVrUnitario,
							transaccion.IntRegrabaDoc,

							//PEDIDOS
							transaccion.IntTransaccionPedido,
							transaccion.IntTipoComprobante,
							transaccion.IntTransaccionGenDocumento,

							//DIAN
							transaccion.StrNumResolucion,
							transaccion.StrPrefijo,
							transaccion.DatFechaIniResol,
							transaccion.DatFechaResol,
							transaccion.DatFechaAprob,
							transaccion.IntDocI,
							transaccion.IntDocF,
							transaccion.StrClaveTecnicaDIAN,
							transaccion.IntControlRangos,
							transaccion.IntManejaAnexos,
							transaccion.IntAgrupaDetalle,
							transaccion.IntEmailDependencia,
							transaccion.IntAvisoRango,
							transaccion.IntAvisoRangoDias,
							transaccion.IntMandatario,
							transaccion.StrResolucion,
							transaccion.IntEstadoFacturaE,
							transaccion.IntDocRefDian,
							transaccion.InDespatchReference,
							transaccion.IntReceiptDocument,
							transaccion.IntAdditionalReference,
							transaccion.IntFechaAdditionalReference,
							transaccion.StrIdSetDian,
							transaccion.IntFormatoFactura,

							//PARAMETROS
							transaccion.StrTipoTerceroRef,
							transaccion.StrMonedaDocAux,
							transaccion.IntAplicaValParametro1,
							transaccion.IntAplicaValParametro2,
							transaccion.IntAplicaValParametro3,
							transaccion.IntAplicaValParametro4,
							transaccion.IntManReferencia1,
							transaccion.StrTextoReferencia1,
							transaccion.IntAlfaRef1,


							//PAGOS
							transaccion.StrConceptoPago,
							transaccion.StrTipoCarteraDiferencia,
							transaccion.IntTipoReciboAux,

							//IMPUESTOS

							TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
							{
								//IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
								regimen.IdSeguridad,
								regimen.IntEmpresa,
								regimen.IntTransaccion,
								regimen.IntTerceroReg,
								regimen.IntTerceroResp05,
								regimen.IntTerceroResp07,
								regimen.IntTerceroResp09,
								regimen.IntTerceroGranC,
								regimen.IntTerceroAutoR,
								regimen.IntIva,
								IntRetIva = regimen.IntRetIva,
								regimen.BolRetFuente,
								regimen.BolRetCree,
								IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
								regimen.IntRetIca,
								regimen.IntRestaRetFte,
								regimen.IntRestaRetIva,
								regimen.IntRestaRetIca,
								regimen.IntPersonaReg,
							}),
							//DEFECTO
							transaccion.StrConceptoDocAdicionalDef,
							//
							transaccion.IntBaseReteFteXTercero,
							transaccion.IntBaseReteIvaXTercero,
							transaccion.IntBaseReteCreeAIU,

						}
					};
				}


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

		// PUT: api/TransaccionesApi
		[JwtAuthentication]
		[HttpPut]
		[Route("api/Transacciones/Actualizar")]
		public HttpResponseMessage Actualizar(TblTransacciones TblTransaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
				Ctrl_RetRegimen _retregimen = new Ctrl_RetRegimen(auth);

				List<TblRetRegimen> lista_regimen = _retregimen.Actualizar(TblTransaccion.IntIdTransaccion, TblTransaccion.TblRetRegimen.ToList());

				TblTransacciones transaccion = _transaccion.Actualizar(TblTransaccion);

				object resultado = null;

				//Generamos respuesta de la petición
				if (transaccion != null)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = new
						{
							//GENERAL
							transaccion.IntEmpresa,
							transaccion.IntIdTransaccion,
							transaccion.StrDescripcion,
							transaccion.IntPuntoVenta,
							transaccion.IntCuadre,
							transaccion.IntOperacionDoc,
							transaccion.IntTipoDocumentoElectronico,
							transaccion.IntEstado,
							transaccion.IntManConsecutivo,
							transaccion.IntVisible,
							transaccion.IntPrecioUnitario,
							transaccion.IntImprimeCant0,

							//DOCUMENTOS
							transaccion.IntDctoRef,
							transaccion.IntManMoneda,
							transaccion.IntIvaIncluido,
							transaccion.IntManImpuesto1,
							transaccion.IntIva,
							transaccion.IntFactura,
							transaccion.IntDecimalesDet,
							transaccion.IntDecimalesCartera,
							transaccion.IntDecimalesTotales,
							transaccion.IntPlazoDoc,
							transaccion.IntUtilidad,
							transaccion.IntActualizaConsecutivo,
							transaccion.StrObservaciones,
							transaccion.IntDescuento,
							transaccion.IntCapPorDescuento,
							transaccion.IntCapturaDescuento,
							transaccion.IntCasos,
							transaccion.IntParametro1,
							transaccion.IntOpControlReferencia,
							transaccion.IntPagos,
							transaccion.IntForPagoDIAN,
							transaccion.IntConceptoDocAdicional,
							transaccion.IntGratis,
							transaccion.IntVlrBaseImpto,
							transaccion.IntTalla,
							transaccion.IntColor,
							transaccion.IntLote,
							transaccion.StrTerceroDef,
							transaccion.StrClaseDef,
							transaccion.StrFPAnticiposDef,
							transaccion.StrValParametro1,
							transaccion.StrValParametro2,
							transaccion.StrValParametro3,
							transaccion.StrValParametro4,
							transaccion.IntEditableValor1,
							transaccion.IntEditableValor2,
							transaccion.IntEditableValor3,
							transaccion.IntEditableValor4,
							transaccion.IntManPresupuesto,

							//CARTERA
							transaccion.IntDefaultCartera,
							transaccion.IntDescuentoFinProd,
							transaccion.IntTipoReciboPago,

							//INVENTARIOS
							transaccion.StrFactorTexto,
							transaccion.IntTipoTransaccion,
							transaccion.IntTipoCosteo,
							transaccion.IntIncrementaSerie,
							transaccion.IntTrEnsamble,
							transaccion.StrBodegaDef,
							transaccion.StrBodegaDDef,
							transaccion.StrCCostoDef,
							transaccion.StrSubCCostoDef,
							transaccion.StrSucursalesDef,
							transaccion.IntCambiaVrUnitario,
							transaccion.IntRegrabaDoc,

							//PEDIDOS
							transaccion.IntTransaccionPedido,
							transaccion.IntTipoComprobante,
							transaccion.IntTransaccionGenDocumento,

							//DIAN
							transaccion.StrNumResolucion,
							transaccion.StrPrefijo,
							transaccion.DatFechaIniResol,
							transaccion.DatFechaResol,
							transaccion.DatFechaAprob,
							transaccion.IntDocI,
							transaccion.IntDocF,
							transaccion.StrClaveTecnicaDIAN,
							transaccion.IntControlRangos,
							transaccion.IntManejaAnexos,
							transaccion.IntAgrupaDetalle,
							transaccion.IntEmailDependencia,
							transaccion.IntAvisoRango,
							transaccion.IntAvisoRangoDias,
							transaccion.IntMandatario,
							transaccion.StrResolucion,
							transaccion.IntEstadoFacturaE,
							transaccion.IntDocRefDian,
							transaccion.InDespatchReference,
							transaccion.IntReceiptDocument,
							transaccion.IntAdditionalReference,
							transaccion.IntFechaAdditionalReference,
							transaccion.StrIdSetDian,
							transaccion.IntFormatoFactura,

							//PARAMETROS
							transaccion.StrTipoTerceroRef,
							transaccion.StrMonedaDocAux,
							transaccion.IntAplicaValParametro1,
							transaccion.IntAplicaValParametro2,
							transaccion.IntAplicaValParametro3,
							transaccion.IntAplicaValParametro4,
							transaccion.IntManReferencia1,
							transaccion.StrTextoReferencia1,
							transaccion.IntAlfaRef1,

							//PAGOS
							transaccion.StrConceptoPago,
							transaccion.StrTipoCarteraDiferencia,
							transaccion.IntTipoReciboAux,

							//IMPUESTOS

							TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
							{
								//string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
								regimen.IdSeguridad,
								regimen.IntEmpresa,
								regimen.IntTransaccion,
								regimen.IntTerceroReg,
								regimen.IntTerceroResp05,
								regimen.IntTerceroResp07,
								regimen.IntTerceroResp09,
								regimen.IntTerceroGranC,
								regimen.IntTerceroAutoR,
								regimen.IntIva,
								IntRetIva = regimen.IntRetIva,
								regimen.BolRetFuente,
								regimen.BolRetCree,
								IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
								regimen.IntRetIca,
								regimen.IntRestaRetFte,
								regimen.IntRestaRetIva,
								regimen.IntRestaRetIca,
								regimen.IntPersonaReg,
							}),
							//DEFECTO
							transaccion.StrConceptoDocAdicionalDef,
							//
							transaccion.IntBaseReteFteXTercero,
							transaccion.IntBaseReteIvaXTercero,
							transaccion.IntBaseReteCreeAIU,

						}
					};
				}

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

		// DELETE: api/TransaccionesApi
		[JwtAuthentication]
		[HttpDelete]
		[Route("api/Transacciones/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo_transaccion)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);

				transaccion = _transaccion.Eliminar(transaccion);

				object resultado = null;

				//Generamos respuesta de la petición
				if (transaccion != null)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = new
						{
							//GENERAL
							transaccion.IntEmpresa,
							transaccion.IntIdTransaccion,
							transaccion.StrDescripcion,
							transaccion.IntPuntoVenta,
							transaccion.IntCuadre,
							transaccion.IntOperacionDoc,
							transaccion.IntTipoDocumentoElectronico,
							transaccion.IntEstado,
							transaccion.IntManConsecutivo,
							transaccion.IntVisible,
							transaccion.IntPrecioUnitario,
							transaccion.IntImprimeCant0,

							//DOCUMENTOS
							transaccion.IntDctoRef,
							transaccion.IntManMoneda,
							transaccion.IntIvaIncluido,
							transaccion.IntManImpuesto1,
							transaccion.IntIva,
							transaccion.IntFactura,
							transaccion.IntDecimalesDet,
							transaccion.IntDecimalesCartera,
							transaccion.IntDecimalesTotales,
							transaccion.IntPlazoDoc,
							transaccion.IntUtilidad,
							transaccion.IntActualizaConsecutivo,
							transaccion.StrObservaciones,
							transaccion.IntDescuento,
							transaccion.IntCapPorDescuento,
							transaccion.IntCapturaDescuento,
							transaccion.IntCasos,
							transaccion.IntParametro1,
							transaccion.IntOpControlReferencia,
							transaccion.IntPagos,
							transaccion.IntForPagoDIAN,
							transaccion.IntConceptoDocAdicional,
							transaccion.IntGratis,
							transaccion.IntVlrBaseImpto,
							transaccion.IntTalla,
							transaccion.IntColor,
							transaccion.IntLote,
							transaccion.StrTerceroDef,
							transaccion.StrClaseDef,
							transaccion.StrFPAnticiposDef,
							transaccion.StrValParametro1,
							transaccion.StrValParametro2,
							transaccion.StrValParametro3,
							transaccion.StrValParametro4,
							transaccion.IntEditableValor1,
							transaccion.IntEditableValor2,
							transaccion.IntEditableValor3,
							transaccion.IntEditableValor4,
							transaccion.IntManPresupuesto,

							//CARTERA
							transaccion.IntDefaultCartera,
							transaccion.IntDescuentoFinProd,
							transaccion.IntTipoReciboPago,

							//INVENTARIOS
							transaccion.StrFactorTexto,
							transaccion.IntTipoTransaccion,
							transaccion.IntTipoCosteo,
							transaccion.IntIncrementaSerie,
							transaccion.IntTrEnsamble,
							transaccion.StrBodegaDef,
							transaccion.StrBodegaDDef,
							transaccion.StrCCostoDef,
							transaccion.StrSubCCostoDef,
							transaccion.StrSucursalesDef,
							transaccion.IntCambiaVrUnitario,
							transaccion.IntRegrabaDoc,

							//PEDIDOS
							transaccion.IntTransaccionPedido,
							transaccion.IntTipoComprobante,
							transaccion.IntTransaccionGenDocumento,

							//DIAN
							transaccion.StrNumResolucion,
							transaccion.StrPrefijo,
							transaccion.DatFechaIniResol,
							transaccion.DatFechaResol,
							transaccion.DatFechaAprob,
							transaccion.IntDocI,
							transaccion.IntDocF,
							transaccion.StrClaveTecnicaDIAN,
							transaccion.IntControlRangos,
							transaccion.IntManejaAnexos,
							transaccion.IntAgrupaDetalle,
							transaccion.IntEmailDependencia,
							transaccion.IntAvisoRango,
							transaccion.IntAvisoRangoDias,
							transaccion.IntMandatario,
							transaccion.StrResolucion,
							transaccion.IntEstadoFacturaE,
							transaccion.IntDocRefDian,
							transaccion.InDespatchReference,
							transaccion.IntReceiptDocument,
							transaccion.IntAdditionalReference,
							transaccion.IntFechaAdditionalReference,
							transaccion.StrIdSetDian,
							transaccion.IntFormatoFactura,

							//PARAMETROS
							transaccion.StrTipoTerceroRef,
							transaccion.StrMonedaDocAux,
							transaccion.IntAplicaValParametro1,
							transaccion.IntAplicaValParametro2,
							transaccion.IntAplicaValParametro3,
							transaccion.IntAplicaValParametro4,
							transaccion.IntManReferencia1,
							transaccion.StrTextoReferencia1,
							transaccion.IntAlfaRef1,

							//PAGOS
							transaccion.StrConceptoPago,
							transaccion.StrTipoCarteraDiferencia,
							transaccion.IntTipoReciboAux,

							//IMPUESTOS

							TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
							{
								//IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
								regimen.IdSeguridad,
								regimen.IntEmpresa,
								regimen.IntTransaccion,
								regimen.IntTerceroReg,
								regimen.IntTerceroResp05,
								regimen.IntTerceroResp07,
								regimen.IntTerceroResp09,
								regimen.IntTerceroGranC,
								regimen.IntTerceroAutoR,
								regimen.IntIva,
								IntRetIva = regimen.IntRetIva,
								regimen.BolRetFuente,
								regimen.BolRetCree,
								IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
								regimen.IntRetIca,
								regimen.IntRestaRetFte,
								regimen.IntRestaRetIva,
								regimen.IntRestaRetIca,
								regimen.IntPersonaReg,
							}),
							//DEFECTO
							transaccion.StrConceptoDocAdicionalDef,
							//
							transaccion.IntBaseReteFteXTercero,
							transaccion.IntBaseReteIvaXTercero,
							transaccion.IntBaseReteCreeAIU,

						}
					};
				}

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



		#region Consultar

		// GET: api/TransaccionesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Transacciones/Consultar")]
		public HttpResponseMessage Consultar(bool valida_permiso = true)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, valida_permiso, Crud.Consultar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				List<TblTransacciones> transacciones = _transaccion.Consultar();

				Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
				TblCalendarioAdm calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
				object resultado;
				//Resultado de validación con permisos
				if (valida_permiso)
				{
					resultado = new
					{

						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
						Datos = transacciones.Select(transaccion => new
						{
							//GENERAL
							transaccion.IntEmpresa,
							transaccion.IntIdTransaccion,
							transaccion.StrDescripcion,
							transaccion.IntPuntoVenta,
							transaccion.IntCuadre,
							transaccion.IntOperacionDoc,
							transaccion.IntTipoDocumentoElectronico,
							transaccion.IntEstado,
							transaccion.IntManConsecutivo,
							transaccion.IntVisible,
							transaccion.IntPrecioUnitario,
							transaccion.IntImprimeCant0,
							fecha_inicial_periodo = calendario.DatFechaInicial,
							fecha_final_periodo = calendario.DatFechaFinal,

							//DOCUMENTOS
							transaccion.IntDctoRef,
							transaccion.IntManMoneda,
							transaccion.IntIvaIncluido,
							transaccion.IntManImpuesto1,
							transaccion.IntIva,
							transaccion.IntFactura,
							transaccion.IntDecimalesDet,
							transaccion.IntDecimalesCartera,
							transaccion.IntDecimalesTotales,
							transaccion.IntPlazoDoc,
							transaccion.IntUtilidad,
							transaccion.IntActualizaConsecutivo,
							transaccion.StrObservaciones,
							transaccion.IntDescuento,
							transaccion.IntCapPorDescuento,
							transaccion.IntCapturaDescuento,
							transaccion.IntCasos,
							transaccion.IntParametro1,
							transaccion.IntOpControlReferencia,
							transaccion.IntPagos,
							transaccion.IntForPagoDIAN,
							transaccion.IntConceptoDocAdicional,
							transaccion.IntGratis,
							transaccion.IntVlrBaseImpto,
							transaccion.IntTalla,
							transaccion.IntColor,
							transaccion.IntLote,
							transaccion.StrTerceroDef,
							transaccion.StrClaseDef,
							transaccion.StrFPAnticiposDef,
							transaccion.StrValParametro1,
							transaccion.StrValParametro2,
							transaccion.StrValParametro3,
							transaccion.StrValParametro4,
							transaccion.IntEditableValor1,
							transaccion.IntEditableValor2,
							transaccion.IntEditableValor3,
							transaccion.IntEditableValor4,
							transaccion.IntManPresupuesto,

							//CARTERA
							transaccion.IntDefaultCartera,
							transaccion.IntDescuentoFinProd,
							transaccion.IntTipoReciboPago,

							//INVENTARIOS
							transaccion.StrFactorTexto,
							transaccion.IntTipoTransaccion,
							transaccion.IntTipoCosteo,
							transaccion.IntIncrementaSerie,
							transaccion.IntTrEnsamble,
							transaccion.StrBodegaDef,
							transaccion.StrBodegaDDef,
							transaccion.StrCCostoDef,
							transaccion.StrSubCCostoDef,
							transaccion.StrSucursalesDef,
							transaccion.IntCambiaVrUnitario,
							transaccion.IntRegrabaDoc,

							//PEDIDOS
							transaccion.IntTransaccionPedido,
							transaccion.IntTipoComprobante,
							transaccion.IntTransaccionGenDocumento,

							//DIAN
							transaccion.StrNumResolucion,
							transaccion.StrPrefijo,
							transaccion.DatFechaIniResol,
							transaccion.DatFechaResol,
							transaccion.DatFechaAprob,
							transaccion.IntDocI,
							transaccion.IntDocF,
							transaccion.StrClaveTecnicaDIAN,
							transaccion.IntControlRangos,
							transaccion.IntManejaAnexos,
							transaccion.IntAgrupaDetalle,
							transaccion.IntEmailDependencia,
							transaccion.IntAvisoRango,
							transaccion.IntAvisoRangoDias,
							transaccion.IntMandatario,
							transaccion.StrResolucion,
							transaccion.IntEstadoFacturaE,
							transaccion.IntDocRefDian,
							transaccion.InDespatchReference,
							transaccion.IntReceiptDocument,
							transaccion.IntAdditionalReference,
							transaccion.IntFechaAdditionalReference,
							transaccion.StrIdSetDian,
							transaccion.IntFormatoFactura,

							//PARAMETROS
							transaccion.StrTipoTerceroRef,
							transaccion.StrMonedaDocAux,
							transaccion.IntAplicaValParametro1,
							transaccion.IntAplicaValParametro2,
							transaccion.IntAplicaValParametro3,
							transaccion.IntAplicaValParametro4,
							transaccion.IntManReferencia1,
							transaccion.StrTextoReferencia1,
							transaccion.IntAlfaRef1,

							//PAGOS
							transaccion.StrConceptoPago,
							transaccion.StrTipoCarteraDiferencia,
							transaccion.IntTipoReciboAux,

							//IMPUESTOS

							TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
							{
								//IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
								regimen.IdSeguridad,
								regimen.IntEmpresa,
								regimen.IntTransaccion,
								regimen.IntTerceroReg,
								regimen.IntTerceroResp05,
								regimen.IntTerceroResp07,
								regimen.IntTerceroResp09,
								regimen.IntTerceroGranC,
								regimen.IntTerceroAutoR,
								regimen.IntIva,
								IntRetIva = regimen.IntRetIva,//( * 100),
								regimen.BolRetFuente,
								regimen.BolRetCree,
								IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,//( * 100),
								regimen.IntRetIca,
								regimen.IntRestaRetFte,
								regimen.IntRestaRetIva,
								regimen.IntRestaRetIca,
								regimen.IntPersonaReg,
							}),
							//DEFECTO
							transaccion.StrConceptoDocAdicionalDef,
							//
							transaccion.IntBaseReteFteXTercero,
							transaccion.IntBaseReteIvaXTercero,
							transaccion.IntBaseReteCreeAIU,
						})
					};
				}
				else
				{
					//Resultado de validación sin permisos
					resultado = transacciones.Select(d => new
					{
						Codigo = d.IntIdTransaccion,
						Descripcion = d.StrDescripcion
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

		// GET: api/TransaccionesApi
		//Se crea nuevo metodo para consultar el maestro ya que desde algunos sitios se requieren algunas transacciones y desde otros sitios, se necesitan otras.
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Transacciones/ConsultarMestro")]
		public HttpResponseMessage ConsultarMestro()
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				List<TblTransacciones> transacciones = _transaccion.ConsultarMaestro();

				
				var resultado = transacciones.Select(d => new
				{
					Codigo = d.IntIdTransaccion,
					Descripcion = d.StrDescripcion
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


		// GET: api/TransaccionesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Transacciones/ConsultarPorCodigo")]
		public HttpResponseMessage ConsultarPorCodigo(string codigo_transaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);
				var resultado = new
				{

					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					Datos = new
					{
						//GENERAL
						transaccion.IntEmpresa,
						transaccion.IntIdTransaccion,
						transaccion.StrDescripcion,
						transaccion.IntPuntoVenta,
						transaccion.IntCuadre,
						transaccion.IntOperacionDoc,
						transaccion.IntTipoDocumentoElectronico,
						transaccion.IntEstado,
						transaccion.IntManConsecutivo,
						transaccion.IntVisible,
						transaccion.IntPrecioUnitario,
						transaccion.IntImprimeCant0,

						//DOCUMENTOS
						transaccion.IntDctoRef,
						transaccion.IntManMoneda,
						transaccion.IntIvaIncluido,
						transaccion.IntManImpuesto1,
						transaccion.IntIva,
						transaccion.IntFactura,
						transaccion.IntDecimalesDet,
						transaccion.IntDecimalesCartera,
						transaccion.IntDecimalesTotales,
						transaccion.IntPlazoDoc,
						transaccion.IntUtilidad,
						transaccion.IntActualizaConsecutivo,
						transaccion.StrObservaciones,
						transaccion.IntDescuento,
						transaccion.IntCapPorDescuento,
						transaccion.IntCapturaDescuento,
						transaccion.IntCasos,
						transaccion.IntParametro1,
						transaccion.IntOpControlReferencia,
						transaccion.IntPagos,
						transaccion.IntForPagoDIAN,
						transaccion.IntConceptoDocAdicional,
						transaccion.IntGratis,
						transaccion.IntVlrBaseImpto,
						transaccion.IntTalla,
						transaccion.IntColor,
						transaccion.IntLote,
						transaccion.StrTerceroDef,
						transaccion.StrClaseDef,
						transaccion.StrFPAnticiposDef,
						transaccion.StrValParametro1,
						transaccion.StrValParametro2,
						transaccion.StrValParametro3,
						transaccion.StrValParametro4,
						transaccion.IntEditableValor1,
						transaccion.IntEditableValor2,
						transaccion.IntEditableValor3,
						transaccion.IntEditableValor4,
						transaccion.IntManPresupuesto,

						//CARTERA
						transaccion.IntDefaultCartera,
						transaccion.IntDescuentoFinProd,
						transaccion.IntTipoReciboPago,

						//INVENTARIOS
						transaccion.StrFactorTexto,
						transaccion.IntTipoTransaccion,
						transaccion.IntTipoCosteo,
						transaccion.IntIncrementaSerie,
						transaccion.IntTrEnsamble,
						transaccion.StrBodegaDef,
						transaccion.StrBodegaDDef,
						transaccion.StrCCostoDef,
						transaccion.StrSubCCostoDef,
						transaccion.StrSucursalesDef,
						transaccion.IntCambiaVrUnitario,
						transaccion.IntRegrabaDoc,

						//PEDIDOS
						transaccion.IntTransaccionPedido,
						transaccion.IntTipoComprobante,
						transaccion.IntTransaccionGenDocumento,

						//DIAN
						transaccion.StrNumResolucion,
						transaccion.StrPrefijo,
						transaccion.DatFechaIniResol,
						transaccion.DatFechaResol,
						transaccion.DatFechaAprob,
						transaccion.IntDocI,
						transaccion.IntDocF,
						transaccion.StrClaveTecnicaDIAN,
						transaccion.IntControlRangos,
						transaccion.IntManejaAnexos,
						transaccion.IntAgrupaDetalle,
						transaccion.IntEmailDependencia,
						transaccion.IntAvisoRango,
						transaccion.IntAvisoRangoDias,
						transaccion.IntMandatario,
						transaccion.StrResolucion,
						transaccion.IntEstadoFacturaE,
						transaccion.IntDocRefDian,
						transaccion.InDespatchReference,
						transaccion.IntReceiptDocument,
						transaccion.IntAdditionalReference,
						transaccion.IntFechaAdditionalReference,
						transaccion.StrIdSetDian,
						transaccion.IntFormatoFactura,

						//PARAMETROS
						transaccion.StrTipoTerceroRef,
						transaccion.StrMonedaDocAux,
						transaccion.IntAplicaValParametro1,
						transaccion.IntAplicaValParametro2,
						transaccion.IntAplicaValParametro3,
						transaccion.IntAplicaValParametro4,
						transaccion.IntManReferencia1,
						transaccion.StrTextoReferencia1,
						transaccion.IntAlfaRef1,

						//PAGOS
						transaccion.StrConceptoPago,
						transaccion.StrTipoCarteraDiferencia,
						transaccion.IntTipoReciboAux,

						//IMPUESTOS

						TblRetRegimen = transaccion.TblRetRegimen.Select(regimen => new
						{
							//IdSeguridad = string.Concat(regimen.IntEmpresa, regimen.IntTransaccion, regimen.IntTerceroReg, regimen.IntTerceroResp05, regimen.IntTerceroResp07, regimen.IntTerceroResp09, regimen.IntTerceroGranC, regimen.IntTerceroAutoR),
							regimen.IdSeguridad,
							regimen.IntEmpresa,
							regimen.IntTransaccion,
							regimen.IntTerceroReg,
							regimen.IntTerceroResp05,
							regimen.IntTerceroResp07,
							regimen.IntTerceroResp09,
							regimen.IntTerceroGranC,
							regimen.IntTerceroAutoR,
							regimen.IntIva,
							IntRetIva = regimen.IntRetIva,
							regimen.BolRetFuente,
							regimen.BolRetCree,
							IntRetIvaSubTotal = regimen.IntRetIvaSubTotal,
							regimen.IntRetIca,
							regimen.IntRestaRetFte,
							regimen.IntRestaRetIva,
							regimen.IntRestaRetIca,
							regimen.IntPersonaReg,
						}),
						//DEFECTO
						transaccion.StrConceptoDocAdicionalDef,
						//
						transaccion.IntBaseReteFteXTercero,
						transaccion.IntBaseReteIvaXTercero,
						transaccion.IntBaseReteCreeAIU,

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

		// GET: api/TransaccionesApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/Transacciones/ConsultarConfiguracion")]
		public HttpResponseMessage ConsultarConfiguracion(string codigo_transaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);

				if (transaccion == null)
					throw new ApplicationException(string.Format(RecursoMensajes.ObjectNotExistError, "la transacción", codigo_transaccion));
				else if (transaccion.IntEstado != 1)
					throw new ApplicationException(string.Format("La transacción {0} no se encuentra activa.", codigo_transaccion));

				//Se obtiene el consecutivo de esta transaccion para no tener que consultarlo cuando se va empezar hacer el documento
				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				int consecutivo = _documento.ConsultarDocumentoConsecutivo(codigo_transaccion);

				HGICtrlGeneral.Configuracion.Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
				TblCalendarioAdm calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
				bool dias_siniva = _calendario.ConsultarDiasSinIvas(Cl_Fecha.GetFecha().Date);
				if (transaccion.IntTipoDocumentoElectronico != TipoDocumentoElectronico.Factura.GetHashCode() && dias_siniva == true)
				{
					dias_siniva = false;
				}
				var resultado = new
				{
					//habilita la opcion en el encabezado para ingresar el codigo de la transaccion a usar - debe ser asi por defecto
					codigo_transaccion = true,
					//retorna el ultimo consecutivo de la transaccion selecciona y permite mostrarlo en el formulario
					ultimo_consecutivo = consecutivo,
					maneja_consecutivo = (transaccion.IntManConsecutivo == 1) ? true : false,
					//habilita la opcion en el encabezado para ingresar o consultar el tercero a usar - debe ser asi por defecto
					codigo_tercero = true,
					//depende del resultado indica si el DocRef del encabezado esta permitido para ingresar informacion solo numerica
					documento_referencia = (transaccion.IntDctoRef == 1) ? true : false,

					//habilita el campo referencia1 en el encabezado y permite el ingreso de información numerica o alfanumerica según el campo IntAlfaRef1
					encabezado_referencia1_maneja = (transaccion.IntManReferencia1 == 1) ? true : false,
					//indica si el campo referencia1 permite valores numericos o alfanumericos
					encabezado_referencia1_alfa = (transaccion.IntAlfaRef1 == 1) ? true : false,
					//titulo del campo referencia1 en el encabezado
					encabezado_referencia1_texto = transaccion.StrTextoReferencia1,

					//Si es una Nota habilita el campo para que ingrese la transaccion donde se hizo la Factura.
					codigo_transaccion_aux = (transaccion.IntTipoDocumentoElectronico > 1 && transaccion.IntTipoDocumentoElectronico < 4) ? true : false,
					//Permite ingresar la fecha del documento en el encabezado - por defecto siempre debe mostrar la fecha actual
					fecha_doc = true,
					//Permite ingresar la fecha de vencimiento del documento en el encabezado - por defecto siempre debe mostrar la fecha actual
					fecha_vence = true,
					//Permite ingresar los dias de plazo y al digitar un valor mayor a cero afecta el valor de la fecha_vence - por defecto debe ser 0
					plazo_doc = true,
					//Permite ingresar un porcentaje del descuento en el encabezado que afecta cada linea del detalle - por defecto es 0
					descuento = (transaccion.IntDescuento == 1) ? true : false,
					//Maneja Moneda en el documento
					maneja_moneda = (transaccion.IntManMoneda == 1) ? true : false,
					//Permite ingresar en el encabezado el tipo de documento referencia que esta generando, no afecta la funcionalidad del documento - es para FE
					concepto_adicional = (transaccion.IntConceptoDocAdicional == 1) ? true : false,
					//Permite habilitar 4 Fechas en el encabezado se usan para FE - por defecto las 4 fechas deben mostrar la fecha actual
					fechas_adicional = (transaccion.IntFechas == 1 || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.ContingenciaFactura.GetHashCode()) ? true : false,
					//Notas DIAN
					notas_dian = (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode()) ? true : false,
					//Habilia las formas de pago
					formas_pago = (transaccion.IntForPagoDIAN == 1) ? true : false,
					//Retorna el tipo de documento electronico
					tipo_documento = transaccion.IntTipoDocumentoElectronico,
					//habilita la columna en el detalle del Valor unitario para mostrar el precio del producto - Por defecto Lista Precio1
					det_mostrar_valunit = true,
					//Permite cambiar el precio del producto en el detalle - Por defecto Lista Precio1
					det_capturar_valunit = true,
					//Permite mostrar el valor descuento generado en el detalle segun el porcentaje ingresado en el encabezado - por defecto 0
					det_mostrar_valordesc = (transaccion.IntDescuento == 1) ? true : false,
					//Permite mostrar el porcentaje de descuento en el detalle segun el porcentaje ingresado en el encabezado - por defecto 0
					det_mostrar_pordesc = (transaccion.IntDescuento == 1) ? true : false,
					//Permite ingresar un valor de descuento en el detalle que afecta los demas calculos de la linea - por defecto 0
					det_capturar_valordesc = (transaccion.IntCapturaDescuento == 1) ? true : false,
					//Permite ingresar un porcentaje de descuento en el detalle que afecta los demas calculos de la linea - por defecto 0
					det_capturar_pordesc = (transaccion.IntCapPorDescuento == 1) ? true : false,
					det_mostrar_vrimpuesto1 = (transaccion.IntManImpuesto1 == 1) ? true : false,
					det_mostrar_producto_gratis = (transaccion.IntGratis == 1) ? true : false,
					det_capturar_valor_unitario = true,
					det_cantidad_minima = transaccion.IntCantidadMinima,
					//Defecto
					defecto_doc_adicional = transaccion.StrConceptoDocAdicionalDef,
					//Permite indicar que productos son cubiertos y se habilita siempre y cuando sea el dia que esta en tabla
					det_producto_cubierto = dias_siniva,
					fecha_inicial_periodo = calendario.DatFechaInicial,
					fecha_final_periodo = calendario.DatFechaFinal,
					observaciones = transaccion.StrObservaciones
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

	}
}