using HGICtrlAdministrativo.Ecommerce;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Correos;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Enumerables.PagosElectronicos;
using HGICtrlUtilidades.Objetos.Envios;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Envios : BaseObject<TblEcommerceEntrega>
	{
		#region Constructores
		public Ctrl_Envios(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region ApiKey

		public void GenerarApiKey()
		{
			try
			{
				//Obtiene la URL de mipaquete.com
				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				string url_mipaquete = clase_configuraciones.ObtenerUrl(autenticacion.App_Parametros.RutaPlataformaServicios, AmbientesUrl.MiPaquete, 1);

				Ctrl_Compania ctrl_cia = new Ctrl_Compania(autenticacion);
				TblParametrosCia datos_cia = ctrl_cia.Consultar(Convert.ToInt32(autenticacion.Codigo_Cia));

				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				ApiKey datos_api_key = new ApiKey();
				datos_api_key.email = datos_cia.StrUsuarioEnvios;
				datos_api_key.password = datos_cia.StrClaveEnvios;

				ApiKeyResponse response_api_key = cl_envio.GenerarApiKey(url_mipaquete, datos_api_key);
				datos_cia.StrApiKey = response_api_key.APIKey;

				ctrl_cia.Actualizar(datos_cia);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public ApiKeyResponse ObtenerAuth()
		{
			try
			{
				//Obtiene la URL de mipaquete.com
				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				string url_mipaquete = clase_configuraciones.ObtenerUrl(autenticacion.App_Parametros.RutaPlataformaServicios, AmbientesUrl.MiPaquete, 1);

				ApiKeyResponse datos_acceso = new ApiKeyResponse();
				datos_acceso.URL = url_mipaquete;

				Ctrl_Compania ctrl_cia = new Ctrl_Compania(autenticacion);
				TblParametrosCia datos_cia = ctrl_cia.Consultar(Convert.ToInt32(autenticacion.Codigo_Cia));

				if (!string.IsNullOrWhiteSpace(datos_cia.StrApiKey))
					datos_acceso.APIKey = datos_cia.StrApiKey;
				else
				{
					if (string.IsNullOrWhiteSpace(datos_cia.StrUsuarioEnvios) || string.IsNullOrWhiteSpace(datos_cia.StrClaveEnvios))
						throw new ApplicationException("Debe configurar los datos de envío.");

					Cl_MiPaquete cl_envio = new Cl_MiPaquete();
					ApiKey datos_api_key = new ApiKey();
					datos_api_key.email = datos_cia.StrUsuarioEnvios;
					datos_api_key.password = datos_cia.StrClaveEnvios;

					ApiKeyResponse response_api_key = cl_envio.GenerarApiKey(datos_acceso.URL, datos_api_key);
					datos_cia.StrApiKey = response_api_key.APIKey;

					datos_cia = ctrl_cia.Actualizar(datos_cia);
				}

				datos_acceso.APIKey = datos_cia.StrApiKey;

				return datos_acceso;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Cliente mipaquete

		public CreateUser CrearCuenta(CreateUser datos_peticion)
		{
			try
			{
				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = ctrl_empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				datos_peticion.name = datos_empresa.StrEmpresa;
				datos_peticion.surname = datos_empresa.StrEmpresa;
				datos_peticion.businessName = (!string.IsNullOrWhiteSpace(datos_empresa.StrNombreComercial)) ? datos_empresa.StrNombreComercial : datos_empresa.StrEmpresa;
				datos_peticion.documentType = datos_empresa.StrTipoId;
				datos_peticion.documentNumber = datos_empresa.StrNit;
				datos_peticion.personType = (datos_empresa.IntTipoPersona == 1) ? "Natural" : "Jurídica";
				datos_peticion.salesChannel = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(autenticacion.App_Codigo));
				datos_peticion.prefix = "+57";
				datos_peticion.tyc = true;

				if (string.IsNullOrWhiteSpace(datos_empresa.StrDireccion))
					throw new ApplicationException("La empresa debe tener una dirección configurada.");
				else
					datos_peticion.address = datos_empresa.StrDireccion;

				if (string.IsNullOrWhiteSpace(datos_empresa.StrWhatsapp) && string.IsNullOrWhiteSpace(datos_empresa.StrTelefono))
					throw new ApplicationException("La empresa debe tener un número de teléfono configurado.");
				else
				{
					datos_peticion.cellPhone = (!string.IsNullOrWhiteSpace(datos_empresa.StrWhatsapp)) ? datos_empresa.StrWhatsapp : datos_empresa.StrTelefono;
					datos_peticion.cellPhone = Regex.Replace(datos_peticion.cellPhone, @"[^0-9A-Za-z ,]", "").Replace(" ", "");
				}

				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
				TblCiudades datos_ciudad = ctrl_ciudades.Consultar(datos_empresa.StrCiudad);
				datos_peticion.locationCode = string.Format("{0}{1}", datos_ciudad.StrDivipola, datos_ciudad.StrCentroPoblado);

				//Obtiene la URL de mipaquete.com
				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				string url_mipaquete = clase_configuraciones.ObtenerUrl(autenticacion.App_Parametros.RutaPlataformaServicios, AmbientesUrl.MiPaquete, 1);

				//Genera el registro de usuario en mipaquete.com
				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				CreateUser response = cl_envio.createUser(url_mipaquete, datos_peticion);

				//Obtiene los datos de la compañía
				Ctrl_Compania ctrl_cia = new Ctrl_Compania(autenticacion);
				TblParametrosCia datos_cia = ctrl_cia.Consultar(Convert.ToInt32(autenticacion.Codigo_Cia));

				//Genera el API KEY
				ApiKey datos_api_key = new ApiKey();
				datos_api_key.email = datos_peticion.email;
				datos_api_key.password = datos_peticion.password;
				ApiKeyResponse response_api_key = cl_envio.GenerarApiKey(url_mipaquete, datos_api_key);

				//Actualiza la compañía con los datos de acceso a mipaquete.com y el api key generado
				datos_cia.StrApiKey = response_api_key.APIKey;
				datos_cia.StrUsuarioEnvios = datos_peticion.email;
				datos_cia.StrClaveEnvios = datos_peticion.password;
				ctrl_cia.Actualizar(datos_cia);

				return response;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public ApiKey CuentaEnvios()
		{
			try
			{
				//Obtiene los datos de la compañía
				Ctrl_Compania ctrl_cia = new Ctrl_Compania(autenticacion);
				TblParametrosCia datos_cia = ctrl_cia.Consultar(Convert.ToInt32(autenticacion.Codigo_Cia));

				ApiKey datos_api_key = new ApiKey();
				datos_api_key.email = datos_cia.StrUsuarioEnvios;
				datos_api_key.password = datos_cia.StrClaveEnvios;

				return datos_api_key;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		public ApiKey ActualizarClaveEnvios(string clave)
		{
			try
			{
				//Obtiene los datos de la compañía
				Ctrl_Compania ctrl_cia = new Ctrl_Compania(autenticacion);
				TblParametrosCia datos_cia = ctrl_cia.Consultar(Convert.ToInt32(autenticacion.Codigo_Cia));

				ApiKey datos_api_key = new ApiKey();
				datos_api_key.email = datos_cia.StrUsuarioEnvios;
				datos_api_key.password = clave;

				//Obtiene la URL de mipaquete.com
				Cl_Configuraciones clase_configuraciones = new Cl_Configuraciones();
				string url_mipaquete = clase_configuraciones.ObtenerUrl(autenticacion.App_Parametros.RutaPlataformaServicios, AmbientesUrl.MiPaquete, 1);

				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				ApiKeyResponse response_api_key = cl_envio.GenerarApiKey(url_mipaquete, datos_api_key);

				datos_cia.StrApiKey = response_api_key.APIKey;
				datos_cia.StrClaveEnvios = clave;
				ctrl_cia.Actualizar(datos_cia);

				return datos_api_key;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Actualizar Entregas

		public List<TblEcommerceEntrega> ActualizarEntregas(Guid id_asociado, short tipo_dependencia)
		{
			List<TblEcommerceEntrega> response = new List<TblEcommerceEntrega>();
			try
			{
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(autenticacion);
				Cl_MiPaquete cl_envio = new Cl_MiPaquete();


				List<TblEcommerceEntrega> datos_entregas = ctrl_entrega.Consultar(id_asociado, tipo_dependencia);

				foreach (var item in datos_entregas)
				{
					if (!string.IsNullOrWhiteSpace(item.StrNumeroGuia))
					{
						getSendingTracking response_detalle = cl_envio.getSendingTracking(ObtenerAuth(), Convert.ToInt32(item.StrNumeroGuia));
						item.StrEstadoEnvio = response_detalle.tracking.OrderByDescending(x => x.date).FirstOrDefault().updateState;

						if (!string.IsNullOrWhiteSpace(response_detalle.guideNumber))
						{
							getSendings obj_detalle_programacion = new getSendings();
							obj_detalle_programacion.pageSize = 1;
							obj_detalle_programacion.mpCode = Convert.ToInt32(item.StrNumeroGuia);

							DateTime fecha_actual = Convert.ToDateTime(Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));
							obj_detalle_programacion.confirmationDate = new confirmationDate();
							obj_detalle_programacion.confirmationDate.init = response_detalle.tracking.OrderBy(x => x.date).FirstOrDefault().date;
							obj_detalle_programacion.confirmationDate.end = response_detalle.tracking.OrderByDescending(x => x.date).FirstOrDefault().date;

							getSendingsResponse response_detalle_completo = cl_envio.getSendings(ObtenerAuth(), obj_detalle_programacion);
							sendings detalle_programacion = response_detalle_completo.sendings.FirstOrDefault();

							item.StrGuiaTransportadora = response_detalle.guideNumber;
							item.StrPdfGuia = detalle_programacion.pdfGuide[0];
							item.StrPdfRotulo = detalle_programacion.pdfGuide[1];
						}

						TblEcommerceEntrega item_actualizado = ctrl_entrega.Actualizar(item, item.Guid);
						response.Add(item_actualizado);
					}
					else
						response.Add(item);

				}

				if (response.Count == 0)
					response = datos_entregas;


			}
			catch (Exception exception)
			{
				if (exception.Message.Contains("ApiKey no found"))
				{
					GenerarApiKey();
					ActualizarEntregas(id_asociado, tipo_dependencia);
				}
				else
					throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return response;
		}

		#endregion

		#region Cotizar Envío

		/// <summary>
		/// Realiza la cotización para el envío de productos y la almacena para realizar el proceso de programación
		/// </summary>
		/// <param name="carro_de_compras">lista de productos</param>
		/// <param name="id_asociado">IdSeguridad de la compra o el documento</param>
		/// <param name="tipo_dependencia">1: compra - 2: documento</param>
		/// <param name="ciudad_destino">código de la ciudad destino</param>
		/// <returns></returns>
		public quoteShippingResponse CotizarEnvio(List<ProductoEcommerce> carro_de_compras, Guid id_asociado, short tipo_dependencia, string ciudad_destino)
		{

			quoteShippingResponse cotizacion_respuesta = new quoteShippingResponse();

			try
			{
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
				ctrl_entrega.EliminarPorCompra(id_asociado, tipo_dependencia);

				List<quoteShipping> lista_paquetes = new List<quoteShipping>();
				quoteShipping datos_cotizacion = new quoteShipping();
				Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);
				double height = 0, width = 0, length = 0, cantidad = 0;
				decimal weight = 0, valor_comercial = 0;

				//Valores máximos y minimos
				double min_dimensiones = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMinDimensiones")), max_dimensiones = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMaxDimensiones"));
				decimal min_peso = Convert.ToDecimal(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMinPeso")), max_peso = Convert.ToDecimal(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMaxPeso"));
				decimal min_vlr_declarado = Convert.ToDecimal(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMinVlrDeclarado")), max_vlr_declarado = Convert.ToDecimal(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMaxVlrDeclarado"));

				List<TblProductos> productos = new List<TblProductos>();
				List<List<ProductoEcommerce>> productos_asociados = new List<List<ProductoEcommerce>>();
				List<ProductoEcommerce> productos_cotizacion = new List<ProductoEcommerce>();

				foreach (ProductoEcommerce item in carro_de_compras)
				{
					TblProductos datos_producto = ctrl_productos.Consultar(item.CodigoProducto);

					if (datos_producto == null)
						throw new ApplicationException(string.Format("No se encontró el producto {0}.", item.CodigoProducto));

					//VALIDA QUE EL PRODUCTO TENGA DIMENSIONES CONFIGURADAS
					if (datos_producto.IntAlto <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Alto.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntLargo <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Largo.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntAncho <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Ancho.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntPeso <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Peso.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (item.PrecioSeleccion <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Precio.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));


					//VALIDA QUE LAS DIMENSIONES SE ENCUENTREN EN EL RANGO PERMITIDO
					if (datos_producto.IntAlto > max_dimensiones)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el Alto permitido.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntLargo > max_dimensiones)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el Largo permitido.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntAncho > max_dimensiones)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el Ancho permitido.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntPeso > max_peso)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el Peso permitido.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (item.PrecioSeleccion > max_vlr_declarado)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el Valor permitido.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					//APROXIMA LAS MEDIDAS AL VALOR MINIMO PERMITIDO, CUANDO NO SE CUMPLE LA CONDICIÓN
					if (datos_producto.IntAlto < min_dimensiones)
						datos_producto.IntAlto = Convert.ToInt32(min_dimensiones);

					if (datos_producto.IntLargo < min_dimensiones)
						datos_producto.IntLargo = Convert.ToInt32(min_dimensiones);

					if (datos_producto.IntAncho < min_dimensiones)
						datos_producto.IntAncho = Convert.ToInt32(min_dimensiones);

					if (datos_producto.IntPeso < min_peso)
						datos_producto.IntPeso = Convert.ToDecimal(min_dimensiones);

					if (item.PrecioSeleccion < min_vlr_declarado)
						item.PrecioSeleccion = min_vlr_declarado;

					item.Alto = datos_producto.IntAlto;
					item.Largo = datos_producto.IntLargo;
					item.Ancho = datos_producto.IntAncho;
					item.Peso = datos_producto.IntPeso;

					double height_item = (datos_producto.IntAlto * item.CantidadProducto), width_item = (datos_producto.IntAncho * item.CantidadProducto), length_item = (datos_producto.IntLargo * item.CantidadProducto);
					decimal weight_item = (datos_producto.IntPeso * item.CantidadProducto), valor_comercial_item = (item.PrecioSeleccion * item.CantidadProducto);

					//Valida la altura del producto
					if (height_item == 0 || height_item > max_dimensiones)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con la altura permitida para el envío.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					//Valida el largo del producto
					if (length_item == 0 || length_item > max_dimensiones)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el largo permitido para el envío.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					//Valida el ancho del producto
					if (width_item == 0 || width_item > max_dimensiones)
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el ancho permitido para el envío.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					//Valida el peso del producto
					if (weight_item == 0 || weight_item > Convert.ToDecimal(max_peso))
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el peso permitido para el envío.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					//Valida el valor declarado del producto
					if (valor_comercial_item == 0 || valor_comercial_item > Convert.ToDecimal(max_vlr_declarado))
						throw new ApplicationException(string.Format("El producto {0}-{1} no cumple con el peso permitido para el envío.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					/* PARA CALCULAR DIMENSIONES DE ENVÍO
					   producto de 10x20x30cm y otro de 5x10x10cm, se suman los altos (10cm + 5cm) y se toman el ancho y profundidad mayores (20cm y 30cm). De esta forma, las medidas que quedarían son: 15x20x30cm.*/

					if (((height + datos_producto.IntAlto) >= max_dimensiones
						|| datos_producto.IntAncho >= max_dimensiones
						|| datos_producto.IntLargo >= max_dimensiones
						|| (weight + datos_producto.IntPeso) > max_peso)
						|| datos_producto.IntEmbalajeIndividual == 1)
					{

						//for (int i = 0; i < item.CantidadProducto; i++)
						//{
						datos_cotizacion = new quoteShipping();
						datos_cotizacion.height = height_item;
						datos_cotizacion.width = width_item;
						datos_cotizacion.length = length_item;
						datos_cotizacion.weight = Convert.ToDouble(Math.Ceiling(weight_item));
						datos_cotizacion.quantity = 1;
						datos_cotizacion.declaredValue = Convert.ToDouble(valor_comercial_item);
						datos_cotizacion.saleValue = Convert.ToDouble(valor_comercial_item);

						List<ProductoEcommerce> productos_cotizacion2 = new List<ProductoEcommerce>();
						productos_cotizacion2.Add(item);
						productos_asociados.Add(productos_cotizacion2);

						lista_paquetes.Add(datos_cotizacion);

						datos_producto = null;
						height_item = 0;
						weight_item = 0;
						valor_comercial_item = 0;
						//}						
					}

					if (datos_producto != null)
					{
						productos_cotizacion.Add(item);
						productos.Add(datos_producto);
					}

					//altura
					height += height_item;

					//peso
					weight += weight_item;

					//cantidad += item.CantidadProducto;
					valor_comercial += valor_comercial_item;
				}

				//ancho
				width = productos.OrderByDescending(x => x.IntAncho).FirstOrDefault().IntAncho;
				//largo
				length = productos.OrderByDescending(x => x.IntLargo).FirstOrDefault().IntLargo;

				datos_cotizacion = new quoteShipping();
				datos_cotizacion.height = height;
				datos_cotizacion.width = width;
				datos_cotizacion.length = length;
				datos_cotizacion.weight = Convert.ToDouble(Math.Ceiling(weight));
				datos_cotizacion.quantity = 1;
				datos_cotizacion.declaredValue = Convert.ToDouble(valor_comercial);
				datos_cotizacion.saleValue = Convert.ToDouble(valor_comercial);

				productos_asociados.Add(productos_cotizacion);
				lista_paquetes.Add(datos_cotizacion);

				//Obtiene el código postal de origen
				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = ctrl_empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				if (string.IsNullOrWhiteSpace(datos_empresa.StrBodegaDocEcommerce))
					throw new ApplicationException("No en econtró una bodega configurada en los Parámetros Generales.");

				Ctrl_Bodegas ctrl_bodega = new Ctrl_Bodegas(autenticacion);
				TblBodegas datos_bodega = ctrl_bodega.Consultar(datos_empresa.StrBodegaDocEcommerce);

				if (datos_bodega == null)
					throw new ApplicationException(string.Format("No se encontraron datos para la bodega {0}", datos_empresa.StrBodegaDocEcommerce));

				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
				TblCiudades datos_ciudad_envio = null;

				if (datos_bodega.TblCiudades != null)
					datos_ciudad_envio = datos_bodega.TblCiudades;
				else
					datos_ciudad_envio = ctrl_ciudades.Consultar(datos_bodega.StrCiudad);

				if (datos_ciudad_envio == null)
					throw new ApplicationException("Ciudad de origen no encontrada.");

				if (datos_ciudad_envio.StrDivipola.Equals("0"))
					throw new ApplicationException(string.Format("La ciudad de origen {0} no tiene un código Dane configurado.", datos_ciudad_envio.StrDescripcion));

				string originLocationCode = string.Format("{0}{1}", datos_ciudad_envio.StrDivipola, datos_ciudad_envio.StrCentroPoblado);
				string codigo_ciudad_destino = string.Empty;
				//Obtiene el código postal de destino.

				TblEcommerceComprador datos_comprador = null;
				TblEcommerceComprador datos_tercero = null;
				TblEcommerceDoc datos_compra = null;

				if (tipo_dependencia == 1)
				{
					//Obtiene el comprador.
					Ctrl_EcommerceDoc ctrl_ecommercedoc = new Ctrl_EcommerceDoc(autenticacion);
					datos_compra = ctrl_ecommercedoc.Consultar(id_asociado);

					if (string.IsNullOrWhiteSpace(ciudad_destino))
					{
						if (!string.IsNullOrWhiteSpace(datos_compra.StrDataComprador))
						{
							datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(datos_compra.StrDataComprador);
							codigo_ciudad_destino = datos_comprador.StrCiudad;
						}
						else
							throw new ApplicationException("No se encontró un comprador asociado.");
					}
					else
					{
						codigo_ciudad_destino = ciudad_destino;
					}
				}
				else
				{
					//Obtiene el documento.

				}

				TblCiudades datos_ciudad_destino = ctrl_ciudades.Consultar(codigo_ciudad_destino);

				if (datos_ciudad_destino == null)
					throw new ApplicationException("Ciudad Destino no encontrada o sin cobertura.");

				if (datos_ciudad_destino.StrDivipola.Equals("0"))
					throw new ApplicationException(string.Format("La ciudad de destino {0} no tiene un código Dane configurado.", datos_ciudad_destino.StrDescripcion));

				string destinyLocationCode = string.Format("{0}{1}", datos_ciudad_destino.StrDivipola, datos_ciudad_destino.StrCentroPoblado);

				//Obtiene la api key de la plataforma y cotiza el envio.
				Cl_MiPaquete cl_envio = new Cl_MiPaquete();

				List<quoteShippingResponse> lista_cotizaciones = new List<quoteShippingResponse>();
				int prioridad_envio = datos_empresa.IntPreferenciaTransportadora;

				for (int i = 0; i < lista_paquetes.Count; i++)
				{
					lista_paquetes[i].originLocationCode = originLocationCode;
					lista_paquetes[i].destinyLocationCode = destinyLocationCode;

					List<quoteShippingResponse> response = cl_envio.quoteShipping(ObtenerAuth(), lista_paquetes[i]);

					if (response != null && response.Count > 0)
					{
						quoteShippingResponse item_filtro = new quoteShippingResponse();
						/*precio: 0 - tiempo: 1  - calificacion: 2 */
						switch (prioridad_envio)
						{
							case 0:
								item_filtro = response.OrderBy(x => x.shippingCost).FirstOrDefault();
								lista_cotizaciones.Add(item_filtro);
								break;

							case 1:
								item_filtro = response.OrderBy(x => x.shippingTime).FirstOrDefault();
								lista_cotizaciones.Add(item_filtro);
								break;

							case 2:
								item_filtro = response.OrderByDescending(x => x.score).FirstOrDefault();
								lista_cotizaciones.Add(item_filtro);
								break;
						}

						if (string.IsNullOrWhiteSpace(ciudad_destino))
						{
							TblEcommerceEntrega datos_entrega = new TblEcommerceEntrega();
							datos_entrega.IdComprador = (tipo_dependencia == 1) ? ((datos_compra.GuidComprador.HasValue) ? datos_compra.GuidComprador.Value : Guid.Empty) : datos_tercero.Guid;
							datos_entrega.StrDireccionComprador = null;
							datos_entrega.IdEcommerceDoc = id_asociado;
							datos_entrega.IdTransportadora = item_filtro.deliveryCompanyId;
							datos_entrega.IntTipoDependencia = tipo_dependencia;
							datos_entrega.StrItemsAsociados = JsonConvert.SerializeObject(productos_asociados[i]);
							datos_entrega.StrTelefono = (tipo_dependencia == 1) ? datos_comprador.StrTelefono : datos_tercero.StrTelefono;
							datos_entrega.StrDireccionComprador = (tipo_dependencia == 1) ? datos_comprador.StrDireccion : datos_tercero.StrDireccion;
							datos_entrega.IntValorFlete = item_filtro.shippingCost;
							datos_entrega.StrGuiaTransportadora = string.Empty;
							datos_entrega.StrNumeroGuia = string.Empty;
							datos_entrega.DatFechaEntrega = DateTime.Now;

							double minutos = Convert.ToDouble(item_filtro.pickupTime + item_filtro.shippingTime);
							datos_entrega.DatEntregaEstimada = DateTime.Now.AddMinutes(minutos);

							ctrl_entrega.Insertar(datos_entrega);
						}

					}
					else
					{
						throw new ApplicationException("Algunos productos no pueden ser enviados a tu lugar de destino.");
					}
				}

				DateTime fecha_actual = Cl_Fecha.GetFecha();

				//Recorre la lista de transportadoras para agrupar la información
				if (lista_cotizaciones.Count > 0)
				{
					decimal tiempo_entrega = lista_cotizaciones.OrderByDescending(x => x.shippingTime).Select(x => x.shippingTime).FirstOrDefault();
					decimal costo_total = lista_cotizaciones.Sum(x => x.shippingCost);

					cotizacion_respuesta.id = lista_cotizaciones.FirstOrDefault().id;
					cotizacion_respuesta.deliveryCompanyName = lista_cotizaciones.FirstOrDefault().deliveryCompanyName;
					cotizacion_respuesta.deliveryCompanyImgUrl = lista_cotizaciones.FirstOrDefault().deliveryCompanyImgUrl;
					cotizacion_respuesta.shippingCost = costo_total;
					cotizacion_respuesta.shippingTime = tiempo_entrega;

					double minutos_entrega_estimada = Convert.ToDouble(lista_cotizaciones.FirstOrDefault().pickupTime + lista_cotizaciones.FirstOrDefault().shippingTime);
					cotizacion_respuesta.EntregaEstimada = DateTime.Now.AddMinutes(minutos_entrega_estimada).ToString(Cl_Fecha.formato_fecha_hginet);

					cotizacion_respuesta.deliveryCompanyId = lista_cotizaciones.FirstOrDefault().deliveryCompanyId;
				}

			}
			catch (Exception exception)
			{
				if (exception.Message.Contains("ApiKey no found"))
				{
					GenerarApiKey();
					CotizarEnvio(carro_de_compras, id_asociado, tipo_dependencia, ciudad_destino);
				}
				else
					throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return cotizacion_respuesta;
		}

		public List<quoteShippingResponse> CotizadorPaquetes(quoteShipping datos_cotizacion)
		{
			List<quoteShippingResponse> response = new List<quoteShippingResponse>();

			try
			{
				double min_dimensiones = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMinDimensiones")), max_dimensiones = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMaxDimensiones"));
				double min_peso = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMinPeso")), max_peso = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMaxPeso"));
				double min_vlr_declarado = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMinVlrDeclarado")), max_vlr_declarado = Convert.ToDouble(Cl_InfoConfiguracionServer.ObtenerAppSettings("EnviosMaxVlrDeclarado"));

				if (datos_cotizacion.height > max_dimensiones)
					throw new ApplicationException(string.Format("Alto máximo permitido {0}", max_dimensiones));

				if (datos_cotizacion.length > max_dimensiones)
					throw new ApplicationException(string.Format("Largo máximo permitido {0}", max_dimensiones));

				if (datos_cotizacion.width > max_dimensiones)
					throw new ApplicationException(string.Format("Ancho máximo permitido {0}", max_dimensiones));

				if (datos_cotizacion.weight > max_peso)
					throw new ApplicationException(string.Format("Peso máximo permitido {0}", max_peso));

				if (datos_cotizacion.declaredValue > max_vlr_declarado)
					throw new ApplicationException(string.Format("Valor Declarado máximo permitido {0}", max_vlr_declarado));

				//APROXIMA LAS MEDIDAS AL VALOR MINIMO PERMITIDO, CUANDO NO SE CUMPLE LA CONDICIÓN
				if (datos_cotizacion.height < min_dimensiones)
					datos_cotizacion.height = Convert.ToInt32(min_dimensiones);

				if (datos_cotizacion.length < min_dimensiones)
					datos_cotizacion.length = Convert.ToInt32(min_dimensiones);

				if (datos_cotizacion.width < min_dimensiones)
					datos_cotizacion.width = Convert.ToInt32(min_dimensiones);

				if (datos_cotizacion.weight < min_peso)
					datos_cotizacion.weight = min_dimensiones;

				if (datos_cotizacion.declaredValue < min_vlr_declarado)
					datos_cotizacion.declaredValue = min_vlr_declarado;

				datos_cotizacion.saleValue = datos_cotizacion.declaredValue;

				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
				TblCiudades datos_ciudad_origen = ctrl_ciudades.Consultar(datos_cotizacion.originLocationCode);
				datos_cotizacion.originLocationCode = string.Format("{0}{1}", datos_ciudad_origen.StrDivipola, datos_ciudad_origen.StrCentroPoblado);

				TblCiudades datos_ciudad_destino = ctrl_ciudades.Consultar(datos_cotizacion.destinyLocationCode);
				datos_cotizacion.destinyLocationCode = string.Format("{0}{1}", datos_ciudad_destino.StrDivipola, datos_ciudad_destino.StrCentroPoblado);

				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				response = cl_envio.quoteShipping(ObtenerAuth(), datos_cotizacion);

				foreach (quoteShippingResponse item in response)
				{
					double minutos_entrega_estimada = Convert.ToDouble(response.FirstOrDefault().pickupTime + response.FirstOrDefault().shippingTime);
					item.EntregaEstimada = DateTime.Now.AddMinutes(minutos_entrega_estimada).ToString(Cl_Fecha.formato_fecha_hginet);
				}

			}
			catch (Exception exception)
			{
				if (exception.Message.Contains("ApiKey no found"))
				{
					GenerarApiKey();
					CotizadorPaquetes(datos_cotizacion);
				}
				else
					throw new ApplicationException(exception.Message, exception.InnerException);
			}
			return response;
		}

		#endregion

		#region Programar Envío

		public List<TblEcommerceEntrega> ProgramarEnvio(List<TblEcommerceEntrega> lista_entregas, short tipo_dependencia, string destinatario_defecto)
		{
			List<TblEcommerceEntrega> lista_programacion = new List<TblEcommerceEntrega>();

			try
			{
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);

				//DATOS EMPRESA
				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = ctrl_empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_Transacciones ctrl_trx = new Ctrl_Transacciones(autenticacion);
				string codigo_transaccion = string.Empty;

				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(autenticacion);
				TblEcommerceDoc datos_compra = null;

				Ctrl_Bodegas ctrl_bodega = new Ctrl_Bodegas(autenticacion);
				string codigo_bodega = string.Empty;

				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
				string codigo_ciudad_destino = string.Empty;

				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				receiver datos_destinatario = new receiver();

				//DATOS DEL REMITENTE / EMPRESA
				sender datos_remitente = new sender();
				datos_remitente.name = datos_empresa.StrEmpresa;
				datos_remitente.surname = datos_empresa.StrEmpresa;

				datos_remitente.cellPhone = (!string.IsNullOrWhiteSpace(datos_empresa.StrWhatsapp)) ? datos_empresa.StrWhatsapp : datos_empresa.StrTelefono;
				datos_remitente.cellPhone = Regex.Replace(datos_remitente.cellPhone, @"[^0-9A-Za-z ,]", "").Replace(" ", "");

				datos_remitente.prefix = "+57";
				datos_remitente.email = datos_empresa.StrMail;
				datos_remitente.pickupAddress = datos_empresa.StrDireccion;
				datos_remitente.nit = datos_empresa.StrNit;
				datos_remitente.nitType = datos_empresa.StrTipoId;

				foreach (var item in lista_entregas)
				{
					TblEcommerceEntrega item_entrega = ctrl_entrega.Consultar(item.Guid);
					item_entrega.StrUsuarioDespacho = item.StrUsuarioDespacho;

					if (string.IsNullOrWhiteSpace(item_entrega.StrNumeroGuia))
					{
						decimal height = 0, width = 0, length = 0, weight = 0, valor = 0;

						if (tipo_dependencia == 1)
						{
							datos_compra = ctrl_ecommerce_doc.Consultar(item_entrega.IdEcommerceDoc);

							codigo_bodega = datos_empresa.StrBodegaDocEcommerce;
							codigo_transaccion = datos_empresa.StrTransaccionDocEcommerce;

							if (!string.IsNullOrWhiteSpace(datos_compra.StrDataComprador))
							{
								TblEcommerceComprador datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(datos_compra.StrDataComprador);
								codigo_ciudad_destino = datos_comprador.StrCiudad;

								datos_destinatario.name = datos_comprador.StrNombres;
								datos_destinatario.surname = datos_comprador.StrApellidos;
								datos_destinatario.cellPhone = datos_comprador.StrTelefono;
								datos_destinatario.prefix = "+57";
								datos_destinatario.email = datos_comprador.StrMail;
								datos_destinatario.destinationAddress = datos_comprador.StrDireccion;
								datos_destinatario.nit = datos_comprador.IntIdentificacion;
								datos_destinatario.nitType = datos_comprador.StrTipoId;
							}
							else
								throw new ApplicationException("No se encontró un comprador asociado.");

							//CALCULA LAS DIMENSIONES DEL PAQUETE
							List<ProductoEcommerce> productos_asociados = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(item.StrItemsAsociados);

							/* PARA CALCULAR DIMENSIONES DE ENVÍO
						   producto de 10x20x30cm y otro de 5x10x10cm, se suman los altos (10cm + 5cm) y se toman el ancho y profundidad mayores (20cm y 30cm). De esta forma, las medidas que quedarían son: 15x20x30cm.*/

							//ANCHO
							width = Convert.ToDecimal(productos_asociados.OrderByDescending(x => x.Ancho).FirstOrDefault().Ancho);
							//LARGO
							length = Convert.ToDecimal(productos_asociados.OrderByDescending(x => x.Largo).FirstOrDefault().Largo);
							//ALTO
							height = Convert.ToDecimal(productos_asociados.Sum(x => x.Alto));
							//PESO
							weight = Convert.ToDecimal(productos_asociados.Sum(x => x.Peso));
							//VALOR
							valor = Convert.ToDecimal(productos_asociados.Sum(x => (x.CantidadProducto * x.PrecioSeleccion)));
						}
						else
						{

						}

						//OBTIENE LA CIUDAD DE ORIGEN
						TblBodegas datos_bodega = ctrl_bodega.Consultar(datos_empresa.StrBodegaDocEcommerce);
						TblCiudades datos_ciudad_origen = ctrl_ciudades.Consultar(datos_bodega.StrCiudad);
						if (datos_ciudad_origen == null)
							throw new ApplicationException("Ciudad Destino no encontrada o sin cobertura.");
						if (datos_ciudad_origen.StrDivipola.Equals("0"))
							throw new ApplicationException(string.Format("La ciudad de destino {0} no tiene un código Dane configurado.", datos_ciudad_origen.StrDescripcion));

						//OBTIENE LA CIUDAD DE DESTINO
						TblCiudades datos_ciudad_destino = ctrl_ciudades.Consultar(datos_bodega.StrCiudad);
						if (datos_ciudad_destino == null)
							throw new ApplicationException("Ciudad Destino no encontrada o sin cobertura.");
						if (datos_ciudad_destino.StrDivipola.Equals("0"))
							throw new ApplicationException(string.Format("La ciudad de destino {0} no tiene un código Dane configurado.", datos_ciudad_destino.StrDescripcion));

						TblTransacciones datos_transaccion = ctrl_trx.Consultar(codigo_transaccion);

						createSending programacion_item = new createSending();
						programacion_item.sender = new sender();
						programacion_item.sender = datos_remitente;

						programacion_item.receiver = new receiver();
						programacion_item.receiver = datos_destinatario;

						programacion_item.productInformation = new productInformation();
						programacion_item.productInformation.quantity = 1;
						programacion_item.productInformation.width = width;
						programacion_item.productInformation.large = length;
						programacion_item.productInformation.height = height;
						programacion_item.productInformation.weight = weight;
						programacion_item.productInformation.forbiddenProduct = true;
						programacion_item.productInformation.productReference = "-";
						programacion_item.productInformation.declaredValue = valor;

						programacion_item.locate = new locate();
						programacion_item.locate.originDaneCode = string.Format("{0}{1}", datos_ciudad_origen.StrDivipola, datos_ciudad_origen.StrCentroPoblado);
						programacion_item.locate.destinyDaneCode = string.Format("{0}{1}", datos_ciudad_destino.StrDivipola, datos_ciudad_destino.StrCentroPoblado);

						programacion_item.channel = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<CodigosAplicativo>(autenticacion.App_Codigo));
						programacion_item.deliveryCompany = item_entrega.IdTransportadora;
						programacion_item.description = item_entrega.IdEcommerceDoc.ToString();
						programacion_item.comments = item_entrega.Guid.ToString();

						/*
						 "paymentType": 101, // tipo de pago 101- pago con saldo de mipaquete o 102 - Descontando el envío del recaudo realizado(aplica para pagocontraentrega)
						 "valueCollection": 0, // valor a recaudar si el envío es con modalidad de pago contraentrega, si no, se coloca 0
						 Debes enviar el valueCollection mayor a 0 y usar paymentType 101 si pagan con saldo o 102 si es para pagar del descuento del valor recaudo
						 */
						programacion_item.paymentType = 101;
						programacion_item.valueCollection = 0;

						//si desea solicitar servicio de recolección del paquete en dirección origen
						programacion_item.requestPickup = datos_transaccion.IntRecoleccionTienda;

						//valor de la venta del producto a enviar (aplica para servicio de pago contraentrega, si no se coloca 0)
						programacion_item.adminTransactionData = new adminTransactionData();
						programacion_item.adminTransactionData.saleValue = valor;

						createSendingResponse response = cl_envio.createSending(ObtenerAuth(), programacion_item);
						item_entrega.StrNumeroGuia = response.mpCode.ToString();

						getSendingTracking response_detalle = cl_envio.getSendingTracking(ObtenerAuth(), response.mpCode);
						item_entrega.StrEstadoEnvio = response_detalle.tracking.OrderByDescending(x => x.date).FirstOrDefault().updateState;

						if (!string.IsNullOrWhiteSpace(response_detalle.guideNumber))
						{
							item_entrega.StrGuiaTransportadora = response_detalle.guideNumber;

							getSendings obj_detalle_programacion = new getSendings();
							obj_detalle_programacion.pageSize = 1;
							obj_detalle_programacion.mpCode = response.mpCode;

							DateTime fecha_actual = Convert.ToDateTime(Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));
							obj_detalle_programacion.confirmationDate = new confirmationDate();
							obj_detalle_programacion.confirmationDate.init = fecha_actual;
							obj_detalle_programacion.confirmationDate.end = fecha_actual;

							getSendingsResponse response_detalle_completo = cl_envio.getSendings(ObtenerAuth(), obj_detalle_programacion);
							sendings detalle_programacion = response_detalle_completo.sendings.FirstOrDefault();

							item_entrega.StrPdfGuia = detalle_programacion.pdfGuide[0];
							item_entrega.StrPdfRotulo = detalle_programacion.pdfGuide[1];
						}

						item_entrega = ctrl_entrega.Actualizar(item_entrega, item_entrega.Guid);

						if (!string.IsNullOrWhiteSpace(item_entrega.StrGuiaTransportadora))
							NotificarEnvio(item_entrega, destinatario_defecto);

						lista_programacion.Add(item_entrega);

						if (tipo_dependencia == 1)
						{
							List<TblEcommerceEntrega> programaciones = ctrl_entrega.ConsultarPendientes(item_entrega.IdEcommerceDoc, tipo_dependencia);
							if (programaciones.Count == 0)
								datos_compra.IntEstadoPedido = (short)EstadosCompra.EnvioProgramado.GetHashCode();
							else
								datos_compra.IntEstadoPedido = (short)EstadosCompra.ProcesandoEnvio.GetHashCode();

							ctrl_ecommerce_doc.Actualizar(datos_compra);
						}

					}
				}


			}
			catch (Exception exception)
			{
				if (exception.Message.Contains("ApiKey no found"))
				{
					GenerarApiKey();
					ProgramarEnvio(lista_entregas, tipo_dependencia, destinatario_defecto);
				}
				else
					throw new ApplicationException(exception.Message, exception.InnerException);
			}
			return lista_programacion;
		}

		/// <summary>
		/// Actualiza el estado del pedido con tipo de entrega 1 (recoger tienda).
		/// </summary>
		/// <param name="id_asociado">IdSeguridad de la compra o el documento</param>
		/// <param name="tipo_dependencia">1: compra - 2: documento</param>
		/// <param name="id_usuario">guid del comprador que realiza la actualización (tipo_dependencia -> 1: comprador administrador (TblEcommerceComprador) - 2: usuario (TblUsuarios) </param>
		/// <param name="ruta_tienda"></param>
		public TblEcommerceEntrega ProgramarRecogerTienda(string destinatario_defecto, Guid id_asociado, short tipo_dependencia, Guid id_usuario)
		{
			try
			{
				TblEcommerceEntrega datos_entrega = null;
				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas tbl_empresas = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				if (tipo_dependencia == 1)
				{
					Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(autenticacion);
					TblEcommerceDoc documento_ecommerce = ctrl_ecommerce_doc.Consultar(id_asociado);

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
						tabla_detalles_html = ctrl_ecommerce_doc.TablaDetallesPedido(carro_de_compras);
					}

					string ruta_plantilla_html_cliente = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_notificacion_estado_pedido_hgi_store.html");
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

							string detalles_estado = string.Empty;

							Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
							datos_entrega = ctrl_entrega.Consultar(documento_ecommerce.Guid, 1).FirstOrDefault();

							if (documento_ecommerce.IntEstadoPedido == EstadosCompra.PagoAprobado.GetHashCode())
							{
								documento_ecommerce.IntEstadoPedido = (short)EstadosCompra.DisponibleParaRecoger.GetHashCode();

								Ctrl_Bodegas ctrl_bodegas = new Ctrl_Bodegas(autenticacion);
								TblBodegas tbl_bodega = ctrl_bodegas.Consultar(tbl_empresas.StrBodegaDocEcommerce);

								detalles_estado = "Te invitamos a acercarte a <label style=\"font-weight: bolder;\">" + tbl_bodega.StrDireccion + "</label> para reclamar tu pedido.";
								contenido_html = contenido_html.Replace("{DetallesEstadoPedido}", detalles_estado);
							}
							else if (documento_ecommerce.IntEstadoPedido == EstadosCompra.DisponibleParaRecoger.GetHashCode())
							{
								documento_ecommerce.IntEstadoPedido = (short)EstadosCompra.PedidoEntregado.GetHashCode();
								datos_entrega.DatFechaEntrega = Cl_Fecha.GetFecha();

								detalles_estado = "<label style=\"font-weight: bolder;\">¡Tu Pedido ha sido entregado exitosamente!</label>";
								contenido_html = contenido_html.Replace("{DetallesEstadoPedido}", detalles_estado);
							}

							contenido_html = contenido_html.Replace("{EstadoPedido}", Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(documento_ecommerce.IntEstadoPedido)));
							contenido_html = contenido_html.Replace("{DetallesEstadoPedido}", detalles_estado);
							contenido_html = contenido_html.Replace("{NombreEmpresa}", tbl_empresas.StrEmpresa);
							contenido_html = contenido_html.Replace("{LineaAtencionCliente}", (!string.IsNullOrWhiteSpace(tbl_empresas.StrWhatsapp)) ? tbl_empresas.StrWhatsapp : tbl_empresas.StrTelefono);

							if (lista_destinatario.Count > 0)
							{
								Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);
								ctrl_mail.Enviar(tbl_empresas.IntIdEmpresa, tbl_empresas.StrNit, "Actualización estado de tu pedido", contenido_html, string.Empty, lista_destinatario, null, true, destinatario_defecto, CodigosAplicativo.HGIEcommerce);
							}

							if (id_usuario != Guid.Empty)
								datos_entrega.StrUsuarioDespacho = id_usuario;

							datos_entrega.StrEstadoEnvio = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<EstadosCompra>(documento_ecommerce.IntEstadoPedido));
							datos_entrega = ctrl_entrega.Actualizar(datos_entrega, datos_entrega.Guid);

							ctrl_ecommerce_doc.Actualizar(documento_ecommerce);

						}
					}

				}
				else
				{
				}

				return datos_entrega;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Cancelar Envío
		public TblEcommerceEntrega CancelarEnvio(Guid id_entrega, short tipo_dependencia, Guid id_usuario)
		{
			TblEcommerceEntrega datos_entrega = new TblEcommerceEntrega();
			try
			{
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
				datos_entrega = ctrl_entrega.Consultar(id_entrega);

				Cl_MiPaquete cl_envio = new Cl_MiPaquete();

				cancelSending objeto_cancelar = new cancelSending();
				objeto_cancelar.mpCode = Convert.ToInt32(datos_entrega.StrNumeroGuia);

				cancelSendingResponse response_detalle_completo = cl_envio.cancelSending(ObtenerAuth(), objeto_cancelar);

				if (response_detalle_completo != null)
				{
					datos_entrega.StrNumeroGuia = string.Empty;
					datos_entrega.StrGuiaTransportadora = string.Empty;
					datos_entrega.StrPdfGuia = null;
					datos_entrega.StrPdfRotulo = null;
					datos_entrega.StrUsuarioDespacho = id_usuario;
					datos_entrega.StrEstadoEnvio = null;
					ctrl_entrega.Actualizar(datos_entrega, id_entrega);

					if (tipo_dependencia == 1)
					{
						Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(autenticacion);
						TblEcommerceDoc ecommerce_doc = ctrl_ecommerce_doc.Consultar(datos_entrega.IdEcommerceDoc);

						ecommerce_doc.IntEstadoPedido = Convert.ToInt16(EstadosCompra.PagoAprobado.GetHashCode());
						ctrl_ecommerce_doc.Actualizar(ecommerce_doc);
					}

				}

			}
			catch (Exception exception)
			{
				if (exception.Message.Contains("ApiKey no found"))
				{
					GenerarApiKey();
					CancelarEnvio(id_entrega, tipo_dependencia, id_usuario);
				}
				else
					throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return datos_entrega;
		}
		#endregion

		#region Reprogramar Envío

		public List<TblEcommerceEntrega> ReprogramarEnvio(Guid id_entrega, short tipo_dependencia, Guid id_usuario, string destinatario_defecto)
		{
			try
			{
				TblEcommerceEntrega datos_entrega = CancelarEnvio(id_entrega, tipo_dependencia, id_usuario);

				List<TblEcommerceEntrega> lista_entregas = new List<TblEcommerceEntrega>();
				datos_entrega.StrUsuarioDespacho = id_usuario;
				lista_entregas.Add(datos_entrega);

				List<TblEcommerceEntrega> datos_retorno = ProgramarEnvio(lista_entregas, tipo_dependencia, destinatario_defecto);

				return datos_retorno;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

		#region Actualizar Envio (TblEntrega)

		/// <summary>
		/// Valida si la entrega ya cuenta con información de la transportadora
		/// </summary>
		/// <param name="id_entrega"></param>
		/// <param name="tipo_dependencia"></param>
		/// <param name="id_usuario"></param>
		/// <returns></returns>
		public TblEcommerceEntrega ValidarProgramacionEnvio(Guid id_entrega, short tipo_dependencia, Guid id_usuario, string destinatario_defecto)
		{
			TblEcommerceEntrega datos_entrega = new TblEcommerceEntrega();
			try
			{
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);
				datos_entrega = ctrl_entrega.Consultar(id_entrega);

				if (datos_entrega == null)
					throw new ApplicationException("Entrega no encontrada.");

				if (string.IsNullOrWhiteSpace(datos_entrega.StrNumeroGuia))
					throw new ApplicationException("Entrega no programada.");

				Cl_MiPaquete cl_envio = new Cl_MiPaquete();

				getSendingTracking response_detalle = cl_envio.getSendingTracking(ObtenerAuth(), Convert.ToInt32(datos_entrega.StrNumeroGuia));
				datos_entrega.StrEstadoEnvio = response_detalle.tracking.OrderByDescending(x => x.date).FirstOrDefault().updateState;

				if (!string.IsNullOrWhiteSpace(response_detalle.guideNumber))
				{
					getSendings obj_detalle_programacion = new getSendings();
					obj_detalle_programacion.pageSize = 1;
					obj_detalle_programacion.mpCode = Convert.ToInt32(datos_entrega.StrNumeroGuia);

					DateTime fecha_actual = Convert.ToDateTime(Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));
					obj_detalle_programacion.confirmationDate = new confirmationDate();
					obj_detalle_programacion.confirmationDate.init = response_detalle.tracking.OrderBy(x => x.date).FirstOrDefault().date;
					obj_detalle_programacion.confirmationDate.end = response_detalle.tracking.OrderByDescending(x => x.date).FirstOrDefault().date;

					getSendingsResponse response_detalle_completo = cl_envio.getSendings(ObtenerAuth(), obj_detalle_programacion);
					sendings detalle_programacion = response_detalle_completo.sendings.FirstOrDefault();

					datos_entrega.StrGuiaTransportadora = response_detalle.guideNumber;
					datos_entrega.StrPdfGuia = detalle_programacion.pdfGuide[0];
					datos_entrega.StrPdfRotulo = detalle_programacion.pdfGuide[1];
				}

				if (id_usuario != Guid.Empty)
					datos_entrega.StrUsuarioDespacho = id_usuario;

				datos_entrega = ctrl_entrega.Actualizar(datos_entrega, datos_entrega.Guid);

				if (!string.IsNullOrWhiteSpace(datos_entrega.StrGuiaTransportadora))
				{
					if (!string.IsNullOrWhiteSpace(destinatario_defecto))
						NotificarEnvio(datos_entrega, destinatario_defecto);
				}


				if (tipo_dependencia == 1)
				{
					Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(autenticacion);
					TblEcommerceDoc datos_compra = ctrl_ecommerce_doc.Consultar(datos_entrega.IdEcommerceDoc);

					List<TblEcommerceEntrega> programaciones = ctrl_entrega.ConsultarPendientes(datos_entrega.IdEcommerceDoc, tipo_dependencia);
					if (programaciones.Count == 0)
						datos_compra.IntEstadoPedido = (short)EstadosCompra.EnvioProgramado.GetHashCode();
					else
						datos_compra.IntEstadoPedido = (short)EstadosCompra.ProcesandoEnvio.GetHashCode();

					ctrl_ecommerce_doc.Actualizar(datos_compra);
				}
			}
			catch (Exception exception)
			{
				if (exception.Message.Contains("ApiKey no found"))
				{
					GenerarApiKey();
					ValidarProgramacionEnvio(id_entrega, tipo_dependencia, id_usuario, destinatario_defecto);
				}
				else
					throw new ApplicationException(exception.Message, exception.InnerException);
			}
			return datos_entrega;
		}

		#endregion

		#region Notificaciones

		public TblEcommerceEntrega NotificarEnvio(TblEcommerceEntrega datos_entrega, string destinatario_defecto)
		{
			try
			{
				Ctrl_EcommerceDoc ctrl_ecommerce_doc = new Ctrl_EcommerceDoc(autenticacion);
				Ctrl_EcommerceEntrega ctrl_entrega = new Ctrl_EcommerceEntrega(autenticacion);

				Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
				TblEmpresas tbl_empresas = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				List<ProductoEcommerce> carro_de_compras = null;
				if (!string.IsNullOrWhiteSpace(datos_entrega.StrItemsAsociados))
					carro_de_compras = JsonConvert.DeserializeObject<List<ProductoEcommerce>>(datos_entrega.StrItemsAsociados);

				string tabla_detalles_html = string.Empty;

				if (carro_de_compras != null)
					tabla_detalles_html = ctrl_ecommerce_doc.TablaDetallesPedido(carro_de_compras);

				string ruta_plantilla_html_cliente = string.Format("{0}{1}", Cl_Directorio.ObtenerDirectorioRaiz(), "AppEmails\\plantilla_notificacion_estado_pedido_hgi_store.html");
				ruta_plantilla_html_cliente = string.Format("{0}", ruta_plantilla_html_cliente);

				if (!string.IsNullOrWhiteSpace(ruta_plantilla_html_cliente))
				{
					FileInfo file = new FileInfo(ruta_plantilla_html_cliente);

					string contenido_html = file.OpenText().ReadToEnd();

					string email_cliente = string.Empty, nombre_cliente = string.Empty, numero_pedido = string.Empty, fecha_pago_pedido = string.Empty, forma_pago_pedido = string.Empty;

					if (file != null)
					{
						//Entrega asociada a una compra.
						if (datos_entrega.IntTipoDependencia == 1)
						{
							TblEcommerceDoc documento_ecommerce = ctrl_ecommerce_doc.Consultar(datos_entrega.IdEcommerceDoc);
							numero_pedido = (documento_ecommerce.GuidDocumento.HasValue) ? documento_ecommerce.IntDocumento.ToString() : "-";

							TblEcommerceComprador datos_comprador = null;
							if (!string.IsNullOrWhiteSpace(documento_ecommerce.StrDataComprador))
								datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(documento_ecommerce.StrDataComprador);

							if (datos_comprador != null)
							{
								nombre_cliente = string.Format("{0} {1}", datos_comprador.StrNombres, datos_comprador.StrApellidos);
								email_cliente = datos_comprador.StrMail;
							}

							TblPasarelaPagosPI datos_pago = null;
							if (!string.IsNullOrWhiteSpace(documento_ecommerce.StrDataPagoE))
								datos_pago = JsonConvert.DeserializeObject<TblPasarelaPagosPI>(documento_ecommerce.StrDataPagoE);

							if (datos_pago != null)
							{
								fecha_pago_pedido = datos_pago.DatFechaRegistro.ToString("yyyy-MM-dd");
								forma_pago_pedido = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<FormasPago>(datos_pago.IntPagoFormaPago));
							}
							else
							{
								fecha_pago_pedido = "-";
								forma_pago_pedido = "-";
							}
						}

						decimal valor_entrega = datos_entrega.IntValorFlete;
						foreach (var item in carro_de_compras)
						{
							valor_entrega += (item.CantidadProducto * item.PrecioSeleccion);
						}

						List<DestinatarioEmail> lista_destinatario = new List<DestinatarioEmail>();
						DestinatarioEmail destinatario = new DestinatarioEmail();
						destinatario.Email = email_cliente;
						destinatario.Nombre = nombre_cliente;
						destinatario.Tipo = TipoDestinatario.Para;
						lista_destinatario.Add(destinatario);

						contenido_html = contenido_html.Replace("{NombreCompletoCliente}", nombre_cliente);
						contenido_html = contenido_html.Replace("{NumeroPedido}", numero_pedido);
						contenido_html = contenido_html.Replace("{ValorPedido}", valor_entrega.ToString("#,##0"));
						contenido_html = contenido_html.Replace("{FechaPagoPedido}", fecha_pago_pedido);
						contenido_html = contenido_html.Replace("{FormaPagoPedido}", forma_pago_pedido);
						contenido_html = contenido_html.Replace("{EstadoPedido}", datos_entrega.StrEstadoEnvio);
						contenido_html = contenido_html.Replace("{NombreEmpresa}", tbl_empresas.StrEmpresa);
						contenido_html = contenido_html.Replace("{LineaAtencionCliente}", (!string.IsNullOrWhiteSpace(tbl_empresas.StrWhatsapp)) ? tbl_empresas.StrWhatsapp : tbl_empresas.StrTelefono);

						if (!string.IsNullOrWhiteSpace(tabla_detalles_html))
							contenido_html = contenido_html.Replace("{DetallesPedido}", tabla_detalles_html);
						else
							contenido_html = contenido_html.Replace("{DetallesPedido}", string.Empty);

						string html_detalle_estado = string.Empty;
						Ctrl_Transportadoras ctrl_transportadoras = new Ctrl_Transportadoras(autenticacion);
						TblTransportadoras datos_transportadoras = ctrl_transportadoras.Consultar(datos_entrega.IdTransportadora);

						if (datos_transportadoras != null)
						{
							html_detalle_estado += "<label style=\"font-weight:bolder;\">Detalles de Envío:</label><br />";
							html_detalle_estado += "<label style=\"font-weight:bolder;\">Transportadora: </label>" + datos_transportadoras.StrNombre + "<br />";
							html_detalle_estado += "<label style=\"font-weight:bolder;\">Número Envío: </label>" + datos_entrega.StrNumeroGuia + "<br />";
							html_detalle_estado += "<label style=\"font-weight:bolder;\">Número Guía: </label>" + datos_entrega.StrGuiaTransportadora + "<br />";
						}

						contenido_html = contenido_html.Replace("{DetallesEstadoPedido}", html_detalle_estado);

						if (lista_destinatario.Count > 0)
						{
							Ctrl_Mail ctrl_mail = new Ctrl_Mail(autenticacion);
							ctrl_mail.Enviar(tbl_empresas.IntIdEmpresa, tbl_empresas.StrNit, "Detalles envío de tu pedido", contenido_html, string.Empty, lista_destinatario, null, true, destinatario_defecto, CodigosAplicativo.HGIEcommerce);
						}

					}
				}

				return datos_entrega;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

	}
}
