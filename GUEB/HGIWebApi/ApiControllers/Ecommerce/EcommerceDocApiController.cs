using HGICtrlAdministrativo;
using HGICtrlAdministrativo.Ecommerce;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.PagosElectronicos;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.Modelo;
using HGIWebApi.Controllers.Autenticacion;
using HGIWebApi.Objects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using WebApi.Jwt;
using WebApi.Jwt.Filters;
using static HGICtrlAdministrativo.Ecommerce.Ctrl_EcommerceDoc;
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

namespace HGIWebApi.ApiControllers
{
	public class EcommerceDocApiController : ApiController
	{
		#region Consultar

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceDoc/Obtener")]
		public HttpResponseMessage Obtener(Guid IdSeguridad)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Consultar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				TblEcommerceDoc datos = ctrl_ecommerce_doc.Consultar(IdSeguridad);

				Ctrl_Documentos ctrl_documentos = new Ctrl_Documentos(auth);
				TblDocumentos datos_documento = null;

				if (datos != null && datos.GuidDocumento.HasValue)
					datos_documento = ctrl_documentos.ConsultarPorCodigo(datos.GuidDocumento.Value);

				var response = new
				{
					datos.DatFecha,
					datos.DatFechaDocumento,
					datos.Guid,
					datos.GuidComprador,
					datos.GuidDocumento,
					datos.IntDocumento,
					datos.IntEmpresa,
					datos.IntEstadoPagoE,
					datos.IntTransaccion,
					datos.StrDataCarroCompras,
					datos.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
					ValorCompra = ctrl_ecommerce_doc.ObtenerTotalPedido(datos.StrDataCarroCompras),
					DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
					datos.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
					DatosDocumento = (datos_documento == null) ? null : new
					{
						datos_documento.IntSubtotal,
						datos_documento.IntIva,
						datos_documento.IntTotal,
						datos_documento.IntNeto
					},
					datos.IntTipoEntrega,
				};

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceDoc/ObtenerDocumentoComprador")]
		public HttpResponseMessage ObtenerDocumentoComprador(Guid id_comprador, short estado)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				var resultado = _ecommerceDoc.ConsultarDocumentoComprador(id_comprador, estado);

				var result = resultado.Select(datos => new
				{
					datos.DatFecha,
					datos.DatFechaDocumento,
					datos.Guid,
					datos.GuidComprador,
					datos.GuidDocumento,
					datos.IntDocumento,
					datos.IntEmpresa,
					datos.IntEstadoPagoE,
					datos.IntTransaccion,
					datos.StrDataCarroCompras,
					datos.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
					ValorCompra = _ecommerceDoc.ObtenerTotalPedido(datos.StrDataCarroCompras),
					DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
					datos.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
					datos.IntTipoEntrega,
				}).OrderByDescending(x => x.DatFecha);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceDoc/ObtenerDetallePedido")]
		public HttpResponseMessage ObtenerDetallePedido(Guid id_pedido)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				DetallePedidoEcommerce result = _ecommerceDoc.ObtenerDetallePedido(id_pedido);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpGet]
		[Route("api/EcommerceDoc/ConsultarConEntrega")]
		public HttpResponseMessage ConsultarConEntrega(DateTime fecha_inicial, DateTime fecha_final, string tipo_entrega, string estado_compra, string numero_documento, string id_comprador, bool contiene_entrega)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Consultar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				List<TblEcommerceDoc> datos = ctrl_ecommerce_doc.ConsultarConEntrega(fecha_inicial, fecha_final, tipo_entrega, estado_compra, numero_documento, id_comprador, contiene_entrega);

				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(auth);
				Ctrl_Transportadoras ctrl_transportadoras = new Ctrl_Transportadoras(auth);

				var response = datos.Select(item => new
				{
					item.DatFecha,
					item.DatFechaDocumento,
					item.Guid,
					item.GuidComprador,
					item.GuidDocumento,
					item.IntDocumento,
					item.IntEmpresa,
					item.IntEstadoPagoE,
					item.IntTransaccion,
					item.StrDataCarroCompras,
					item.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(item.StrObservaciones)) ? item.StrObservaciones : "N/A",
					ValorCompra = ctrl_ecommerce_doc.ObtenerTotalPedido(item.StrDataCarroCompras),
					item.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(item.IntEstadoPedido)),
					item.IntTipoEntrega,
					DesTipoEntrega = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TiposEntrega>(item.IntTipoEntrega)),
					DatosPago = (!string.IsNullOrWhiteSpace(item.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(item.StrDataPagoE) : null,
					DatosComprador = (!string.IsNullOrWhiteSpace(item.StrDataComprador)) ? JsonConvert.DeserializeObject<TblEcommerceComprador>(item.StrDataComprador) : null,
					DatosEntrega = ctrl_entrega.Consultar(item.Guid, 1).Select(item_entrega => new
					{
						item_entrega.Guid,
						item_entrega.StrTelefono,
						item_entrega.IdEcommerceDoc,
						item_entrega.IdComprador,
						item_entrega.IdTransportadora,
						item_entrega.DatEntregaEstimada,
						item_entrega.DatFechaEntrega,
						item_entrega.StrNumeroGuia,
						item_entrega.StrGuiaTransportadora,
						item_entrega.StrItemsAsociados,
						item_entrega.IntTipoDependencia,
						item_entrega.StrDireccionComprador,
						item_entrega.IntValorFlete,
						item_entrega.StrPdfRotulo,
						item_entrega.StrPdfGuia,
						item_entrega.StrEstadoEnvio,

						Transportadora = ctrl_transportadoras.Consultar(item_entrega.IdTransportadora),
						ItemsAsociados = (!string.IsNullOrWhiteSpace(item_entrega.StrItemsAsociados)) ? JsonConvert.DeserializeObject<List<ProductoEcommerce>>(item_entrega.StrItemsAsociados) : null,
					}),
				}).OrderByDescending(x => x.DatFecha);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		#endregion

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/Insertar")]
		public HttpResponseMessage Insertar(TblEcommerceDoc EcommerceDoc)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				TblEcommerceDoc datos = _ecommerceDoc.Insertar(EcommerceDoc);

				var response = new
				{
					datos.DatFecha,
					datos.DatFechaDocumento,
					datos.Guid,
					datos.GuidComprador,
					datos.GuidDocumento,
					datos.IntDocumento,
					datos.IntEmpresa,
					datos.IntEstadoPagoE,
					datos.IntTransaccion,
					datos.StrDataCarroCompras,
					datos.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
					ValorCompra = _ecommerceDoc.ObtenerTotalPedido(datos.StrDataCarroCompras),
					DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
					datos.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
					datos.IntTipoEntrega,
				};

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceDoc/Actualizar")]
		public HttpResponseMessage Actualizar(TblEcommerceDoc EcommerceDoc)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				TblEcommerceDoc datos = _ecommerceDoc.Actualizar(EcommerceDoc);

				var response = new
				{
					datos.DatFecha,
					datos.DatFechaDocumento,
					datos.Guid,
					datos.GuidComprador,
					datos.GuidDocumento,
					datos.IntDocumento,
					datos.IntEmpresa,
					datos.IntEstadoPagoE,
					datos.IntTransaccion,
					datos.StrDataCarroCompras,
					datos.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
					ValorCompra = _ecommerceDoc.ObtenerTotalPedido(datos.StrDataCarroCompras),
					DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
					datos.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
					datos.IntTipoEntrega,
				};

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/ConfirmarCompra")]
		public HttpResponseMessage ConfirmarCompra(TblPasarelaPagosPI datos_pago)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				TblEcommerceDoc datos = ctrl_ecommerce_doc.VerificarPago(datos_pago, Guid.Empty);

				var response = new
				{
					datos.DatFecha,
					datos.DatFechaDocumento,
					datos.Guid,
					datos.GuidComprador,
					datos.GuidDocumento,
					datos.IntDocumento,
					datos.IntEmpresa,
					datos.IntEstadoPagoE,
					datos.IntTransaccion,
					datos.StrDataCarroCompras,
					datos.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
					ValorCompra = ctrl_ecommerce_doc.ObtenerTotalPedido(datos.StrDataCarroCompras),
					DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
					datos.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
					datos.IntTipoEntrega,
				};

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/VerificarPagoPS")]
		public HttpResponseMessage VerificarPagoPS(Guid GuidEcommerceDoc)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);
				string ruta_plataforma = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);
				TblEcommerceDoc documento_ecommerce = _ecommerceDoc.Consultar(GuidEcommerceDoc);

				if (documento_ecommerce != null)
				{
					if (string.IsNullOrWhiteSpace(documento_ecommerce.StrDataPagoE))
						throw new ApplicationException("No se encontraron datos para el pago asociados a la compra.");

					TblPasarelaPagosPI datos_pago_bd = JsonConvert.DeserializeObject<TblPasarelaPagosPI>(documento_ecommerce.StrDataPagoE);
					TblPasarelaPagosPI datos_pago = Ctrl_Pagos.VerificarPagoApi(datos_pago_bd.StrIdSeguridadDoc, datos_pago_bd.StrIdSeguridadRegistro, ruta_plataforma);

					Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
					TblEcommerceDoc datos = ctrl_ecommerce_doc.VerificarPago(datos_pago, GuidEcommerceDoc);

					Ctrl_Documentos ctrl_documentos = new Ctrl_Documentos(auth);
					TblDocumentos datos_documento = null;

					if (datos != null && datos.GuidDocumento.HasValue)
						datos_documento = ctrl_documentos.ConsultarPorCodigo(datos.GuidDocumento.Value);

					var response = new
					{
						datos.DatFecha,
						datos.DatFechaDocumento,
						datos.Guid,
						datos.GuidComprador,
						datos.GuidDocumento,
						datos.IntDocumento,
						datos.IntEmpresa,
						datos.IntEstadoPagoE,
						datos.IntTransaccion,
						datos.StrDataCarroCompras,
						datos.StrDataComprador,
						StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
						ValorCompra = ctrl_ecommerce_doc.ObtenerTotalPedido(datos.StrDataCarroCompras),
						DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
						datos.IntEstadoPedido,
						DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
						DatosDocumento = (datos_documento == null) ? null : new
						{
							datos_documento.IntSubtotal,
							datos_documento.IntIva,
							datos_documento.IntTotal,
							datos_documento.IntNeto
						},
						datos.IntTipoEntrega,
					};

					return Request.CreateResponse(HttpStatusCode.OK, response);
				}

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, new TblEcommerceDoc());
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceDoc/IniciarPago")]
		public HttpResponseMessage IniciarPago(Guid id_seguridad, short tipo_entrega = 0)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				string ruta_completa = ctrl_ecommerce_doc.IniciarPago(id_seguridad, tipo_entrega);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, ruta_completa);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/PagoDirecto")]
		public HttpResponseMessage PagoDirecto(TblEcommerceDoc EcommerceDoc)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				string ruta_completa = ctrl_ecommerce_doc.PagoDirecto(EcommerceDoc);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, ruta_completa);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		[AllowAnonymous]
		[HttpPost]
		[Route("api/EcommerceDoc/VerificarPago")]
		public HttpResponseMessage VerificarPago()
		{
			try
			{
				TblEcommerceDoc doc_ecommerce = ProcesarPago(this.Request.Headers);

				var response = new
				{
					doc_ecommerce.DatFecha,
					doc_ecommerce.DatFechaDocumento,
					doc_ecommerce.Guid,
					doc_ecommerce.GuidComprador,
					doc_ecommerce.GuidDocumento,
					doc_ecommerce.IntDocumento,
					doc_ecommerce.IntEmpresa,
					doc_ecommerce.IntEstadoPagoE,
					doc_ecommerce.IntTransaccion,
					doc_ecommerce.StrDataCarroCompras,
					doc_ecommerce.StrDataComprador,
					doc_ecommerce.StrDataPagoE,
					doc_ecommerce.StrObservaciones
				};

				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				Cl_RegistroLog.Guardar("pago", "ecommerce", "VerificarPago Exc2", e.Message);
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}

		}

		private TblEcommerceDoc ProcesarPago(System.Net.Http.Headers.HttpRequestHeaders headers)
		{
			try
			{
				//Obtiene datos del header
				string Pago = string.Empty;
				string CodValidacion = string.Empty;
				string ContrasenaActual = string.Empty;

				if (headers.Contains("Pago"))
				{
					Pago = headers.GetValues("Pago").First();
				}

				if (headers.Contains("CodValidacion"))
				{
					CodValidacion = headers.GetValues("CodValidacion").First();
				}

				var ConfigPago = JsonConvert.DeserializeObject<TblPasarelaPagosPI>(Pago);

				string CifradoSecundario = Cl_Seguridad.Encriptar_SHA256(ConfigPago.StrIdSeguridadRegistro.ToString() + "-" + ConfigPago.StrClienteIdentificacion + "-" + ConfigPago.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + ConfigPago.StrIdSeguridadComercio + "-" + ConfigPago.IntValor.ToString("0.##").Replace(",", "."));

				if (CodValidacion != CifradoSecundario)
				{
					CifradoSecundario = Cl_Seguridad.Encriptar_SHA256(ConfigPago.StrIdSeguridadRegistro.ToString() + "-" + ConfigPago.StrClienteIdentificacion + "-" + ConfigPago.DatFechaRegistro.ToString("dd/MM/yyyy h:m:s.F t", CultureInfo.InvariantCulture) + ConfigPago.StrIdSeguridadComercio + "-" + ConfigPago.IntValor.ToString("0,##").Replace(".", ","));

					if (CodValidacion != CifradoSecundario)
						throw new ApplicationException("Error validación cifrado.");
				}

				string identificacion_empresa = ConfigPago.StrIdTercero;
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
				string url_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
				string cod_app = CodigosAplicativo.HGIEcommerce.GetHashCode().ToString();

				Peticion objeto_peticion = new Peticion();
				objeto_peticion.CodigoAplicativo = cod_app;
				objeto_peticion.IdentificacionEmpresa = identificacion_empresa;
				objeto_peticion.EdicionAplicativo = 1;

				ValidarLicencia datos_licencia = new ValidarLicencia();
				datos_licencia.CodigoAplicativo = cod_app;
				datos_licencia.CodigoCompania = "1";
				datos_licencia.FechaConsulta = Cl_Fecha.GetFecha();
				datos_licencia.IdentificacionEmpresa = identificacion_empresa;

				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
				RespuestaLicenciamiento respuesta_licencia = ctl_licencia.ProcesarLicenciaEcommerce(objeto_peticion, datos_licencia, url_plataforma_servicios, identificacion_empresa, ruta_fisica);

				InformacionServidor data_servidor = respuesta_licencia.DatosAdicionales.InfoServidor;
				AutenticacionRespuesta respuesta_token = JwtManager.GenerateTokenEcommerce(respuesta_licencia);

				ModeloAutenticacion auth = new ModeloAutenticacion(respuesta_licencia.IdentificacionEmpresa, data_servidor.Servidor, data_servidor.BaseDatos, data_servidor.UsuarioBd, data_servidor.ClaveBaseDatos, CodigosAplicativo.Happgi.GetHashCode(), 99, string.Empty, MotorBd.Sql, true, respuesta_licencia.DatosAdicionales.RutaServiciosWeb, respuesta_licencia.CompaniaCodigo);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				TblEcommerceDoc doc_ecommerce = null;

				//Realiza la petición a la Api/ValidarLicenciamiento enviando los datos de la petición en b64.
				Cl_ClienteRest<TblEcommerceDoc> cliente = new Cl_ClienteRest<TblEcommerceDoc>(string.Format("{0}/api/EcommerceDoc/ConfirmarCompra", respuesta_licencia.DatosAdicionales.RutaServiciosWeb), TipoContenido.Applicationjson.GetHashCode(), respuesta_token.JwtToken);
				try
				{
					doc_ecommerce = cliente.POST(ConfigPago);
				}
				catch (Exception ex)
				{
					var cod = cliente.CodHttp;
					throw new ApplicationException(ex.Message, ex.InnerException);
				}

				return doc_ecommerce;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		[JwtAuthentication]
		[HttpPost]
		[Route("api/EcommerceDoc/RecalcularListaSeleccion")]
		public HttpResponseMessage RecalcularListaSeleccion(ObjRecalcular objeto)
		{
			try
			{
				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Insertar, User);

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(auth);

				string result = _ecommerceDoc.RecalcularListaSeleccion(objeto);

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}

		[JwtAuthentication]
		[HttpPut]
		[Route("api/EcommerceDoc/CancelarPedido")]
		public HttpResponseMessage CancelarPedido(Guid id_seguridad)
		{
			try
			{
				System.Net.Http.Headers.HttpRequestHeaders headers = this.Request.Headers;

				ModeloAutenticacion auth = ValidacionesToken.ValidarPermisos(string.Empty, true, Crud.Consultar, User);

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(auth);
				TblEcommerceDoc datos = ctrl_ecommerce_doc.CancelarPedido(id_seguridad);

				var response = new
				{
					datos.DatFecha,
					datos.DatFechaDocumento,
					datos.Guid,
					datos.GuidComprador,
					datos.GuidDocumento,
					datos.IntDocumento,
					datos.IntEmpresa,
					datos.IntEstadoPagoE,
					datos.IntTransaccion,
					datos.StrDataCarroCompras,
					datos.StrDataComprador,
					StrObservaciones = (!string.IsNullOrWhiteSpace(datos.StrObservaciones)) ? datos.StrObservaciones : "N/A",
					ValorCompra = ctrl_ecommerce_doc.ObtenerTotalPedido(datos.StrDataCarroCompras),
					DatosPago = (!string.IsNullOrWhiteSpace(datos.StrDataPagoE)) ? JsonConvert.DeserializeObject<TblPasarelaPagosPI>(datos.StrDataPagoE) : null,
					datos.IntEstadoPedido,
					DesEstadoPedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(datos.IntEstadoPedido)),
					datos.IntTipoEntrega,
				};

				//Respuesta correcta
				return Request.CreateResponse(HttpStatusCode.OK, response);
			}
			catch (Exception e)
			{
				//Aqui debemos colocar el objeto con el que se va a responder
				return Request.CreateResponse(HttpStatusCode.InternalServerError, e.Message);
			}
		}
	}
}
