using HGICtrlAdministrativo.Movimientos;
using HGICtrlGeneral;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.PagosElectronicos;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace HGICtrlAdministrativo.Ecommerce
{
	public class Ctrl_EcommerceDoc : BaseObject<TblEcommerceDoc>
	{

		#region Constructores		
		public Ctrl_EcommerceDoc(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblEcommerceDoc> Consultar()
		{
			var datos = (from item in context.TblEcommerceDoc
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene el ecommerce doc segun el id de seguridad
		/// </summary>
		/// <param name="id_seguridad">id de seguridad</param>
		/// <returns>TblEcommerceDoc</returns>
		public TblEcommerceDoc Consultar(Guid id_seguridad)
		{
			var datos = (from item in context.TblEcommerceDoc
						 where item.Guid == id_seguridad
						 select item).FirstOrDefault();

			return datos;
		}

		/// <summary>
		/// Obtiene un TblDocumento desde el id de seguridad de TblEcommerceDoc
		/// </summary>
		/// <param name="id_seguridad">Id de seguridad</param>
		/// <returns>TblDocumento</returns>
		public List<TblDetalleDocumentos> ObtenerDocumentoEcommerceDoc(Guid id_seguridad)
		{

			Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

			TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

			if (tabla_doc == null)
				throw new ApplicationException("No se encontro documento con el id indicado");

			List<ObjCarroCompras> carro_de_compras = JsonConvert.DeserializeObject<List<ObjCarroCompras>>(tabla_doc.StrDataCarroCompras);

			List<TblDetalleDocumentos> lista_detalle = ConvertirDetalleDocumento(carro_de_compras);

			return lista_detalle;
		}

		#endregion

		#region Insertar

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblEcommerceDoc Insertar(TblEcommerceDoc objeto)
		{
			TblEcommerceDoc objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				List<ObjCarroCompras> carro_de_compras = JsonConvert.DeserializeObject<List<ObjCarroCompras>>(objeto.StrDataCarroCompras);

				Ctrl_ValidacionesEcommerce ctrl_validaciones = new Ctrl_ValidacionesEcommerce();
				ctrl_validaciones.ValidarItems(carro_de_compras);

				try
				{
					if (objeto.TblEcommerceComprador != null)
					{
						Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
						TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(objeto.TblEcommerceComprador.StrTipoId, objeto.TblEcommerceComprador.IntIdentificacion);

						if (datos_comprador != null)
							objeto.GuidComprador = datos_comprador.Guid;
					}
				}
				catch (Exception) { }


				objeto.Guid = Guid.NewGuid();
				objeto.DatFecha = Cl_Fecha.GetFecha();
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto_retorno = this.Add(objeto);

			}
			catch (Exception e)
			{
				new ApplicationException(e.Message, e.InnerException);
			}

			return objeto_retorno;
		}


		public TblDocumentos CrearDocumentoCompra(Guid id_seguridad)
		{
			TblDocumentos documento = new TblDocumentos();

			try
			{

				if (id_seguridad == null)
					throw new ApplicationException("No se encontraron datos.");


				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(autenticacion);

				Ctrl_EcommerceComprador _comprador = new Ctrl_EcommerceComprador(autenticacion);

				//Consulto el Comprador que esta en json con el id de seguridad de la tabla EcommerceDoc
				TblEcommerceComprador comprador = _comprador.ConsultarCompradorEnDocumento(id_seguridad);

				//Si no existe en la tabla de comprador, entonces creamos el comprador
				if (comprador == null)
					throw new ApplicationException("No se encontro el comprador en ecommerce");


				//Consulto el comprador en la tabla EcommerceComprador
				comprador = _comprador.Consultar(comprador.StrTipoId, comprador.IntIdentificacion);

				//Insertamos el comprador ya que si existe en Json, pero no existe como comprador en la tabla Ecommerce Comprador
				if (comprador == null)
				{
					comprador = _comprador.InsertarDesdeDoc(id_seguridad);
				}

				if (comprador == null)
					throw new ApplicationException("No se encontro el comprador en ecommerce");

				Ctrl_Terceros _terceros = new Ctrl_Terceros(autenticacion);

				TblTerceros tercero = new TblTerceros();

				//Consultamos los parametros de Ecommerce de la empresa
				Ctrl_Empresas compania = new Ctrl_Empresas(autenticacion);
				TblEmpresas parametros_empresa = compania.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				bool compra_con_tercero_generico = false;

				//Consultamos el tercero con los datos del comprador
				tercero = _terceros.Consultar(comprador.IntIdentificacion);
				if (tercero != null)
				{
					//se valida si no esta validado y existe para entonces validarlo de manera automatica
					if (!comprador.BitValidadoTercero)
					{
						comprador.BitValidadoTercero = true;
						comprador = _comprador.Edit(comprador);
					}
				}
				else
				{
					//Si no esta validado como tercero, entonces consultamos el generico que esta configurado en la tabla de parametros de la compañia
					tercero = _terceros.Consultar(parametros_empresa.StrTerceroDocEcommerce);
					compra_con_tercero_generico = true;
				}
				//Luego creamos la instancia del documento que vamos a crear
				Ctrl_Documentos _documento = new Ctrl_Documentos(autenticacion);


				documento.IntTransaccion = parametros_empresa.StrTransaccionDocEcommerce;
				documento.StrTercero = tercero.StrIdTercero;
				documento.DatFecha = Cl_Fecha.GetFecha().Date;
				documento.DatVencimiento = Cl_Fecha.GetFecha().Date;
				documento.StrMoneda = "0";
				documento.IntTranAux = "0";
				documento.IntBodega = parametros_empresa.StrBodegaDocEcommerce;
				documento.StrDVendedor = parametros_empresa.StrVendedorDocEcommerce;

				TblEcommerceDoc ecommercedoc = _ecommerceDoc.Consultar(id_seguridad);

				if (compra_con_tercero_generico)
				{
					try
					{
						Ctrl_Ciudades _ciudad = new Ctrl_Ciudades(autenticacion);
						TblCiudades ciudad = _ciudad.Consultar(comprador.StrCiudad);
						string descripcion_ciudad = "";
						string descripcion_departamento = "";
						try
						{
							descripcion_ciudad = ciudad.StrDescripcion;

							Ctrl_Departamentos _departamento = new Ctrl_Departamentos(autenticacion);
							TblDepartamento departamento = _departamento.Consultar(ciudad.StrDepartamento);
							descripcion_departamento = departamento.StrDescripcion;
						}
						catch (Exception)
						{
						}
						documento.StrObservaciones = string.Format(" Datos del Comprador{0} Tipo de Identificación: {1} {2} Identificación: {3} {4} Nombres y Apellidos: {5} {6} {7} Correo: {8} {9} Teléfono: {10} {11} Dirección: {12} {13} Departamento: {14} {15} Ciudad: {16} {17} Codígo Postal: {18} {19} Observaciones: {20}  ",
											   System.Environment.NewLine, comprador.StrTipoId, System.Environment.NewLine, comprador.IntIdentificacion, System.Environment.NewLine, comprador.StrNombres, comprador.StrApellidos, System.Environment.NewLine, comprador.StrMail, System.Environment.NewLine, comprador.StrTelefono, System.Environment.NewLine, comprador.StrDireccion, System.Environment.NewLine, descripcion_departamento, System.Environment.NewLine, descripcion_ciudad, System.Environment.NewLine, comprador.StrCodPostal, System.Environment.NewLine, ecommercedoc.StrObservaciones);
					}
					catch (Exception)
					{
					}
				}
				else
				{
					documento.StrObservaciones = ecommercedoc.StrObservaciones;
				}

				//Guardar Documento
				documento = _documento.Insertar(documento);

				if (documento != null)
				{
					//Obtenermos la lista de detalle de documento del carro de compras que esta en json en la tabla EcommerceDoc
					List<TblDetalleDocumentos> lista_detalle_documento = _ecommerceDoc.ObtenerDocumentoEcommerceDoc(id_seguridad);

					Ctrl_DocumentosDetalle _detalleDocumento = new Ctrl_DocumentosDetalle(autenticacion);
					foreach (TblDetalleDocumentos detalle in lista_detalle_documento)
					{
						detalle.IntEmpresa = documento.IntEmpresa;
						detalle.IntTransaccion = documento.IntTransaccion;
						detalle.IntDocumento = documento.IntDocumento;
						detalle.IntBodega = parametros_empresa.StrBodegaDocEcommerce;
						_detalleDocumento.Insertar(detalle);
					}

					context.Configuration.LazyLoadingEnabled = true;
					documento = _documento.ConsultarPorCodigo(documento.IntTransaccion, documento.IntDocumento);
					//Proceso que hace ERP
					_documento.TotalesDocumento(ref documento);
				}

				//Respuesta correcta
				return documento;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (documento != null)
					mensaje_adicional = string.Format("Código '{0}'", documento.IntDocumento);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_AGREGAR, mensaje_adicional);
			}

			return documento;

		}



		#endregion





		/// <summary>
		/// Convierte un carro de compras en una lista de detalle de documentos
		/// </summary>
		/// <param name="carro_de_compras">ObjCarroCompras</param>
		/// <returns>List<TblDetalleDocumentos></returns>
		public List<TblDetalleDocumentos> ConvertirDetalleDocumento(List<ObjCarroCompras> carro_de_compras)
		{
			List<TblDetalleDocumentos> lista_detalles = new List<TblDetalleDocumentos>();
			foreach (var item_carro in carro_de_compras)
			{
				TblDetalleDocumentos detalle = new TblDetalleDocumentos();
				detalle.IdSeguridad = item_carro.IdSeguridad;
				detalle.StrProducto = item_carro.CodigoProducto;
				detalle.IntValorDescuento = item_carro.ValorDescuento;
				detalle.IntCantidad = item_carro.CantidadProducto;
				detalle.IntValorIva = item_carro.ValorIva;
				detalle.IntValorUnitario = item_carro.PrecioLista;
				detalle.IntValorTotal = item_carro.PrecioTotal;

				//Completar con el administrativo


				lista_detalles.Add(detalle);
			}

			return lista_detalles;
		}


		/// <summary>
		/// Objeto carro de compras
		/// </summary>
		public class ObjCarroCompras
		{
			public string CodigoControl { get; set; }
			public string CodigoProducto { get; set; }
			public string DescripcionProducto { get; set; }
			public string ImagenPresentacion { get; set; }
			public decimal PorcentajeIva { get; set; }
			public decimal PrecioLista { get; set; }
			public decimal PrecioConIva { get; set; }
			public decimal ValorDescuento { get; set; }
			public decimal ValorIva { get; set; }
			public int CantidadProducto { get; set; }
			public decimal PrecioTotal { get; set; }
			public string CodigoUnidadPrincipal { get; set; }
			public Guid IdSeguridad { get; set; }
			public string ClaveSeguridad { get; set; }

		}

		public class Ctrl_ValidacionesEcommerce
		{

			public string GenerarClave(ObjCarroCompras producto)
			{
				try
				{
					string texto = string.Format("{0}{1}{2}{3}", producto.CodigoProducto, producto.CantidadProducto, producto.PrecioConIva, producto.IdSeguridad);
					string clave = Cl_Seguridad.Encriptar_SHA512(texto);

					return clave;
				}
				catch (Exception exception)
				{
					throw new ApplicationException(exception.Message, exception.InnerException);
				}
			}


			public List<ObjCarroCompras> ValidarItems(List<ObjCarroCompras> carro_de_compras)
			{
				try
				{
					foreach (var item in carro_de_compras)
					{
						string clave_validacion = GenerarClave(item);

						if (!item.ClaveSeguridad.Equals(clave_validacion))
							throw new ApplicationException("Se ha detectado una infracción de seguridad.");
					}

					return carro_de_compras;
				}
				catch (Exception exception)
				{
					throw new ApplicationException(exception.Message, exception.InnerException);
				}
			}
		}


		#region Actualizar

		/// <summary>
		/// Actualiza la información en base de datos
		/// </summary>
		/// <param name="objeto"></param>
		/// <returns></returns>
		public TblEcommerceDoc Actualizar(TblEcommerceDoc objeto)
		{
			TblEcommerceDoc objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto_retorno = this.Edit(objeto);

			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.Guid);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		#endregion

		#region Pagos

		/// <summary>
		/// construye la petición para el pago electrónico y almacena la información en TblEcommerceDoc
		/// </summary>
		/// <param name="id_seguridad"></param>
		/// <returns></returns>
		public string IniciarPago(Guid id_seguridad)
		{
			try
			{
				string id_comercio = string.Empty;
				try
				{
					id_comercio = Cl_InfoConfiguracionServer.ObtenerAppSettings("IdComercioPagoE");
				}
				catch (Exception)
				{
					throw new ApplicationException("No se encontró un comercio asociado a la plataforma.");
				}

				string url_plataforma_servicios = string.Empty;
				try
				{
					url_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
				}
				catch (Exception)
				{
					throw new ApplicationException("No se encontró una configuración para RutaPlataformaServicios.");
				}

				string identificacion_empresa = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaEcommerce");
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
				Cl_ValidacionesLicencia ctl_licencia = new Cl_ValidacionesLicencia();
				RespuestaLicenciamiento respuesta_licencia = ctl_licencia.ProcesarLicenciaEcommerce(identificacion_empresa, ruta_fisica);

				string ruta_servicios_api = respuesta_licencia.DatosAdicionales.RutaServiciosWeb;

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(autenticacion);
				Ctrl_EcommerceComprador _comprador = new Ctrl_EcommerceComprador(autenticacion);

				TblPasarelaPagosPI datos_pago = new TblPasarelaPagosPI();
				TblEcommerceDoc documento_ecommerce = _ecommerceDoc.Consultar(id_seguridad);
				List<TblDetalleDocumentos> detalles_doc = _ecommerceDoc.ObtenerDocumentoEcommerceDoc(id_seguridad);
				TblEcommerceComprador datos_comprador = _comprador.ConsultarCompradorEnDocumento(id_seguridad);

				datos_pago.StrIdSeguridadComercio = new Guid(id_comercio);
				datos_pago.StrIdSeguridadDoc = id_seguridad;
				datos_pago.StrClienteTipoId = datos_comprador.StrTipoId;
				datos_pago.StrClienteIdentificacion = datos_comprador.IntIdentificacion;
				datos_pago.StrClienteNombre = string.Format("{0} {1}", datos_comprador.StrNombres, datos_comprador.StrApellidos);
				datos_pago.StrClienteTelefono = datos_comprador.StrTelefono;
				datos_pago.StrClienteEmail = datos_comprador.StrMail;
				datos_pago.StrRutaSync = string.Format("{0}{1}", ruta_servicios_api, "/api/EcommerceDoc/VerificarPago");

				datos_pago.StrDescripcionPago = documento_ecommerce.StrObservaciones;

				string nit_empresa_principal = Cl_InfoConfiguracionServer.ObtenerAppSettings("EmpresaEcommerce");
				datos_pago.StrIdTercero = nit_empresa_principal;
				datos_pago.StrAuthToken = nit_empresa_principal;


				//datos_pago.IntIdAplicativo = AplicativosPlataforma.TiendaVirtual.GetHashCode();

				string url_publica_web = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPublicaWeb");
				datos_pago.StrRutaDestino = string.Format("{0}/Views/Pages/Ecommerce/Tienda.html?ref_doc={1}", url_publica_web, id_seguridad);

				decimal valor_pago = 0;
				foreach (var item in detalles_doc)
				{
					valor_pago += item.IntValorTotal;
				}

				datos_pago.IntValor = valor_pago;

				Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();
				datos_pago = ctrl_pagos.Completar(datos_pago);

				documento_ecommerce.IntEstadoPagoE = (short)datos_pago.IntPagoEstado;
				documento_ecommerce.StrDataPagoE = JsonConvert.SerializeObject(datos_pago);
				_ecommerceDoc.Actualizar(documento_ecommerce);

				var bytes = Encoding.UTF8.GetBytes(documento_ecommerce.StrDataPagoE);
				string datos_retorno_peticion = Convert.ToBase64String(bytes);

				string ruta_completa = string.Format("{0}/Views/IniciarPago.aspx?IdSeguridad={1}", url_plataforma_servicios, datos_retorno_peticion);

				return ruta_completa;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Realiza el registro de la compra y da inicio al pago electrónico
		/// </summary>
		/// <param name="datos"></param>
		/// <returns></returns>
		public string PagoDirecto(TblEcommerceDoc datos)
		{
			try
			{
				string ruta_pago = string.Empty;

				if (datos.GuidComprador != Guid.Empty)
				{
					Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
					TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(datos.GuidComprador.Value);

					datos.StrDataComprador = JsonConvert.SerializeObject(datos_comprador);
				}

				datos = this.Insertar(datos);

				ruta_pago = this.IniciarPago(datos.Guid);

				return ruta_pago;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public TblEcommerceDoc VerificarPago(TblPasarelaPagosPI ObjetoPago, Guid StrIdSeguridadDoc)
		{
			try
			{
				if (StrIdSeguridadDoc == Guid.Empty)
					StrIdSeguridadDoc = ObjetoPago.StrIdSeguridadDoc;

				//Obtener registro en TblEcommerceDoc
				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(autenticacion);
				TblEcommerceDoc documento_ecommerce = _ecommerceDoc.Consultar(StrIdSeguridadDoc);

				if (documento_ecommerce != null)
				{
					if (documento_ecommerce.IntEstadoPagoE != EstadoPago.Aprobado.GetHashCode() && documento_ecommerce.IntEstadoPagoE != EstadoPago.Rechazado.GetHashCode())
					{
						TblDocumentos documento = null;

						//Valida si el pago fue éxitoso para proceder a generar el documento.
						if (ObjetoPago.IntPagoEstado == EstadoPago.Aprobado.GetHashCode())
						{
							documento = _ecommerceDoc.CrearDocumentoCompra(ObjetoPago.StrIdSeguridadDoc);

							if (documento != null)
							{
								documento_ecommerce.GuidDocumento = documento.IdSeguridad;
								documento_ecommerce.IntTransaccion = documento.IntTransaccion;
								documento_ecommerce.IntDocumento = documento.IntDocumento;
								documento_ecommerce.DatFechaDocumento = documento.DatFecha;

								//Se realiza el pago del documento en TblDocumentoPago
								Ctrl_DocumentosPagos _controlador_pago = new Ctrl_DocumentosPagos(autenticacion);
								_controlador_pago.Insertar(ObjetoPago, documento);

								Ctrl_Documentos ctrl_documentos = new Ctrl_Documentos(autenticacion);

								decimal valordiferencia = ObjetoPago.IntValor - documento.IntTotal;

								documento.IntTotal = documento.IntTotal + valordiferencia;
								documento.IntNeto = documento.IntNeto + valordiferencia;
								documento.IntPago = ObjetoPago.IntValor;
								documento.IntValorPar4 = valordiferencia;

								ctrl_documentos.Edit(documento);
							}
						}

						try
						{
							if (documento_ecommerce.StrDataComprador != null)
							{
								Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
								TblEcommerceComprador datos_comprador = ctrl_comprador.ConsultarCompradorEnDocumento(StrIdSeguridadDoc);

								if (datos_comprador != null)
									documento_ecommerce.GuidComprador = datos_comprador.Guid;
							}
						}
						catch (Exception) { }

						//Actualiza informción del pago en TblEcommerceDoc, según información recibida de plataforma intermedia.
						documento_ecommerce.StrDataPagoE = JsonConvert.SerializeObject(ObjetoPago);
						documento_ecommerce.IntEstadoPagoE = (short)ObjetoPago.IntPagoEstado;
						documento_ecommerce = _ecommerceDoc.Actualizar(documento_ecommerce);
					}
				}

				return documento_ecommerce;

			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion
	}


}


