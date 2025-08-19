using HGICtrlAdministrativo.Movimientos;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Correos;
using HGICtrlGeneral.Localizacion;
using HGICtrlGeneral.PagosElectronicos;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.PagosElectronicos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

namespace HGICtrlAdministrativo.Ecommerce
{
	public class Ctrl_EcommerceDoc : BaseObject<TblEcommerceDoc>
	{
		public class DetallePedidoEcommerce
		{
			//Documento Generado
			public string TransaccionDocumento { get; set; }
			public int NumeroDocumento { get; set; }
			public string FechaDocumento { get; set; }
			public decimal ValorDocumento { get; set; }

			//Guia
			public string NumeroGuia { get; set; }
			public string GuiaTransportadora { get; set; }
			public decimal ValorEnvio { get; set; }

			//Transportadora
			public string LogoTransportadora { get; set; }
			public string DescripcionTransportadora { get; set; }

			//Direccion Entrega
			public string DireccionEntrega { get; set; }
			public string CiudadEntrega { get; set; }
			public string DepartamentoEntrega { get; set; }

			//Fecha Entrega
			public string FechaEntrega { get; set; }
			public string MensajeFechaEntrega { get; set; }
		}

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
		public List<TblDetalleDocumentos> ConsultarDocumentoEcommerceDoc(Guid id_seguridad)
		{

			Ctrl_EcommerceDoc _doc = new Ctrl_EcommerceDoc(autenticacion);

			TblEcommerceDoc tabla_doc = _doc.Consultar(id_seguridad);

			if (tabla_doc == null)
				throw new ApplicationException("No se encontro documento con el id indicado");

			List<ProductoEcommerce> carro_de_compras = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(tabla_doc.StrDataCarroCompras);

			List<TblDetalleDocumentos> lista_detalle = ConvertirDetalleDocumento(carro_de_compras);

			return lista_detalle;
		}

		/// <summary>
		/// Obtiene los documentos generados para un comprador
		/// </summary>
		/// <param name="id_comprador"></param>
		/// <returns></returns>
		public List<TblEcommerceDoc> ConsultarDocumentoComprador(Guid id_comprador, short estado)
		{

			var datos = (from item in context.TblEcommerceDoc
						 where item.GuidComprador == id_comprador
						 && item.IntEstadoPedido == estado
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Obtiene las compras con pago exitoso por tipo de entrega.
		/// </summary>
		/// <param name="tipo_entrega"></param>
		/// <returns></returns>
		public List<TblEcommerceDoc> ConsultarConEntrega(DateTime fecha_inicial, DateTime fecha_final, string tipo_entrega, string estado_compra, string numero_documento, string id_comprador, bool contiene_entrega)

		{
			int entrega = 0;
			int.TryParse(tipo_entrega, out entrega);

			int estado = 0;
			int.TryParse(estado_compra, out estado);

			int documento = 0;
			int.TryParse(numero_documento, out documento);

			Guid comprador = Guid.Empty;
			Guid.TryParse(id_comprador, out comprador);

			fecha_inicial = fecha_inicial.Date;
			fecha_final = fecha_final.Date.AddDays(1);

			List<string> lista_estados = Cl_Coleccion.ConvertirLista(estado_compra, '-');

			var datos = (from item in context.TblEcommerceDoc
						 where (item.DatFecha >= fecha_inicial && item.DatFecha <= fecha_final)
						 && ((item.IntTipoEntrega == entrega || tipo_entrega.Equals("*")) && ((contiene_entrega) ? item.IntTipoEntrega > 0 : item.IntTipoEntrega != null))
						  && (lista_estados.Contains(item.IntEstadoPedido.ToString()) || estado_compra.Equals("*"))
						 && (item.IntDocumento == documento || numero_documento.Equals("*"))
						 && (item.GuidComprador == comprador || id_comprador.Equals("*"))
						 select item).ToList();

			return datos;
		}

		public DetallePedidoEcommerce ObtenerDetallePedido(Guid id_pedido)
		{
			try
			{
				DetallePedidoEcommerce datos_retorno = new DetallePedidoEcommerce();

				var datos = (from item in context.TblEcommerceDoc
							 where item.Guid == id_pedido
							 select item).FirstOrDefault();

				DateTime fecha_actual = Cl_Fecha.GetFecha();

				Ctrl_Documentos ctrl_documentos = new Ctrl_Documentos(autenticacion);
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
				Ctrl_Transportadoras ctrl_transportadora = new Ctrl_Transportadoras(autenticacion);
				Ctrl_DireccionesComprador ctrl_direccion = new Ctrl_DireccionesComprador(autenticacion);
				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
				Ctrl_Departamentos ctrl_deptos = new Ctrl_Departamentos(autenticacion);

				TblDocumentos datos_documentos = null;
				TblEcommerceEntrega datos_entrega = null;
				TblTransportadoras datos_transportadora = null;
				TblDireccionesComprador direccion_entrega = null;
				TblCiudades ciudad_entrega = null;
				TblDepartamento depto_entrega = null;

				//Documento Generado		
				if (!string.IsNullOrWhiteSpace(datos.IntTransaccion) && datos.IntDocumento.HasValue)
				{
					datos_retorno.TransaccionDocumento = datos.IntTransaccion;
					datos_retorno.NumeroDocumento = datos.IntDocumento.Value;

					datos_documentos = ctrl_documentos.ConsultarPorCodigo(datos.IntTransaccion, datos.IntDocumento.Value);

					if (datos_documentos != null)
					{
						datos_retorno.ValorDocumento = datos_documentos.IntTotal;
						datos_retorno.ValorEnvio = datos_documentos.IntFletes;
						datos_retorno.FechaDocumento = datos_documentos.DatFecha.ToString(Cl_Fecha.formato_fecha_hginet);
					}
				}

				/*if (datos.IdSeguridadEnvio.HasValue)
				{
					datos_entrega = ctrl_entrega.Consultar(datos.IdSeguridadEnvio.Value);

					if (datos_entrega != null)
					{
						//Guia
						datos_retorno.NumeroGuia = datos_entrega.StrNumeroGuia;
						datos_retorno.GuiaTransportadora = datos_entrega.StrGuiaTransportadora;

						//Fecha Entrega
						datos_retorno.FechaEntrega = datos_entrega.DatFechaEntrega.ToString(Cl_Fecha.formato_fecha_hginet);
						datos_retorno.MensajeFechaEntrega = (datos_entrega.DatFechaEntrega < fecha_actual) ? "Entregado" : (datos_entrega.DatFechaEntrega == fecha_actual) ? "En Proceso" : "Pendiente";

						if (datos_entrega.IdTransportadora != null)
							datos_transportadora = ctrl_transportadora.Consultar(datos_entrega.IdTransportadora);

						if (datos_transportadora != null)
						{
							//Transportadora
							datos_retorno.LogoTransportadora = datos_transportadora.StrLogo;
							datos_retorno.DescripcionTransportadora = datos_transportadora.StrNombre;

						}

						direccion_entrega = ctrl_direccion.Consultar(datos_entrega.Guid);

						if (direccion_entrega != null)
						{
							//Direccion Entrega
							datos_retorno.DireccionEntrega = direccion_entrega.StrDireccion;

							ciudad_entrega = ctrl_ciudades.Consultar(direccion_entrega.StrCiudad);

							if (ciudad_entrega != null)
							{
								datos_retorno.CiudadEntrega = ciudad_entrega.StrDescripcion;
								depto_entrega = ctrl_deptos.Consultar(ciudad_entrega.StrDepartamento);
								if (depto_entrega != null)
								{
									datos_retorno.DepartamentoEntrega = depto_entrega.StrDescripcion;
								}

							}
						}
					}
				}*/

				return datos_retorno;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public decimal ObtenerTotalPedido(string datos_compra)
		{
			decimal valor_total = 0;
			List<ProductoEcommerce> carro_de_compras = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(datos_compra);

			foreach (var item in carro_de_compras)
			{
				valor_total += item.PrecioTotal;
			}

			return valor_total;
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

				List<ProductoEcommerce> carro_de_compras = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(objeto.StrDataCarroCompras);

				Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);
				carro_de_compras = ctrl_productos.ValidarListaEcommerce(carro_de_compras);

				List<ProductoEcommerce> lista_compra = new List<ProductoEcommerce>();

				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas parametros_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
				TblTransacciones transaccion = ctrl_transaccion.Consultar(parametros_empresa.StrTransaccionDocEcommerce);

				foreach (var item in carro_de_compras)
				{
					item.InventarioProducto = null;

					if (transaccion.IntControlExistencias > 1)
					{
						if (item.ProductoAgotado == false && item.CantidadNoDisponible == false)
							lista_compra.Add(item);
					}
					else
						lista_compra.Add(item);
				}

				objeto.StrDataCarroCompras = JsonConvert.SerializeObject(lista_compra);

				try
				{
					if (string.IsNullOrWhiteSpace(objeto.StrDataComprador))
					{
						if (objeto.GuidComprador != null)
						{
							Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
							TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(objeto.GuidComprador.Value);

							if (datos_comprador != null)
							{
								objeto.GuidComprador = datos_comprador.Guid;
								objeto.StrDataComprador = JsonConvert.SerializeObject(datos_comprador);
							}
						}
					}
					else
					{
						TblEcommerceComprador datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(objeto.StrDataComprador);

						Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
						TblEcommerceComprador datos_comprador_tbl = ctrl_comprador.Consultar(datos_comprador.StrTipoId, datos_comprador.IntIdentificacion);

						if (datos_comprador_tbl != null)
						{
							objeto.GuidComprador = datos_comprador_tbl.Guid;
							objeto.StrDataComprador = JsonConvert.SerializeObject(datos_comprador_tbl);
						}
					}
				}
				catch (Exception) { }

				objeto.IntEstadoPedido = (short)EstadosCompra.PedidoConfirmado.GetHashCode();
				objeto.IntEstadoPagoE = (short)EstadoPago.SinIniciar.GetHashCode();
				objeto.Guid = Guid.NewGuid();
				objeto.DatFecha = Cl_Fecha.GetFecha();
				objeto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
				objeto_retorno = this.Add(objeto);

				return objeto_retorno;

			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}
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
				documento.IntDocRef = "0";
				documento.StrCCosto = parametros_empresa.TblCCostoDef;
				documento.StrSubCCosto = parametros_empresa.TblSubCCostoDef;
				documento.StrSucursal = parametros_empresa.TblSucursalesDef;
				documento.StrClase = parametros_empresa.TblClasesDef;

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
				documento = _documento.Insertar(documento, false);

				if (documento != null)
				{
					//Obtenermos la lista de detalle de documento del carro de compras que esta en json en la tabla EcommerceDoc
					List<TblDetalleDocumentos> lista_detalle_documento = _ecommerceDoc.ConsultarDocumentoEcommerceDoc(id_seguridad);

					Ctrl_DocumentosDetalle _detalleDocumento = new Ctrl_DocumentosDetalle(autenticacion);
					foreach (TblDetalleDocumentos detalle in lista_detalle_documento)
					{
						detalle.IntEmpresa = documento.IntEmpresa;
						detalle.IntTransaccion = documento.IntTransaccion;
						detalle.IntDocumento = documento.IntDocumento;
						detalle.IntBodega = parametros_empresa.StrBodegaDocEcommerce;
						detalle.StrCCosto = parametros_empresa.TblCCostoDef;
						detalle.StrSubCCosto = parametros_empresa.TblSubCCostoDef;
						detalle.StrSucursal = parametros_empresa.TblSucursalesDef;
						_detalleDocumento.Insertar(detalle, false, false);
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
				throw new ApplicationException(e.Message, e.InnerException);
			}
		}

		#endregion

		/// <summary>
		/// Convierte un carro de compras en una lista de detalle de documentos
		/// </summary>
		/// <param name="carro_de_compras">ObjCarroCompras</param>
		/// <returns>List<TblDetalleDocumentos></returns>
		public List<TblDetalleDocumentos> ConvertirDetalleDocumento(List<ProductoEcommerce> carro_de_compras)
		{
			List<TblDetalleDocumentos> lista_detalles = new List<TblDetalleDocumentos>();
			foreach (var item_carro in carro_de_compras)
			{
				TblDetalleDocumentos detalle = new TblDetalleDocumentos();
				detalle.IdSeguridad = item_carro.IdSeguridad;
				detalle.StrProducto = item_carro.CodigoProducto;
				//detalle.IntValorDescuento = item_carro.ValorDescuento;
				detalle.IntCantidad = item_carro.CantidadProducto;
				//detalle.IntValorIva = item_carro.ValorIva;
				detalle.IntValorUnitario = item_carro.PrecioSeleccion;
				detalle.IntValorTotal = item_carro.PrecioTotal;

				if (string.IsNullOrWhiteSpace(item_carro.CodigoLoteSeleccion) || item_carro.CodigoLoteSeleccion.Equals("*"))
					detalle.StrLote = "0";
				else
					detalle.StrLote = item_carro.CodigoLoteSeleccion;


				if (string.IsNullOrWhiteSpace(item_carro.CodigoTallaSeleccion) || item_carro.CodigoTallaSeleccion.Equals("*"))
					detalle.StrTalla = "0";
				else
					detalle.StrTalla = item_carro.CodigoTallaSeleccion;


				if (string.IsNullOrWhiteSpace(item_carro.CodigoColorSeleccion) || item_carro.CodigoColorSeleccion.Equals("*"))
					detalle.StrColor = "0";
				else
					detalle.StrColor = item_carro.CodigoColorSeleccion;


				//Completar con el administrativo

				if (item_carro.ProductoAgotado == false && item_carro.CantidadNoDisponible == false)
					lista_detalles.Add(detalle);
			}

			return lista_detalles;
		}

		public class ObjRecalcular
		{
			public Guid id_comprador { get; set; }
			public string seleccion_carrito { get; set; }
			public bool precio_tercero { get; set; }
			public string ip_imagenes { get; set; }
		}

		/// <summary>
		/// Genera la clave de seguridad que cada item agregado al carrito
		/// </summary>
		public class Ctrl_ValidacionesEcommerce

		{

			public string GenerarClave(ProductoEcommerce producto)
			{
				try
				{
					string valor = Convert.ToDouble(producto.PrecioSeleccion).ToString();
					string texto = string.Format("{0}{1}{2}{3}", producto.CodigoProducto, producto.CantidadProducto, valor, producto.IdSeguridad);
					string clave = Cl_Seguridad.Encriptar_SHA512(texto);

					return clave;
				}
				catch (Exception exception)
				{
					throw new ApplicationException(exception.Message, exception.InnerException);
				}
			}


			public List<ProductoEcommerce> ValidarItems(List<ProductoEcommerce> carro_de_compras)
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

				Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);

				TblEcommerceComprador datos_comprador_json = JsonConvert.DeserializeObject<TblEcommerceComprador>(objeto.StrDataComprador);
				TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(datos_comprador_json.StrTipoId, datos_comprador_json.IntIdentificacion);

				if (datos_comprador != null)
				{
					objeto.GuidComprador = (datos_comprador != null) ? datos_comprador.Guid : Guid.NewGuid();
					datos_comprador.StrDireccion = datos_comprador_json.StrDireccion;
					datos_comprador.StrTelefono = datos_comprador_json.StrTelefono;
					datos_comprador.StrCiudad = datos_comprador_json.StrCiudad;
					datos_comprador.StrCodPostal = datos_comprador_json.StrCodPostal;
					ctrl_comprador.Actualizar(datos_comprador);
				}

				TblEcommerceDoc datos_compra = Consultar(objeto.Guid);
				datos_compra.StrDataCarroCompras = objeto.StrDataCarroCompras;
				datos_compra.GuidComprador = objeto.GuidComprador;
				datos_compra.StrDataCarroCompras = objeto.StrDataCarroCompras;

				objeto_retorno = this.Edit(objeto);

				return objeto_retorno;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


		/// <summary>
		/// Recalcula los valores de los productos seleccionados en el carrito de compras.
		/// </summary>
		/// <param name="id_comprador"></param>
		/// <param name="seleccion_carrito"></param>
		/// <returns></returns>
		public string RecalcularListaSeleccion(ObjRecalcular objeto)
		{
			try
			{
				string seleccion_carrito = string.Empty;

				if (!string.IsNullOrWhiteSpace(objeto.seleccion_carrito))
				{
					List<ProductoEcommerce> carro_de_compras = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(objeto.seleccion_carrito);

					Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);

					Ctrl_ValidacionesEcommerce ctrl_validaciones = new Ctrl_ValidacionesEcommerce();

					foreach (ProductoEcommerce ObjCarroCompras in carro_de_compras)
					{
						ProductoEcommerce datos_item = ctrl_productos.ConsultarEcommerce(objeto.id_comprador, ObjCarroCompras.CodigoProducto, "*", "*", objeto.ip_imagenes, 1, 0, false, 0, 0, 0, string.Empty, 0, objeto.precio_tercero, ObjCarroCompras.CantidadProducto).FirstOrDefault();

						ObjCarroCompras.PorcentajeIva = datos_item.PorcentajeIva;

						if (datos_item.ManejaLote == 0)
						{
							datos_item.PrecioSeleccion = datos_item.Precio;
						}
						else
						{
							Ctrl_ProductosLote ctrl_lotes = new Ctrl_ProductosLote(autenticacion);
							datos_item.PrecioSeleccion = ctrl_lotes.PrecioLoteProducto(ObjCarroCompras.CodigoProducto, ObjCarroCompras.CodigoLoteSeleccion, ObjCarroCompras.CodigoTallaSeleccion, ObjCarroCompras.CodigoColorSeleccion);
						}

						ObjCarroCompras.PrecioTotal = (datos_item.PrecioSeleccion * ObjCarroCompras.CantidadProducto);
						ObjCarroCompras.ClaveSeguridad = ctrl_validaciones.GenerarClave(ObjCarroCompras);
						ObjCarroCompras.SaldoInventario = datos_item.SaldoInventario;
						ObjCarroCompras.CantidadNoDisponible = datos_item.CantidadNoDisponible;
						ObjCarroCompras.ProductoAgotado = datos_item.ProductoAgotado;
						ObjCarroCompras.MensajeDisponibilidad = datos_item.MensajeDisponibilidad;
					}

					seleccion_carrito = JsonConvert.SerializeObject(carro_de_compras);
				}


				return seleccion_carrito;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		/// <summary>
		/// Cancela un pedido.
		/// </summary>
		/// <param name="id_seguridad_doc"></param>
		/// <returns></returns>
		public TblEcommerceDoc CancelarPedido(Guid id_seguridad_doc)
		{
			try
			{
				TblEcommerceDoc datos_documento = this.Consultar(id_seguridad_doc);

				if (datos_documento == null)
					throw new ApplicationException("No se encontró el pedido solicitado.");

				datos_documento.IntEstadoPedido = (short)EstadosCompra.Cancelado.GetHashCode();
				datos_documento.IntEstadoPagoE = (short)EstadoPago.Rechazado.GetHashCode();

				datos_documento = this.Actualizar(datos_documento);

				return datos_documento;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Pagos

		/// <summary>
		/// construye la petición para el pago electrónico y almacena la información en TblEcommerceDoc
		/// </summary>
		/// <param name="id_seguridad">id de la compra</param>
		/// <param name="tipo_entrega">tipo de entrega 1: recoger tienda - 2: envío domicilio</param>
		/// <returns></returns>
		public string IniciarPago(Guid id_seguridad, short tipo_entrega)
		{
			try
			{
				string url_plataforma_servicios = string.Empty;
				try
				{
					url_plataforma_servicios = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios");
				}
				catch (Exception)
				{
					throw new ApplicationException("No se encontró una configuración para RutaPlataformaServicios.");
				}

				string identificacion_empresa = autenticacion.Empresa_Identificacion;
				string ruta_fisica = Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaFisicaPlataforma");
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

				string ruta_servicios_api = respuesta_licencia.DatosAdicionales.RutaServiciosWeb;

				Ctrl_EcommerceDoc _ecommerceDoc = new Ctrl_EcommerceDoc(autenticacion);
				Ctrl_EcommerceComprador _comprador = new Ctrl_EcommerceComprador(autenticacion);

				TblPasarelaPagosPI datos_pago = new TblPasarelaPagosPI();
				TblEcommerceDoc documento_ecommerce = _ecommerceDoc.Consultar(id_seguridad);
				List<TblDetalleDocumentos> detalles_doc = _ecommerceDoc.ConsultarDocumentoEcommerceDoc(id_seguridad);
				TblEcommerceComprador datos_comprador = _comprador.ConsultarCompradorEnDocumento(id_seguridad);

				datos_pago.StrIdSeguridadDoc = id_seguridad;
				datos_pago.StrClienteTipoId = datos_comprador.StrTipoId;
				datos_pago.StrClienteIdentificacion = datos_comprador.IntIdentificacion;
				datos_pago.StrClienteNombre = string.Format("{0} {1}", datos_comprador.StrNombres, datos_comprador.StrApellidos);
				datos_pago.StrClienteTelefono = datos_comprador.StrTelefono;
				datos_pago.StrClienteEmail = datos_comprador.StrMail;
				datos_pago.StrRutaSync = string.Format("{0}{1}", ruta_servicios_api, "/api/EcommerceDoc/VerificarPago");

				datos_pago.StrDescripcionPago = documento_ecommerce.StrObservaciones;

				datos_pago.StrIdTercero = identificacion_empresa;
				datos_pago.StrAuthToken = identificacion_empresa;

				datos_pago.IntIdAplicativo = AplicativosPlataforma.TiendaVirtual.GetHashCode();

				string url_publica_web = respuesta_licencia.DatosAdicionales.RutaPublicaEcommerce;
				//datos_pago.StrRutaDestino = string.Format("{0}/Views/Pages/Ecommerce/Tienda.html?ref_doc={1}", url_publica_web, id_seguridad);
				datos_pago.StrRutaDestino = string.Format("{0}?ref_doc={1}", url_publica_web, id_seguridad);

				decimal valor_pago = 0;
				foreach (var item in detalles_doc)
				{
					valor_pago += item.IntValorTotal;
				}

				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
				List<TblEcommerceEntrega> datos_envio = ctrl_entrega.Consultar(id_seguridad, 1);

				if (datos_envio != null && datos_envio.Count > 0)
				{
					decimal valor_flete = datos_envio.Sum(x => x.IntValorFlete);
					valor_pago += valor_flete;
				}

				datos_pago.IntValor = valor_pago;

				Ctrl_Pagos ctrl_pagos = new Ctrl_Pagos();
				datos_pago = ctrl_pagos.Completar(datos_pago);

				documento_ecommerce.IntEstadoPedido = (short)EstadosCompra.PagoProceso.GetHashCode();
				documento_ecommerce.IntEstadoPagoE = (short)datos_pago.IntPagoEstado;
				documento_ecommerce.StrDataPagoE = JsonConvert.SerializeObject(datos_pago);
				documento_ecommerce.IntTipoEntrega = tipo_entrega;
				_ecommerceDoc.Actualizar(documento_ecommerce);

				if (tipo_entrega == 1)
				{
					ctrl_entrega.EliminarPorCompra(documento_ecommerce.Guid, 1);

					TblEcommerceEntrega datos_entrega = new TblEcommerceEntrega();
					datos_entrega.IdComprador = datos_comprador.Guid;
					datos_entrega.StrDireccionComprador = null;
					datos_entrega.IdEcommerceDoc = documento_ecommerce.Guid;
					datos_entrega.IdTransportadora = string.Empty;
					datos_entrega.IntTipoDependencia = 1;
					datos_entrega.StrItemsAsociados = documento_ecommerce.StrDataCarroCompras;
					datos_entrega.StrTelefono = datos_comprador.StrTelefono;
					datos_entrega.StrDireccionComprador = datos_comprador.StrDireccion;
					datos_entrega.IntValorFlete = 0;
					datos_entrega.StrGuiaTransportadora = string.Empty;
					datos_entrega.StrNumeroGuia = string.Empty;
					datos_entrega.DatFechaEntrega = DateTime.Now;
					datos_entrega.DatEntregaEstimada = DateTime.Now;

					ctrl_entrega.Insertar(datos_entrega);
				}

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

				Ctrl_EcommerceDoc ctrl_doc = new Ctrl_EcommerceDoc(autenticacion);

				datos = ctrl_doc.Insertar(datos);

				ruta_pago = ctrl_doc.IniciarPago(datos.Guid, 0);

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
							documento_ecommerce.IntEstadoPedido = (short)EstadosCompra.PagoAprobado.GetHashCode();

							documento = _ecommerceDoc.CrearDocumentoCompra(ObjetoPago.StrIdSeguridadDoc);

							if (documento != null)
							{
								documento_ecommerce.GuidDocumento = documento.IdSeguridad;
								documento_ecommerce.IntTransaccion = documento.IntTransaccion;
								documento_ecommerce.IntDocumento = documento.IntDocumento;
								documento_ecommerce.DatFechaDocumento = documento.DatFecha;

								//Se realiza el pago del documento en TblDocumentoPago
								Ctrl_DocumentosPago _controlador_pago = new Ctrl_DocumentosPago(autenticacion);
								_controlador_pago.InsertarPagoEcommerce(ObjetoPago, documento);

								Ctrl_Documentos ctrl_documentos = new Ctrl_Documentos(autenticacion);

								Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
								List<TblEcommerceEntrega> datos_envio = ctrl_entrega.Consultar(StrIdSeguridadDoc, 1);

								decimal valor_flete = 0;

								if (datos_envio != null && datos_envio.Count > 0)
								{
									valor_flete = datos_envio.Sum(x => x.IntValorFlete);
									documento.IntFletes = valor_flete;
								}

								decimal valordiferencia = ObjetoPago.IntValor - documento.IntTotal;

								documento.IntTotal = documento.IntTotal + valordiferencia;
								documento.IntNeto = documento.IntNeto + valordiferencia;
								documento.IntPago = ObjetoPago.IntValor;
								documento.IntValorPar4 = valordiferencia;

								ctrl_documentos.Edit(documento);
							}
						}

						if (ObjetoPago.IntPagoEstado == EstadoPago.Rechazado.GetHashCode())
						{
							documento_ecommerce.IntEstadoPedido = (short)EstadosCompra.PagoRechazado.GetHashCode();
						}

						try
						{
							if (documento_ecommerce.GuidComprador != null)
							{
								Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
								TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(documento_ecommerce.GuidComprador.Value);

								if (datos_comprador != null)
								{
									documento_ecommerce.GuidComprador = datos_comprador.Guid;
									documento_ecommerce.StrDataComprador = JsonConvert.SerializeObject(datos_comprador);
								}
							}
							else if (documento_ecommerce.StrDataComprador != null)
							{
								TblEcommerceComprador datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(documento_ecommerce.StrDataComprador);

								Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
								TblEcommerceComprador datos_comprador_tbl = ctrl_comprador.Consultar(datos_comprador.StrTipoId, datos_comprador.IntIdentificacion);

								if (datos_comprador_tbl != null)
								{
									documento_ecommerce.GuidComprador = datos_comprador_tbl.Guid;
									documento_ecommerce.StrDataComprador = JsonConvert.SerializeObject(datos_comprador_tbl);
								}
							}
						}
						catch (Exception e)
						{

						}

						//Actualiza informción del pago en TblEcommerceDoc, según información recibida de plataforma intermedia.
						documento_ecommerce.StrDataPagoE = JsonConvert.SerializeObject(ObjetoPago);
						documento_ecommerce.IntEstadoPagoE = (short)ObjetoPago.IntPagoEstado;
						documento_ecommerce = _ecommerceDoc.Actualizar(documento_ecommerce);

						if (ObjetoPago.IntPagoEstado == EstadoPago.Aprobado.GetHashCode())
						{
							NotificacionCompra(documento_ecommerce);
						}
					}
				}

				return documento_ecommerce;

			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public void NotificacionCompra(TblEcommerceDoc documento_ecommerce)
		{
			try
			{
				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas tbl_empresas = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);
				string destinatario_defecto = Cl_InfoConfiguracionServer.ObtenerAppSettings("MailDefectoApp");

				TblEcommerceComprador datos_comprador = null;
				if (!string.IsNullOrWhiteSpace(documento_ecommerce.StrDataComprador))
					datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(documento_ecommerce.StrDataComprador);

				TblPasarelaPagosPI datos_pago = null;
				if (!string.IsNullOrWhiteSpace(documento_ecommerce.StrDataPagoE))
					datos_pago = JsonConvert.DeserializeObject<TblPasarelaPagosPI>(documento_ecommerce.StrDataPagoE);

				List<ProductoEcommerce> carro_de_compras = null;
				if (!string.IsNullOrWhiteSpace(documento_ecommerce.StrDataCarroCompras))
					carro_de_compras = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(documento_ecommerce.StrDataCarroCompras);

				string tabla_detalles_html = string.Empty;

				if (carro_de_compras != null)
				{
					tabla_detalles_html = TablaDetallesPedido(carro_de_compras);
				}

				/*NOTIFICACIÓN CLIENTE*/
				string ruta_plantilla_html_cliente = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_notificacion_cliente_hgi_store.html");
				ruta_plantilla_html_cliente = string.Format("{0}", ruta_plantilla_html_cliente);

				if (!string.IsNullOrWhiteSpace(ruta_plantilla_html_cliente))
				{
					FileInfo file = new FileInfo(ruta_plantilla_html_cliente);

					string contenido_html = file.OpenText().ReadToEnd();

					if (file != null)
					{
						List<DestinatarioEmail> lista_destinatario = new List<DestinatarioEmail>();

						if (datos_comprador != null)
						{
							string nombre_cliente = string.Format("{0} {1}", datos_comprador.StrNombres, datos_comprador.StrApellidos);
							contenido_html = contenido_html.Replace("{NombreCompletoCliente}", nombre_cliente);

							DestinatarioEmail destinatario = new DestinatarioEmail();
							destinatario.Email = datos_comprador.StrMail;
							destinatario.Nombre = nombre_cliente;
							destinatario.Tipo = TipoDestinatario.Para;
							lista_destinatario.Add(destinatario);
						}
						else
							contenido_html = contenido_html.Replace("{NombreCompletoCliente}", string.Empty);

						if (documento_ecommerce.GuidDocumento.HasValue)
							contenido_html = contenido_html.Replace("{NumeroPedido}", documento_ecommerce.IntDocumento.ToString());
						else
							contenido_html = contenido_html.Replace("{NumeroPedido}", "-");

						if (datos_pago != null)
						{
							contenido_html = contenido_html.Replace("{ValorPedido}", datos_pago.IntValor.ToString("#,##0"));
							contenido_html = contenido_html.Replace("{FechaPagoPedido}", datos_pago.DatFechaRegistro.ToString("yyyy-MM-dd"));
							contenido_html = contenido_html.Replace("{FormaPagoPedido}", Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormasPago>(datos_pago.IntPagoFormaPago)));
						}
						else
						{
							contenido_html = contenido_html.Replace("{ValorPedido}", "-");
							contenido_html = contenido_html.Replace("{FechaPagoPedido}", "-");
							contenido_html = contenido_html.Replace("{FormaPagoPedido}", "-");
						}

						if (!string.IsNullOrWhiteSpace(tabla_detalles_html))
							contenido_html = contenido_html.Replace("{DetallesPedido}", tabla_detalles_html);
						else
							contenido_html = contenido_html.Replace("{DetallesPedido}", string.Empty);

						contenido_html = contenido_html.Replace("{NombreEmpresa}", tbl_empresas.StrEmpresa);
						contenido_html = contenido_html.Replace("{LineaAtencionCliente}", (!string.IsNullOrWhiteSpace(tbl_empresas.StrWhatsapp)) ? tbl_empresas.StrWhatsapp : tbl_empresas.StrTelefono);

						if (lista_destinatario.Count > 0)
							ctrl_mail.Enviar(tbl_empresas.IntIdEmpresa, tbl_empresas.StrNit, "Confirmación Pedido", contenido_html, string.Empty, lista_destinatario, null, true, destinatario_defecto, CodigosAplicativo.HGIEcommerce);
					}
				}

				/*NOTIFICACIÓN VENDEDOR*/
				string ruta_plantilla_html_vendedor = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_notificacion_vendedor_hgi_store.html");
				ruta_plantilla_html_vendedor = string.Format("{0}", ruta_plantilla_html_vendedor);

				if (!string.IsNullOrWhiteSpace(ruta_plantilla_html_vendedor))
				{
					FileInfo file = new FileInfo(ruta_plantilla_html_vendedor);

					string contenido_html_vendedor = file.OpenText().ReadToEnd();

					if (file != null)
					{
						List<DestinatarioEmail> lista_destinatario = new List<DestinatarioEmail>();

						if (documento_ecommerce.GuidDocumento.HasValue)
							contenido_html_vendedor = contenido_html_vendedor.Replace("{NumeroPedido}", documento_ecommerce.IntDocumento.ToString());

						else
							contenido_html_vendedor = contenido_html_vendedor.Replace("{NumeroPedido}", "-");

						if (datos_pago != null)
						{
							contenido_html_vendedor = contenido_html_vendedor.Replace("{ValorPedido}", datos_pago.IntValor.ToString("#,##0"));
							contenido_html_vendedor = contenido_html_vendedor.Replace("{FechaPagoPedido}", datos_pago.DatFechaRegistro.ToString("yyyy-MM-dd"));
							contenido_html_vendedor = contenido_html_vendedor.Replace("{FormaPagoPedido}", Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormasPago>(datos_pago.IntPagoFormaPago)));
						}
						else
						{
							contenido_html_vendedor = contenido_html_vendedor.Replace("{ValorPedido}", "-");
							contenido_html_vendedor = contenido_html_vendedor.Replace("{FechaPagoPedido}", "-");
							contenido_html_vendedor = contenido_html_vendedor.Replace("{FormaPagoPedido}", "-");
						}

						if (!string.IsNullOrWhiteSpace(tabla_detalles_html))
							contenido_html_vendedor = contenido_html_vendedor.Replace("{DetallesPedido}", tabla_detalles_html);
						else
							contenido_html_vendedor = contenido_html_vendedor.Replace("{DetallesPedido}", string.Empty);

						contenido_html_vendedor = contenido_html_vendedor.Replace("{NombreEmpresa}", tbl_empresas.StrEmpresa);

						DestinatarioEmail destinatario = new DestinatarioEmail();
						destinatario.Email = tbl_empresas.StrMail;
						destinatario.Nombre = tbl_empresas.StrEmpresa;
						destinatario.Tipo = TipoDestinatario.Para;
						lista_destinatario.Add(destinatario);

						if (lista_destinatario.Count > 0)
							ctrl_mail.Enviar(tbl_empresas.IntIdEmpresa, tbl_empresas.StrNit, "Has Recibido un Pedido", contenido_html_vendedor, string.Empty, lista_destinatario, null, true, destinatario_defecto, CodigosAplicativo.HGIEcommerce);
					}
				}


			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public string TablaDetallesPedido(List<ProductoEcommerce> carro_de_compras)
		{
			try
			{
				string tabla_detalles_html = string.Empty;

				if (carro_de_compras != null)
				{
					tabla_detalles_html = "<table id=\"tabla_prq\" style=\"margin: 0 auto;\"> <caption style=\"padding-top: 12px; padding-bottom: 12px; text-align: center; background-color: #000000; color: white;\">Detalles del Pedido</caption> <tr> <th>Producto</th> <th>Referencia</th> <th>Lote</th> <th>Talla</th> <th>Color</th> <th>Cantidad</th> </tr>";

					foreach (var item in carro_de_compras)
					{
						string item_detalle_html = "<tr>";
						item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.CodigoProducto + "</td>";
						item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.DescripcionProducto + "</td>";
						item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.DescripcionLoteSeleccion + "</td>";
						item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.DescripcionTallaSeleccion + "</td>";
						item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + item.DescripcionColorSeleccion + "</td>";
						item_detalle_html = item_detalle_html + "<td style=\"text-align:left\">" + string.Format("{0} {1}", item.CantidadProducto, item.CodigoUnidadPrincipal) + "</td>";
						item_detalle_html = item_detalle_html + "</tr>";

						tabla_detalles_html = tabla_detalles_html + item_detalle_html;
					}

					tabla_detalles_html = tabla_detalles_html + "</table>";
				}

				return tabla_detalles_html;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

	}


}


