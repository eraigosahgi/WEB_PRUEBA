using HGICtrlAdministrativo;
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
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers
{
	public class TransaccionesApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Transacciones;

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
					resultado = transacciones.Select(d => new
					{
						d.IntIdTransaccion,
						d.StrDescripcion,
						d.IntPuntoVenta,
						d.IntManConsecutivo,
						d.IntEstado,
						d.IntVisible,
						d.IntTipoDocumentoElectronico,
						d.IntFormatoFactura,
						d.IntManDocRefD,
						d.IntIva,
						d.IntFactura,
						d.IntIvaIncluido,
						d.IntDecimalesCartera,
						d.IntDecimalesDet,
						d.IntDecimalesTotales,
						d.IntCapPorDescuento,
						d.IntCapturaDescuento,
						d.IntDescuento,
						d.StrNumResolucion,
						d.StrPrefijo,
						d.DatFechaAprob,
						d.DatFechaIniResol,
						d.DatFechaResol,
						d.IntInicial,
						d.IntFinal,
						d.StrClaveTecnicaDIAN,
						d.IntAvisoRango,
						d.IntAvisoRangoDias,
						d.IntControlRangos,
						d.IntFacturaE,
						d.StrResolucion,
						d.IntDocRefDian,
						d.IntAdditionalReference,
						d.IntConceptoDocAdicional,
						fecha_inicial_periodo = calendario.DatFechaInicial,
						fecha_final_periodo = calendario.DatFechaFinal,
						Permiso = new
						{
							auth.App_Opcion_Usuario.Ingresar,
							auth.App_Opcion_Usuario.Editar,
							auth.App_Opcion_Usuario.Eliminar,
						}
					});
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
					transaccion.IntIdTransaccion,
					transaccion.StrDescripcion,
					transaccion.IntPuntoVenta,
					transaccion.IntManConsecutivo,
					transaccion.IntEstado,
					transaccion.IntVisible,
					transaccion.IntTipoDocumentoElectronico,
					transaccion.IntFormatoFactura,
					transaccion.IntManDocRefD,
					transaccion.IntIva,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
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

				Ctrl_Calendario _calendario = new Ctrl_Calendario(auth);
				TblCalendarioAdm calendario = _calendario.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);
				var resultado = new
				{
					//habilita la opcion en el encabezado para ingresar el codigo de la transaccion a usar - debe ser asi por defecto
					codigo_transaccion = true,
					//retorna el ultimo consecutivo de la transaccion selecciona y permite mostrarlo en el formulario
					ultimo_consecutivo = consecutivo,
					//habilita la opcion en el encabezado para ingresar o consultar el tercero a usar - debe ser asi por defecto
					codigo_tercero = true,
					//depende del resultado indica si el DocRef del encabezado esta permitido para ingresar informacion solo numerica
					documento_referencia = (transaccion.IntDctoRef == 1) ? true : false,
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
					//Permite ingresar en el encabezado el tipo de documento referencia que esta generando, no afecta la funcionalidad del documento - es para FE
					concepto_adicional = (transaccion.IntConceptoDocAdicional == 1) ? true : false,
					//Permite habilitar 4 Fechas en el encabezado se usan para FE - por defecto las 4 fechas deben mostrar la fecha actual
					fechas_adicional = (transaccion.IntFechas == 1) ? true : false,
					//Notas DIAN
					notas_dian = (transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaCredito.GetHashCode() || transaccion.IntTipoDocumentoElectronico == TipoDocumentoElectronico.NotaDebito.GetHashCode()) ? true : false,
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
					fecha_inicial_periodo = calendario.DatFechaInicial,
					fecha_final_periodo = calendario.DatFechaFinal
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
		[Route("api/Transacciones/Insertar")]
		public HttpResponseMessage Insertar(TblTransacciones TblTransaccion)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				//Guardamos registro
				TblTransacciones transaccion = _transaccion.Insertar(TblTransaccion);

				//Generamos respuesta de la petición
				var resultado = new
				{
					transaccion.IntIdTransaccion,
					transaccion.StrDescripcion,
					transaccion.IntPuntoVenta,
					transaccion.IntManConsecutivo,
					transaccion.IntEstado,
					transaccion.IntVisible,
					transaccion.IntTipoDocumentoElectronico,
					transaccion.IntFormatoFactura,
					transaccion.IntManDocRefD,
					transaccion.IntIva,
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
		[Route("api/Transacciones/Eliminar")]
		public HttpResponseMessage Eliminar(string codigo_transaccion)
		{
			try
			{

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				HGICtrlGeneral.Configuracion.Ctrl_Transacciones _transaccion = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);

				TblTransacciones transaccion = _transaccion.Consultar(codigo_transaccion);

				transaccion = _transaccion.Eliminar(transaccion);

				var resultado = new
				{
					transaccion.IntIdTransaccion,
					transaccion.StrDescripcion,
					transaccion.IntPuntoVenta,
					transaccion.IntManConsecutivo,
					transaccion.IntEstado,
					transaccion.IntVisible,
					transaccion.IntTipoDocumentoElectronico,
					transaccion.IntFormatoFactura,
					transaccion.IntManDocRefD,
					transaccion.IntIva,
					Permiso = new
					{
						auth.App_Opcion_Usuario.Ingresar,
						auth.App_Opcion_Usuario.Editar,
						auth.App_Opcion_Usuario.Eliminar,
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