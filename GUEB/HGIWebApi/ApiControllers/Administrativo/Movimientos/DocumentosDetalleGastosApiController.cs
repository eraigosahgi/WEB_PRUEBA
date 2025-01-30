using FworkHgi;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral.HGIErp_Funciones;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WebApi.Jwt.Filters;

namespace HGIWebApi.ApiControllers.Administrativo.Movimientos
{
	public class DocumentosDetalleGastosApiController : ApiController
	{

		private string CodigoOpcion = CodigosPermisos.Documentos;


		[JwtAuthentication]
		[HttpPost]
		[Route("api/DocumentosDetalleGastos/InsertarPedidoDetalle")]
		public HttpResponseMessage InsertarPedidoDetalle(TblDetalleDocumentosGastos Tabla_Documentos_Detalle_Gastos)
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

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos(auth);

				//Guardamos registro
				Tabla_Documentos_Detalle_Gastos.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
				TblDetalleDocumentosGastos detalle = _detalle.Insertar(Tabla_Documentos_Detalle_Gastos);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				//Proceso que hace ERP
				_documento.TotalesDocumento(ref documento);

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				var resultado = Convertir(documento, habilitar_documento, auth);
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
		[Route("api/DocumentosDetalleGastos/Insertar")]
		public HttpResponseMessage Insertar(TblDetalleDocumentosGastos Tabla_Documentos_Detalle_Gastos)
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

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos(auth);

				//Guardamos registro
				Tabla_Documentos_Detalle_Gastos.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;
				TblDetalleDocumentosGastos detalle = _detalle.Insertar(Tabla_Documentos_Detalle_Gastos);

				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				var resultado = ConvertirCausacion(documento, "", auth, habilitar_documento);
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpPut]
		[Route("api/DocumentosDetalleGastos/Actualizar")]
		public HttpResponseMessage Actualizar(TblDetalleDocumentosGastos Tabla_Documentos_Detalle_Gastos)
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

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos(auth);

				//Guardamos registro
				Tabla_Documentos_Detalle_Gastos.IntEmpresa = auth.App_Parametros.UsuarioCodigoEmpresa;


				_detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos(auth);
				TblDocumentos documento = _detalle.ActualizarDocumentoDet(Tabla_Documentos_Detalle_Gastos);

				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				Ctrl_Documentos _documento = new Ctrl_Documentos(auth);
				//Consultamos nuevamente el documento despues de calcular los valores
				documento = _documento.ConsultarPorCodigo(Tabla_Documentos_Detalle_Gastos.IntTransaccion, Tabla_Documentos_Detalle_Gastos.IntDocumento);


				var resultado = ConvertirCausacion(documento, "", auth, habilitar_documento);
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}


		[JwtAuthentication]
		[HttpDelete]
		[Route("api/DocumentosDetalleGastos/Eliminar")]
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

				HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos _detalle = new HGICtrlAdministrativo.Movimientos.Ctrl_DocumentosDetalleGastos(auth);
				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);

				//Guardamos registro				
				TblDetalleDocumentosGastos detalle = _detalle.ConsultarPorCodigo(IdSeguridad);

				TblDocumentos documento = _documento.ConsultarPorCodigo(detalle.IntTransaccion, detalle.IntDocumento);

				if (_documento.Validaciones_documento(documento, documento.IntTransaccion, 2, 2) == true)
				{
					_detalle.Eliminar(detalle);

					try
					{
						//HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
						//ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
						//obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                        //FworkHgi.Cl_FuncionesBD.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", documento.IntTotalesManual, documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null, ref obj_variables_globales);

						decimal valor1 = 0;
						decimal valor2 = 0;

                        Ctrl_Documentos _ctrl_doc = new Ctrl_Documentos(auth);
                        _ctrl_doc.TotalizaDocumentoGastos(documento.IntTransaccion, documento.IntDocumento, documento.StrTercero, documento.StrClase, documento.IntDocRef, documento.DatFecha, documento.DatVencimiento, documento.StrObservaciones, "0", Convert.ToByte(documento.IntTotalesManual), documento.StrSucursal, documento.StrCCosto, documento.StrSubCCosto, ref valor1, ref valor2, null);

                    }
                    catch (Exception)
					{

					}

				}



				//Esto debe ser una función que valide ciertas cosas y debe estar en un controlador.				
				//Por ahora solo vamos a validar el mes, sin importar el año para hacer lo necesario del lado del cliente.
				var habilitar_documento = (documento.DatFecha.Month != auth.App_Parametros.UsuarioPeriodo) ? false : true;

				var resultado = ConvertirCausacion(documento, "", auth, habilitar_documento);
				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, resultado);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}



		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosDetalleGastos/BaseCuenta")]
		public HttpResponseMessage BaseCuenta(string cuenta, decimal valor)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				Ctrl_ProcesosAdmin _controlador = new Ctrl_ProcesosAdmin(auth);


				decimal result = 0;
				try
				{
                    //HGIErp.Ctrl_Administrativo proceso_admin = new HGIErp.Ctrl_Administrativo();
                    //ObjVariablesGlobales obj_variables_globales = new ObjVariablesGlobales();
                    //obj_variables_globales = proceso_admin.EstablecerConexion(auth.App_Codigo, auth.Empresa_Identificacion, auth.App_Parametros.UsuarioCodigoEmpresa, auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo, auth.App_Usuario, auth.BD_Servidor, auth.BD_Nombre, auth.BD_Usuario, auth.BD_Clave, "1");

                    //result = FworkHgi.Cl_FuncionesBD.BaseCuenta(cuenta, valor, ref obj_variables_globales);

                    Cl_FuncionesBDErp _ctrl_funcionesBDErp = new Cl_FuncionesBDErp(auth);
                    result = _ctrl_funcionesBDErp.BaseCuenta(cuenta, valor);

                }
				catch (Exception)
				{
					//Validar Error					
				}

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}


		#region Pedidos


		[JwtAuthentication]
		[HttpGet]
		[Route("api/DocumentosDetalleGastos/CargarPedido")]
		public HttpResponseMessage CargarPedido(string transaccion_pedido, string pedido, string key_code, string transaccion, int documento, string tercero, string bodega)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(CodigoOpcion, false, Crud.Consultar, User);

				HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin _controlador = new HGICtrlAdministrativo.Movimientos.Ctrl_ProcesosAdmin(auth);

				//Se deben validar estas variables
				short transaccion_tipo_pedido = 1;
				bool transaccion_facturaE = true;

				//Cargamos el pedido usando las librerias del ERP
				var result_pedido = _controlador.CargarPedido_Compartido(transaccion_pedido, Convert.ToInt32(pedido), key_code, transaccion_tipo_pedido, transaccion, documento.ToString(), tercero, transaccion_facturaE, bodega);

				//Consultamos el documento
				HGICtrlAdministrativo.Movimientos.Ctrl_Documentos _documento = new HGICtrlAdministrativo.Movimientos.Ctrl_Documentos(auth);
				TblDocumentos tdocumento = _documento.ConsultarPorCodigo(transaccion, documento);

				//Proceso que hace ERP
				_documento.RecalcularValores(tdocumento);

				//Respuesta exitosa
				return Request.CreateResponse(HttpStatusCode.OK, "Pedido Cargado");
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
		#endregion


		private static object Convertir(TblDocumentos documento, bool habilitar_documento, ModeloAutenticacion auth)
		{


			var habilitar_btndian = true;

			object resultado = new
			{
				habilitar_documento,
				habilitar_btndian,
				documento.IntTransaccion,
				documento.IntDocumento,
				documento.StrTercero,
				documento.DatFecha,
				documento.IntTranAux,
				documento.IntDocRef,
				documento.DatVencimiento,
				documento.StrPlazo,
				documento.StrFormaDePagoDian,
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
				documento.StrObservaciones,
				documento.StrMoneda,
				documento.IntConceptoNotasDian,
				documento.StrConceptoDocAdicional,
				documento.DatFecha1,
				documento.DatFecha2,
				documento.DatFecha3,
				documento.DatFecha4,
				documento.IntBodega,
				documento.IntBodegaDes,
				documento.IntPedido,
				documento.IntCartera,
				documento.StrSucursal,
				documento.StrCCosto,
				documento.StrSubCCosto,
				documento.IntTotalesManual,
				documento.StrDVendedor,
				detalles = documento.TblDetalleDocumentosGastos.Select(det => new
				{
					det.IntTransaccion,
					det.IntDocumento,
					det.IntRegistro,
					det.IntBase,
					det.IntBase2,
					det.IntEmpresa,
					det.IntNaturaleza,
					det.IntTIva,
					det.IntTRet,
					det.IntVrRIva,
					det.IntTRIva,
					det.IntValor,
					det.IntVrIva,
					det.IntVrRet,
					det.StrActivo,
					det.StrCcosto,
					det.IdSeguridad,
					det.StrCuentaNIIF,
					det.StrCuentaPCGA,
					det.StrDetalle,
					det.StrReferencia,
					det.StrSubCcosto,
					det.StrSucursal,
					det.StrTercero,
					det.StrTercero2
				}).OrderBy(d => d.IntRegistro),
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


		/// <summary>
		/// Convertir la respuesta de una causacion
		/// </summary>
		/// <param name="documento"></param>
		/// <param name="msg_excep"></param>
		/// <param name="auth"></param>
		/// <param name="habilitar_documento"></param>
		/// <returns></returns>
		private static object ConvertirCausacion(TblDocumentos documento, string msg_excep, ModeloAutenticacion auth, bool habilitar_documento = true)
		{

			if (documento == null)
			{
				throw new ApplicationException("No se encontro documento");
			}

			HGICtrlGeneral.Configuracion.Ctrl_Transacciones _tran = new HGICtrlGeneral.Configuracion.Ctrl_Transacciones(auth);
			TblTransacciones transaccion = _tran.Consultar(documento.IntTransaccion);


			object resultado = new
			{
				habilitar_documento = habilitar_documento,
				mensaje_contable = msg_excep,
				documento.IntTransaccion,
				documento.IntDocumento,
				documento.StrTercero,
				documento.DatFecha,
				documento.IntTranAux,
				documento.IntDocRef,
				documento.DatVencimiento,
				documento.StrPlazo,
				documento.StrFormaDePagoDian,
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
				documento.StrMoneda,
				documento.IntConceptoNotasDian,
				documento.StrConceptoDocAdicional,
				documento.StrObservaciones,
				documento.DatFecha1,
				documento.DatFecha2,
				documento.DatFecha3,
				documento.DatFecha4,
				documento.StrReferencia1,
				documento.IntBodega,
				documento.IntBodegaDes,
				documento.IntPedido,
				documento.IntCartera,
				documento.StrSucursal,
				documento.StrCCosto,
				documento.StrSubCCosto,
				documento.IntTotalesManual,
				documento.StrDVendedor,
				documento.StrClase,
				documento.IntOtrosCobros,
				detalles = documento.TblDetalleDocumentosGastos.Select(det => new
				{
					det.IntTransaccion,
					det.IntDocumento,
					det.IntRegistro,
					det.IntBase,
					det.IntBase2,
					det.IntEmpresa,
					det.IntNaturaleza,
					det.IntTIva,
					det.IntTRet,
					det.IntTRIva,
					det.IntValor,
					det.IntVrRIva,
					det.IntVrIva,
					det.IntVrRet,
					det.StrActivo,
					det.StrCcosto,
					det.IdSeguridad,
					det.StrCuentaNIIF,
					det.StrCuentaPCGA,
					det.StrDetalle,
					det.StrReferencia,
					det.StrSubCcosto,
					det.StrSucursal,
					det.StrTercero,
					det.StrTercero2
				}).OrderBy(d => d.IntRegistro),
				Permiso = new
				{
					auth.App_Opcion_Usuario.Ingresar,
					auth.App_Opcion_Usuario.Editar,
					auth.App_Opcion_Usuario.Eliminar,
					auth.App_Opcion_Usuario.Imprimir,
					auth.App_Opcion_Usuario.Gestion,
				}
			};

			return resultado;
		}

	}
}
