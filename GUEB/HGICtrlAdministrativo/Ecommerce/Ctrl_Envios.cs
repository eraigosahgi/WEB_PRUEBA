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
	public class Ctrl_Envios : BaseObject<TblEcommerceEntrega>
	{
		#region Constructores
		public Ctrl_Envios(ModeloAutenticacion autenticacion) : base(autenticacion) { }
		#endregion

		#region Consultar

		public List<TblEcommerceEntrega> Consultar(Guid id_asociado, short tipo_dependencia)
		{
			var datos = (from item in context.TblEcommerceEntrega
						 where item.IdEcommerceDoc == id_asociado
						 && item.IntTipoDependencia == tipo_dependencia
						 select item).ToList();

			return datos;
		}

		#endregion

		#region Insertar

		public TblEcommerceEntrega Insertar(TblEcommerceEntrega objeto)
		{
			TblEcommerceEntrega objeto_retorno = null;

			try
			{
				objeto.Guid = Guid.NewGuid();

				objeto_retorno = this.Add(objeto);
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}

			return objeto_retorno;
		}

		#endregion

		#region Eliminar

		public bool EliminarPorCompra(Guid id_asociado, short tipo_dependencia)
		{
			TblTransportadoras objeto_retorno = null;
			try
			{
				List<TblEcommerceEntrega> datos = Consultar(id_asociado, tipo_dependencia);

				foreach (var item in datos)
				{
					this.Delete(item);
				}
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);
			}

			return true;
		}

		#endregion

		#region Cotizar Envío

		/// <summary>
		/// lista de productos seleccionados
		/// </summary>
		/// <param name="carro_de_compras"></param>
		/// <param name="id_asociado"></param>
		/// <param name="tipo_dependencia"></param>
		/// <returns></returns>
		public quoteShippingResponse CotizarEnvio(List<ProductoEcommerce> carro_de_compras, Guid id_asociado, short tipo_dependencia, string ciudad_destino)
		{
			try
			{
				EliminarPorCompra(id_asociado, tipo_dependencia);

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

				Ctrl_Bodegas ctrl_bodega = new Ctrl_Bodegas(autenticacion);
				TblBodegas datos_bodega = ctrl_bodega.Consultar(datos_empresa.StrBodegaDocEcommerce);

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

					List<quoteShippingResponse> response = cl_envio.quoteShipping(Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios"), lista_paquetes[i]);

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
								item_filtro = response.OrderBy(x => x.score).FirstOrDefault();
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
							datos_entrega.DatEntregaEstimada = DateTime.Now;
							Insertar(datos_entrega);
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

		public List<quoteShippingResponse> CotizadorPaquetes(quoteShipping datos_cotizacion)
		{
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
				List<quoteShippingResponse> response = cl_envio.quoteShipping(Cl_InfoConfiguracionServer.ObtenerAppSettings("RutaPlataformaServicios"), datos_cotizacion);

				return response;

			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}

		#endregion


		#region Programar Envío

		#endregion

	}
}
