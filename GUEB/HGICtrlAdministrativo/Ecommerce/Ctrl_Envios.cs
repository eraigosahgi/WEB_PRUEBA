using HGICtrlAdministrativo.Ecommerce;
using HGICtrlAdministrativo.Productos;
using HGICtrlGeneral;
using HGICtrlGeneral.Localizacion;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos.Envios;
using HGIData.ControllerSql;
using HGIData.Modelo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGICtrlAdministrativo.Productos.Ctrl_Productos;

namespace HGICtrlAdministrativo
{
	public class Ctrl_Envios : BaseObject<TblProductos>
	{
		#region Constructores
		public Ctrl_Envios(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion


		#region Cotizar Envío

		public quoteShippingResponse CotizarEnvio(List<ProductoEcommerce> carro_de_compras, Guid id_asociado, int tipo_dependencia)
		{
			try
			{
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

				foreach (ProductoEcommerce item in carro_de_compras)
				{
					TblProductos datos_producto = ctrl_productos.Consultar(item.CodigoProducto);


					if (datos_producto.IntAlto <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Alto.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntLargo <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Largo.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntAncho <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Ancho.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

					if (datos_producto.IntPeso <= 0)
						throw new ApplicationException(string.Format("El producto {0}-{1} debe tener configurado el Peso.", datos_producto.StrIdProducto, datos_producto.StrDescripcion));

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
						datos_cotizacion = new quoteShipping();
						datos_cotizacion.height = height_item;
						datos_cotizacion.width = width_item;
						datos_cotizacion.length = length_item;
						datos_cotizacion.weight = Convert.ToDouble(Math.Ceiling(weight_item));
						datos_cotizacion.quantity = 1;
						datos_cotizacion.declaredValue = Convert.ToDouble(valor_comercial_item);
						datos_cotizacion.saleValue = Convert.ToDouble(valor_comercial_item);

						lista_paquetes.Add(datos_cotizacion);

						datos_producto = null;
						height_item = 0;
						weight_item = 0;
						valor_comercial_item = 0;
					}

					if (datos_producto != null)
						productos.Add(datos_producto);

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

				lista_paquetes.Add(datos_cotizacion);

				//Obtiene el código postal de origen
				Ctrl_Empresas ctrl_empresas = new Ctrl_Empresas(autenticacion);
				TblEmpresas datos_empresa = ctrl_empresas.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

				Ctrl_Bodegas ctrl_bodega = new Ctrl_Bodegas(autenticacion);
				TblBodegas datos_bodega = ctrl_bodega.Consultar(datos_empresa.StrBodegaDocEcommerce);

				Ctrl_Ciudades ctrl_ciudades = new Ctrl_Ciudades(autenticacion);
				TblCiudades datos_ciudad_envio = null;

				if (datos_bodega.TblCiudades != null)
					datos_ciudad_envio = datos_bodega.TblCiudades;
				else
					datos_ciudad_envio = ctrl_ciudades.Consultar(datos_bodega.StrCiudad);

				if (datos_ciudad_envio == null)
					throw new ApplicationException("Ciudad Origen no encontrada.");

				string originLocationCode = string.Format("{0}{1}", datos_ciudad_envio.StrDivipola, datos_ciudad_envio.StrCentroPoblado);
				string codigo_ciudad = string.Empty;
				//Obtiene el código postal de destino.

				if (tipo_dependencia == 1)
				{
					//Obtiene el comprador.
					Ctrl_EcommerceDoc ctrl_ecommercedoc = new Ctrl_EcommerceDoc(autenticacion);
					TblEcommerceDoc datos_compra = ctrl_ecommercedoc.Consultar(id_asociado);

					TblEcommerceComprador datos_comprador = null;
					if (!string.IsNullOrWhiteSpace(datos_compra.StrDataComprador))
					{
						datos_comprador = JsonConvert.DeserializeObject<TblEcommerceComprador>(datos_compra.StrDataComprador);
						codigo_ciudad = datos_comprador.StrCiudad;
					}
					else
						throw new ApplicationException("No se encontró un comprador asociado.");
				}
				else
				{
					//Obtiene el documento.

				}





				TblCiudades datos_ciudad_destino = ctrl_ciudades.Consultar(codigo_ciudad);

				if (datos_ciudad_destino == null)
					throw new ApplicationException("Ciudad Destino no encontrada o sin cobertura.");

				string destinyLocationCode = string.Format("{0}{1}", datos_ciudad_envio.StrDivipola, datos_ciudad_envio.StrCentroPoblado);

				//Obtiene la api key de la plataforma y cotiza el envio.
				Cl_MiPaquete cl_envio = new Cl_MiPaquete();
				ApiKeyResponse api_key = cl_envio.GenerarApiKey(Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios"));

				List<quoteShippingResponse> lista_cotizaciones = new List<quoteShippingResponse>();
				int prioridad_envio = datos_empresa.IntPreferenciaTransportadora;

				foreach (quoteShipping item in lista_paquetes)
				{
					item.originLocationCode = originLocationCode;
					item.destinyLocationCode = destinyLocationCode;

					List<quoteShippingResponse> response = cl_envio.quoteShipping(api_key, item);

					if (response != null)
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
								item_filtro = response.OrderBy(x => x.score).FirstOrDefault();
								lista_cotizaciones.Add(item_filtro);
								break;
						}
					}
					else
					{
						throw new ApplicationException("Algunos productos no pueden ser enviados a tu lugar de destino.");
					}
				}

				DateTime fecha_actual = Cl_Fecha.GetFecha();

				//Recorre la lista de transportadoras para agrupar la información
				quoteShippingResponse cotizacion_respuesta = new quoteShippingResponse();

				decimal tiempo_entrega = lista_cotizaciones.OrderByDescending(x => x.shippingTime).Select(x => x.shippingTime).FirstOrDefault();
				decimal costo_total = lista_cotizaciones.Sum(x => x.shippingCost);

				cotizacion_respuesta.id = lista_cotizaciones.FirstOrDefault().id;
				cotizacion_respuesta.deliveryCompanyName = lista_cotizaciones.FirstOrDefault().deliveryCompanyName;
				cotizacion_respuesta.deliveryCompanyImgUrl = lista_cotizaciones.FirstOrDefault().deliveryCompanyImgUrl;
				cotizacion_respuesta.shippingCost = costo_total;
				cotizacion_respuesta.shippingTime = tiempo_entrega;
				cotizacion_respuesta.EntregaEstimada = fecha_actual.AddMinutes(Convert.ToDouble(tiempo_entrega)).ToString(Cl_Fecha.formato_fecha_hginet);
				cotizacion_respuesta.deliveryCompanyId = lista_cotizaciones.FirstOrDefault().deliveryCompanyId;

				return cotizacion_respuesta;
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion

	}
}
