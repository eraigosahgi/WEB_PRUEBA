using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.Configuracion;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocPagosApiController : ApiController
	{
		private string CodigoOpcion = CodigosPermisos.DocumentosPagos;

		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultaGeneral")]
		public HttpResponseMessage ConsultaGeneral(string codigo_transaccion, DateTime fecha_inicial, DateTime fecha_final, string numero_documento, string tercero)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

				List<TblDocPagos> documentos = _documento.ConsultarGeneral(codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero);

				object resultado;
				//Resultado de validación con permisos
				resultado = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					Datos = documentos.Select(d => new
					{
						d.IdSeguridad,
						IntTransaccion = string.Format("{0}-{1}", d.IntTipoRecibo, d.TblTransacciones.StrDescripcion),
						StrTransaccion = d.IntTipoRecibo,
						d.IntRecibo,
						d.DatFecha,
						d.StrTercero,
						Nombre_Tercero = (d.TblTerceros != null) ? d.TblTerceros.StrNombre : "",
						d.IntPago,
						IntBanco = d.TblDetallePagos.Sum(x => x.IntPago),
						d.IntDiferencia

					})
				};
				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}


		}

		// GET: api/DocumentosApi
		//[JwtAuthentication]
		//[HttpGet]
		//[Route("api/DocPagos/ConsultarPorDocumento")]
		//public HttpResponseMessage ConsultarPorDocumento(Guid id_seguridad)
		//{
		//	try
		//	{
		//		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

		//		Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

		//		TblDocPagos documento = _documento.ConsultarPorCodigo(id_seguridad);

		//		if (documento == null)
		//			throw new ApplicationException("Documento no encontrado");

		//		//Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
		//		//**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
		//		//Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
		//		var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;


		//		var resultado = Convertir(documento, string.Empty, auth, habilitar_documento);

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

		// GET: api/DocumentosApi
		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocPagos/ConsultarPorDocumento")]
		public HttpResponseMessage ConsultarPorDocumento(string codigo_transaccion, int codigo_documento)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

				TblDocPagos documento = _documento.ConsultarPorCodigo(codigo_transaccion, codigo_documento);

				if (documento == null)
					throw new ApplicationException("Documento no encontrado");

				//Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.
				//**  si el documento esta fuera del periodo, enviado a la DIAN, Impreso, entre otros
				//Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				var resultado = Convertir(documento, string.Empty, auth, habilitar_documento);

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
		[Route("api/DocPagos/ConsultarPagoConsecutivo")]
		public HttpResponseMessage ConsultarPagoConsecutivo(string codigo_transaccion)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

				Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

				int consecutivo = _documento.ConsultarPagoConsecutivo(codigo_transaccion);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, consecutivo);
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
		[Route("api/DocPagos/Insertar")]
		public HttpResponseMessage Insertar(TblDocPagos documento)
		{

			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Insertar, User);

				Ctrl_DocPagos _documento = new Ctrl_DocPagos(auth);

				Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(auth);

				documento.IdSeguridad = Guid.NewGuid();
				documento.IntRecibo = _documento.ConsultarPagoConsecutivo(documento.IntTipoRecibo) + 1;
				bool Guardo = _ProcesosAdmin.GuardarPago(documento);

				if (!Guardo)
				{
				}

				TblDocPagos documento_consulta = _documento.ConsultarPorCodigo(documento.IntTipoRecibo, documento.IntRecibo);

				if (documento_consulta == null)
					throw new ApplicationException("Documento no encontrado");

				var resultado = Convertir(documento_consulta, "", auth, true);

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


		//[JwtAuthentication]
		//[HttpPut]
		//[Route("api/Documentos/Actualizar")]
		//public HttpResponseMessage Actualizar(TblDocumentos TblDocumentos)
		//{

		//	try
		//	{
		//		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Actualizar, User);

		//		HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

		//		//Guardamos registro
		//		TblDocumentos documento = _documento.Actualizar(TblDocumentos);

		//		HGICtrlGeneral.Ctrl_Empresas _empresa = new HGICtrlGeneral.Ctrl_Empresas(auth);
		//		TblEmpresas empresa = _empresa.Consultar(auth.App_Parametros.UsuarioCodigoEmpresa);
		//		//HGICtrlGeneral.Cl_VariablesGlobales.InterfazEnlinea

		//		//guarda el mensaje de excepcion si genera la contabilidad
		//		string msg_excep = string.Empty;

		//		//Proceso de Contabilizacion en Linea
		//		if (empresa.IntInterfazLinea == 1)
		//		{
		//			try
		//			{
		//				FworkHgi.Cl_Contabilizacion.ProcesoHappgi_web(documento.IntDocumento, documento.IntTransaccion, auth, ref msg_excep);
		//			}
		//			catch (Exception e)
		//			{
		//				msg_excep = e.Message;
		//			}
		//		}


		//		var resultado = Convertir(documento, msg_excep, auth, true);
		//		//Respuesta correcta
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


		//[JwtAuthentication]
		//[HttpDelete]
		//[Route("api/Documentos/Eliminar")]
		//public HttpResponseMessage Eliminar(Guid doc_idSeguridad)
		//{

		//	try
		//	{
		//		ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, true, Crud.Consultar, User);

		//		HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

		//		TblDocumentos documento = _documento.ConsultarPorCodigo(doc_idSeguridad);

		//		string mensaje = "";

		//		_documento.Eliminar(documento, out mensaje);

		//		return Request.CreateResponse(HttpStatusCode.OK, mensaje);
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




		/// <summary>
		/// Convertir la respuesta de documentos
		/// </summary>
		/// <param name="documento"></param>
		/// <param name="msg_excep"></param>
		/// <param name="auth"></param>
		/// <returns></returns>
		public static object Convertir(TblDocPagos documento, string msg_excep, ModeloAutenticacion auth, bool habilitar_documento)
		{

			if (documento == null)
			{
				throw new ApplicationException("No se encontro documento");
			}
			Ctrl_Transacciones _Transacciones = new Ctrl_Transacciones(auth);
			TblTransacciones transaccion = _Transacciones.Consultar(documento.IntTipoRecibo);
			Ctrl_ProcesosAdmin _ProcesosAdmin = new Ctrl_ProcesosAdmin(auth);

			string cart = _ProcesosAdmin.ObtenerCarteraPago(transaccion, documento.StrTercero);

			var datos = JsonConvert.DeserializeObject(cart);

			object resultado = new
			{
				habilitar_documento = habilitar_documento,
				mensaje_contable = msg_excep,
				documento.IntTipoRecibo,
				documento.IntRecibo,
				documento.StrTercero,
				documento.DatFecha,
				documento.DatFechaPago,
				documento.IdSeguridad,
				documento.StrMoneda,
				documento.StrObservaciones,
				IntPago = documento.TblDetallePagos.Where(x => x.IntNaturaleza == 2).Sum(x => x.IntPago),
				IntBanco = documento.TblForPagos.Sum(x => x.IntValor),
				IntDiferencia = (documento.TblForPagos.Sum(x => x.IntValor)) - (documento.TblDetallePagos.Where(x => x.IntNaturaleza == 2).Sum(x => x.IntPago)),
				detalles = documento.TblDetallePagos.Select(det => new
				{
					Tr = det.IntTransaccion,
					Doc = det.IntDocumento,
					det.IdSeguridad,
					Tipo = det.StrTipoCartera,
					Grupo = det.StrGrupo,
					Cpto = det.StrConcepto,
					det.StrCuentaNIIF,
					det.StrCuentaPCGA,
					N = det.IntNaturaleza,
					Tercero = det.StrTercero,
					DocRef = det.IntDocRef,
					Valor = det.IntPago,
					Base = det.IntBase,
					Base2 = det.IntBase2,
					Detalle = det.StrDetalle
				}),
				banco = documento.TblForPagos.Select(banco => new
				{
					FPago = banco.IntForPago,
					Banco = banco.StrBanco,
					DocRef = banco.StrDocumento,
					Valor = banco.IntValor,
					N = banco.IntNaturaleza
				}),
				cartera = datos,
				Permiso = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
				}
			};

			return resultado;
		}




	}
}
