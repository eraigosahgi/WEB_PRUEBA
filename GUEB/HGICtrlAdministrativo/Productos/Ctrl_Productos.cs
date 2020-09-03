using HGIData.ControllerSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HGIData.Modelo;
using HGICtrlUtilidades;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral;
using HGICtrlAdministrativo.Movimientos;
using HGICtrlUtilidades.Funciones;

namespace HGICtrlAdministrativo.Productos
{
	public class Ctrl_Productos : BaseObject<TblProductos>
	{

		#region Constructores 

		public Ctrl_Productos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

		#region Consultar

		/// <summary>
		/// Obtiene todos los datos
		/// </summary>
		/// <returns>objetos</returns>
		public List<TblProductos> Consultar()
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblProductos.AsNoTracking()
						 select item).ToList();

			return datos;
		}

		/// <summary>
		/// Otiene todos los datos paginados
		/// </summary>
		/// <param name="desde"></param>
		/// <param name="hasta"></param>
		/// <returns></returns>
		public List<TblProductos> ConsultarConPaginacion(int desde, int hasta)
		{
			context.Configuration.LazyLoadingEnabled = false;
			var datos = (from item in context.TblProductos.AsNoTracking()
						 select item).OrderBy(x => x.StrIdProducto).Skip(desde).Take(hasta).ToList();

			return datos;
		}


		/// <summary>
		/// Obtiene datos por código
		/// </summary>
		/// <param name="codigo">código</param>
		/// <returns>objeto</returns>
		public TblProductos Consultar(string codigo)
		{
			if (string.IsNullOrEmpty(codigo))
				throw new ApplicationException("No se encontró el código.");

			var datos = (from item in context.TblProductos
						.Include("TblPresentacion")
						 where item.StrIdProducto.Equals(codigo)
						 select item).FirstOrDefault();

			return datos;
		}

		public object ConsultarEcommerce(string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0)
		{
			try
			{
				List<TblProductos> datos_retorno = new List<TblProductos>();

				TblTransacciones transaccion = new TblTransacciones();
				//Obtiene la transacción configurada en los parametros cia para ecommerce, para obtener el valor del producto aplicando descuentos.

				Ctrl_Compania ctrl_param_cia = new Ctrl_Compania(autenticacion);
				TblParametrosCia datos_cia = ctrl_param_cia.Consultar(1);

				string codigo_transaccion = string.Empty;

				if (!string.IsNullOrEmpty(datos_cia.StrTransaccionDoc))
					codigo_transaccion = datos_cia.StrTransaccionDoc;
				else
					throw new ApplicationException("No se encontró una transacción configurada para el usuario en los parámetros de la compañía.");

				Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
				transaccion = ctrl_transaccion.Consultar(codigo_transaccion);

				if (transaccion == null)
					throw new ApplicationException(string.Format("No se encontró la transacción {0}.", codigo_transaccion));


				List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, ',');
				List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, ',');
				List<string> codigos_parametros1 = Cl_Coleccion.ConvertirLista(codigo_parametro1, ',');

				Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);

				string filtro = string.Empty;

				if (orden_datos == 1)
					filtro = "x => x.StrIdProducto";
				else if (orden_datos == 2)
					filtro = "x => x.StrDescripcion";
				else if (orden_datos == 3)
					filtro = "x => x.IntPrecio1";



				//Construye la lista de categorias, incluyendo las dependencias
				if (!codigo_categoria.Equals("*"))
				{
					Ctrl_Categorias clase_categorias = new Ctrl_Categorias(autenticacion);
					List<string> categorias_adicionales = new List<string>();

					foreach (var item in codigos_categorias)
					{
						IEnumerable<TblCategoriasProd> dependencias = clase_categorias.ConsultarDependencias(item);
						categorias_adicionales.AddRange(dependencias.Select(x => x.StrIdCategoria));
					}

					codigos_categorias.AddRange(categorias_adicionales);
					codigos_categorias = codigos_categorias.Distinct().ToList();
				}

				IEnumerable<TblProductos> productos = (from producto in context.TblProductos
													   join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
													   join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
													   where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
													   && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
													   && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
													   && (codigos_parametros1.Contains(parametro1.StrIdPParametro1) || codigo_parametro1.Equals("*"))
													   && ((tipo_filtro == 1) ? producto.StrIdProducto.Contains(texto_filtro) : (tipo_filtro == 2) ? producto.StrDescripcion.Contains(texto_filtro) : producto.StrIdProducto != null)
													   select producto).Distinct().OrderBy(x => x.StrIdProducto).Skip(cantidad_omision).Take(cantidad_registros).ToList();

				List<TblProductos> productos_filtro = new List<TblProductos>();

				// validación para filtros del tipo  (1020&1021&999 donde el producto esté en todas las categorías indicadas
				if (codigo_categoria.Contains("&") && codigo_categoria.Contains("("))
				{
					codigo_categoria = "(" + String.Join("&", codigos_categorias.OrderBy(x => x).Select(x => x));

					foreach (TblProductos item in productos)
					{
						string categorias = "(" + String.Join("&", item.TblProductosXCategoria.Where(x => x.IntValor == true).OrderBy(x => x.StrCategoria).Select(x => x.StrCategoria));

						if (codigo_categoria.Equals(categorias))
							productos_filtro.Add(item);
					}
					//añade los productos filtrados por las categorías a la lista de productos principal.
					productos = productos_filtro;
				}


				#region Imagenes
				Ctrl_Imagenes _imagenes = new Ctrl_Imagenes(autenticacion);

				List<TblImagenes> lista_imagenes = _imagenes.ConsultarPorTablayCodigo("TblProductos", codigo_producto);

				string ruta_publica = "";
				if (lista_imagenes != null)
				{
					ruta_publica = Cl_Dms.ObtenerUrl(ip_imagenes, autenticacion.Empresa_Identificacion, "1", 1, Cl_Dms.DmsTipo.ProductoImagen);
				}
				#endregion


				var respuesta = productos.Select(item => new
				{
					CodigoProducto = item.StrIdProducto,
					DescripcionProducto = item.StrDescripcion,
					CodigoUnidadPrincipal = item.StrUnidad,
					PorcentajeIva = (item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0,
					ValorIva = (item.IntPrecio1 * ((item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0)),
					PrecioBase = item.IntPrecio1,
					PrecioProducto = (transaccion.IntIvaIncluido == 0) ? item.IntPrecio1 + (item.IntPrecio1 * ((item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0)) : item.IntPrecio1,
					ValorDescuento = 0,
					ImagenPresentacion = string.Empty,
					item.IdSeguridad,
					DescrcipcionCorta=item.StrDescripcionCorta,
					#region Imagenes
					imagenes = _imagenes.ConsultarPorTablayCodigo("TblProductos", item.StrIdProducto).Select(d => new
					{
						d.IntOrden,
						imagen = Cl_Archivos.ValidarExistenciaArchivoUrl(string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad)) ? string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad) : string.Empty
					})
					#endregion
				});


				if (filtra_precios)
					respuesta = respuesta.Where(x => x.PrecioProducto >= menor_precio && x.PrecioProducto <= mayor_precio).ToList();

				return respuesta;
			}
			catch (Exception excepcion)
			{
				throw new ApplicationException(excepcion.Message, excepcion.InnerException);
			}
		}

		private decimal CalcularPrecio(decimal precio_base, decimal iva)
		{
			if (iva == 0)
				return precio_base;
			else
				return precio_base + (precio_base * iva);
		}

		#endregion

		/// <summary>
		/// Crear
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblProductos Insertar(TblProductos objeto)
		{
			TblProductos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				objeto.StrUndCompra = "0";
				objeto.StrProveedor = "0";
				objeto.StrMoneda = "0";
				objeto.StrLinea = "0";
				objeto.StrGrupo = "0";
				objeto.StrClase = "0";
				objeto.StrTipo = "0";
				objeto.IntVigente = 1;
				objeto.StrCodAlterno = objeto.StrIdProducto;
				objeto.StrProductoPpal = objeto.StrIdProducto;
				objeto.StrUndCompra = objeto.StrUnidad;
				objeto.StrOrden = objeto.StrIdProducto;
				objeto.StrPParametro1 = "0";
				objeto.StrPParametro2 = "0";
				objeto.StrPParametro3 = "0";
				objeto.StrPParametro4 = "0";
				objeto.StrPParametro5 = "0";
				objeto.StrPParametro6 = "0";
				objeto.IntPuntos = 0;
				objeto.DatFechaAct = DateTime.Now;



				objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdProducto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Actualizar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <param name="codigo">código actual</param>
		/// <returns>objeto</returns>
		public TblProductos Actualizar(TblProductos objeto)
		{
			TblProductos objeto_retorno = null;
			bool actualizar_presentacion = false;
			TblPresentacion presentacion = new TblPresentacion();

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");



				objeto_retorno = Consultar(objeto.StrIdProducto);
				if (objeto_retorno == null)
					throw new ApplicationException("Registro No encontrado.");

				#region Creacion Informacion Adicional

				if (objeto_retorno.StrUnidad != objeto.StrUnidad)
				{
					if (objeto_retorno.TblPresentacion != null)
					{
						//presentacion = objeto_retorno.TblPresentacion.Where(p => p.StrUnidad.Equals(objeto.StrUnidad)).FirstOrDefault();
						if (objeto_retorno.TblPresentacion.Where(p => p.StrUnidad.Equals(objeto.StrUnidad)).FirstOrDefault() == null)
						{
							actualizar_presentacion = true;
						}
					}
					else
					{
						objeto_retorno.TblPresentacion = new List<TblPresentacion>();
						actualizar_presentacion = true;
					}

					if (actualizar_presentacion == true)
					{
						presentacion.StrProducto = objeto_retorno.StrIdProducto;
						presentacion.StrUnidad = objeto.StrUnidad;
						presentacion.IntCantidad = 1;
						HGICtrlAdministrativo.Productos.Ctrl_ProductosPresentacion _presentacion = new HGICtrlAdministrativo.Productos.Ctrl_ProductosPresentacion(autenticacion);
						presentacion = _presentacion.Insertar(presentacion);
					}
				}

				#endregion

				objeto_retorno.StrDescripcion = objeto.StrDescripcion;
				objeto_retorno.StrUnidad = objeto.StrUnidad;
				objeto_retorno.IntIva = objeto.IntIva;
				objeto_retorno.IntRetencion = objeto.IntRetencion;
				objeto_retorno.Strauxiliar = objeto.Strauxiliar;
				objeto_retorno.IntPrecio1 = objeto.IntPrecio1;
				objeto_retorno.IntAIU = objeto.IntAIU;
				objeto_retorno.IntImpConsumo = objeto.IntImpConsumo;
				objeto_retorno.IntImpuesto1 = objeto.IntImpuesto1;

				objeto_retorno = this.Edit(objeto_retorno);

				if (actualizar_presentacion == true)
				{
					objeto_retorno.TblPresentacion.Add(presentacion);
				}


			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdProducto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Eliminar
		/// </summary>
		/// <param name="objeto">datos del objeto</param>
		/// <returns>objeto</returns>
		public TblProductos Eliminar(TblProductos objeto)
		{
			TblProductos objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

				this.Delete(objeto);
				objeto_retorno = objeto;
			}
			catch (Exception e)
			{
				string mensaje_adicional = string.Empty;

				if (objeto != null)
					mensaje_adicional = string.Format("Código '{0}'", objeto.StrIdProducto);

				ExcepcionHgi excepcion = new ExcepcionHgi(e, NotificacionCodigo.ERROR_EDITAR, mensaje_adicional);
			}

			return objeto_retorno;
		}

		/// <summary>
		/// Obtiene datos por identificacion_tercero
		/// </summary>
		/// <param name="identificacion_tercero">código</param>
		/// <returns>objeto</returns>
		//public List<TblProductos> ConsultarProductosTercero(string identificacion_tercero)
		//{
		//	if (string.IsNullOrEmpty(identificacion_tercero))
		//		throw new ApplicationException("No se encontró el código.");

		//	//var datos = (from item in context.TblProductos
		//	//	join tercero_lineas in context.TblLineas on identificacion_tercero equals tercero.IntIdentificacion
		//	//	where item.StrLinea.Equals(tercero_lineas)
		//	//	select item).ToList();

		//	return datos;
		//}
	}
}
