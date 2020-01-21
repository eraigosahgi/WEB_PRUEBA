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
						Codigo = d.IntIdTransaccion.ToUpper(),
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
		[Route("api/Transacciones/ConsultarPorCodigo")]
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

				var resultado = new
				{
					codigo_transaccion = true,
					ultimo_consecutivo = consecutivo,
					codigo_tercero = true,
					documento_referencia = (transaccion.IntDctoRef == 1) ? true : false,
					fecha_doc = true,
					fecha_vence = true,
					plazo_doc = true,
					descuento = (transaccion.IntDescuento == 1) ? true : false,
					concepto_adicional = (transaccion.IntConceptoDocAdicional == 1) ? true : false,
					fechas_adicional = (transaccion.IntFechas == 1) ? true : false,
					det_mostrar_valunit = true,
					det_capturar_valunit = true,
					det_mostrar_valordesc = (transaccion.IntDescuento == 1) ? true : false,
					det_mostrar_pordesc = (transaccion.IntDescuento == 1) ? true : false,
					det_capturar_valordesc = (transaccion.IntCapturaDescuento == 1) ? true : false,
					det_capturar_pordesc = (transaccion.IntCapPorDescuento == 1) ? true : false,
					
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