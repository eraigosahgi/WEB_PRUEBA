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