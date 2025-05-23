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
using System.ComponentModel;
using HGICtrlAdministrativo.Ecommerce;
using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades.Objetos.Generales;
using Newtonsoft.Json;
using System.Data.Entity.Core.Objects;
using HGICtrlAdministrativo.Informes;
using static HGICtrlAdministrativo.Ecommerce.Ctrl_EcommerceDoc;
using System.Text.RegularExpressions;
using HGICtrlGeneral.ImpuestosUnidades;
using System.Net;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using DevExtreme.AspNet.Data;
using HGICtrlGeneral.Localizacion;
using HGIData.HGIServiciosWeb.Objetos.Productos;
using HGIData.HGIServiciosWeb;
using HGIFe;
using HGInetControladores;
using HGICtrlGeneral.HGIErp_Funciones;
using FworkHgi;
using System.Data;

namespace HGICtrlAdministrativo.Productos
{
    public class Ctrl_Productos : BaseObject<TblProductos>
    {

        #region Constructores 

        public Ctrl_Productos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        public class ProductoEcommerce
        {
            public string CodigoControl { get; set; }
            public string CodigoProducto { get; set; }
            public string CodigoAlterno { get; set; }
            public short TipoCodigoPrducto { get; set; }
            public string DescripcionProducto { get; set; }
            public string ImagenPresentacion { get; set; }
            public decimal PorcentajeIva { get; set; }
            public decimal Precio { get; set; }
            public decimal Precio2 { get; set; }
            public decimal PrecioSeleccion { get; set; }
            public decimal PrecioLista { get; set; }
            public decimal PrecioConIva { get; set; }
            public decimal PrecioSinIva { get; set; }
            public decimal ValorDescuento { get; set; }
            public decimal ValorIva { get; set; }
            public int CantidadProducto { get; set; }
            public decimal PrecioTotal { get; set; }
            public string CodigoUnidadPrincipal { get; set; }
            public Guid IdSeguridad { get; set; }
            public string ClaveSeguridad { get; set; }
            public string DescrcipcionCorta { get; set; }
            public List<Imagenes> Imagenes { get; set; }
            public decimal SaldoInventario { get; set; }
            public bool ProductoAgotado { get; set; }
            public bool CantidadNoDisponible { get; set; }
            public string MensajeDisponibilidad { get; set; }
            public short ManejaLote { get; set; }
            public short ManejaKardex { get; set; }
            public string StrDescripcionUrlEcomerce { get; set; }
            public string CodigoLoteSeleccion { get; set; }
            public string DescripcionLoteSeleccion { get; set; }
            public string CodigoTallaSeleccion { get; set; }
            public string DescripcionTallaSeleccion { get; set; }
            public string CodigoColorSeleccion { get; set; }
            public string DescripcionColorSeleccion { get; set; }
            public List<Inventario> InventarioProducto { get; set; }
            public string Prm1Codigo { get; set; }
            public string Prm1Descripcion { get; set; }
            public double Alto { get; set; }
            public double Ancho { get; set; }
            public double Largo { get; set; }
            public decimal Peso { get; set; }
            public List<Categorias> ListaCategorias { get; set; }
        }

        public class Imagenes
        {
            public int IntOrden { get; set; }
            public string imagen { get; set; }
        }


        public class Categorias
        {
            public string Codigo { get; set; }
            public string Descripcion { get; set; }
            public string StrIdCategoriaPadre { get; set; }
            public string StrCategoriaPadre { get; set; }
        }

        public class Inventario
        {
            public short IntEmpresa { get; set; }
            public string StrIdProducto { get; set; }
            public string IntBodega { get; set; }
            public string StrLote { get; set; }
            public short IntAno { get; set; }
            public short IntPeriodo { get; set; }
            public string StrTalla { get; set; }
            public string StrColor { get; set; }
            public Nullable<decimal> IntCantidadFinal { get; set; }
            public Nullable<decimal> IntValorFinal { get; set; }
            public string StrSKU { get; set; }
            public string StrEAN { get; set; }
            public Nullable<System.DateTime> VencimientoLote { get; set; }
            public string ColorDescripcion { get; set; }
            public string TallaDescripcion { get; set; }
            public decimal PrecioLote { get; set; }
            public short Estado { get; set; }
            public int OrdenLote { get; set; }
            public int OrdenColor { get; set; }
            public int OrdenTalla { get; set; }
            public dynamic AtributosProducto { get; set; }
            public List<InventarioBodega> InventarioBodegas { get; set; }
        }

        public class InventarioBodega
        {
            public string IntBodega { get; set; }
            public string StrBodega { get; set; }

            public decimal IntCantidadBodega { get; set; }
        }


        #region Consultar


        public LoadResult Obtener(DataSourceLoadOptions loadOptions, bool todos = false)
        {
            try
            {
                LoadResult resultado = new LoadResult();
                context.Configuration.LazyLoadingEnabled = false;
                try
                {
                    resultado = DataSourceLoader.Load(context.TblProductos, loadOptions);

                    if (todos)
                    {
                        var todosItem = new
                        {
                            StrIdProducto = "*",
                            StrDescripcion = "Todos",
                            IdSeguridad = Guid.NewGuid(),
                        };

                        var prodList = (resultado.data as IEnumerable<object>)?.ToList() ?? new List<object>();
                        prodList.Insert(0, todosItem);

                        resultado.data = prodList;
                        resultado.totalCount = prodList.Count;

                    }

                    return resultado;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message);
                }
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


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

        public List<TblProductos> ConsultaProductos(List<string> productos)
        {
            try
            {
                List<TblProductos> lista_productos = (from p in context.TblProductos
                                                      where productos.Contains(p.StrIdProducto)
                                                      select p).ToList();

                return lista_productos;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        #region Consulta Control Generico
        /// <summary>
        /// Obtiene todos los datos
        /// </summary>
        /// <returns>objetos</returns>
        public object ConsultarControlGenerico(string identificacion_tercero, string bodega, string codigo_producto, string vinculado = "0", string codigo_transaccion = "0")
        {
            context.Configuration.LazyLoadingEnabled = false;

            var datos = (dynamic)null;

            if (autenticacion.App_Edicion_Codigo.Equals(-1) || codigo_transaccion.Equals("0"))
            {
                datos = (from item in context.TblProductos.AsNoTracking()
                         where item.IntVigente == 1
                         select new ObjComboTabla
                         {
                             Codigo = item.StrIdProducto,
                             Descripcion = item.StrDescripcion,
                             IdSeguridad = item.IdSeguridad,
                             EAN = item.Strauxiliar,
                             Precio = item.IntPrecio1,
                             ManejaLote = item.IntManLote,
                             CapturaCantidad = item.IntCapturaCantidad
                         });
            }
            else
            {

                TblTransacciones transaccion = new TblTransacciones();

                Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
                transaccion = ctrl_transaccion.Consultar(codigo_transaccion);

                //0:"Sin Precio" - 2:"Valor Kardex  Sugerido" - 4:"Valor Kardex Fijo"
                Ctrl_ProcesosAdmin proceso_admin = new Ctrl_ProcesosAdmin(autenticacion);
                double lista_precio = proceso_admin.ObtenerListaPrecioP(codigo_producto, identificacion_tercero, bodega, vinculado);

                if (transaccion.IntPrecioUnitario == 0 || transaccion.IntPrecioUnitario == 2 || transaccion.IntPrecioUnitario == 4)
                {
                    lista_precio = 0;
                }

                switch (Convert.ToInt16(lista_precio))
                {
                    case 0:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = 0,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 1:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio1,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 2:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio2,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 3:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio3,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 4:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio4,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 5:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio5,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 6:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio6,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 7:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio7,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    case 8:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio8,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });

                        break;

                    default:
                        datos = (from item in context.TblProductos.AsNoTracking()
                                 where item.IntVigente == 1
                                 select new ObjComboTabla
                                 {
                                     Codigo = item.StrIdProducto,
                                     Descripcion = item.StrDescripcion,
                                     IdSeguridad = item.IdSeguridad,
                                     EAN = item.Strauxiliar,
                                     Precio = item.IntPrecio1,
                                     ManejaLote = item.IntManLote,
                                     CapturaCantidad = item.IntCapturaCantidad
                                 });
                        break;
                }



            }


            return datos;


        }

        #endregion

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

        /// <summary>
        /// Consultar producto vigente
        /// </summary>
        /// <param name="codigo">codigo del producto</param>
        /// <returns>TblProductos</returns>
        public TblProductos ConsultarProductoVigente(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                throw new ApplicationException("No se encontró el código.");

            var datos = (from item in context.TblProductos
                        .Include("TblPresentacion")
                         where item.StrIdProducto.Equals(codigo)
                         && item.IntVigente == 1
                         select item).FirstOrDefault();

            return datos;
        }

        public string ConsultarDescripcion(string codigo)
        {
            try
            {
                if (string.IsNullOrEmpty(codigo))
                    throw new ApplicationException("No se encontró el código.");

                var datos = (from item in context.TblProductos
                            .Include("TblPresentacion")
                             where item.StrIdProducto.Equals(codigo)
                             select item.StrDescripcion).FirstOrDefault();

                return datos;
            }
            catch (Exception)
            {

                return codigo;
            }


        }

        /// <summary>
        /// Obtiene la lista de productos para ecommerce
        /// </summary>
        /// <param name="id_comprador">guid de seguridad del comprador, se emplea para el calculo de precios</param>
        /// <param name="codigo_producto">código del producto</param>
        /// <param name="codigo_categoria"></param>
        /// <param name="codigo_parametro1"></param>
        /// <param name="ip_imagenes">ip publica de servicios api rest para cargar las imagenes</param>
        /// <param name="cantidad_registros">número de registros por página</param>
        /// <param name="cantidad_omision">número de registros omitidos</param>
        /// <param name="filtra_precios">indica si obtiene los productos por rango de precio</param>
        /// <param name="menor_precio">rango menor filtro por precio</param>
        /// <param name="mayor_precio">rango mayor filtro pot precio</param>
        /// <param name="tipo_filtro">1: filtra por código - 2: filtra por descripción</param>
        /// <param name="texto_filtro">texto para el filtro de búsqueda según tipo_filtro</param>
        /// <param name="orden_datos">1: ordena por código - 2: ordena por descripción - 3: ordena por precio (no disponible)</param>
        /// <param name="precio_tercero">indica si los precios serán cargados por tercero</param>
        /// <returns></returns>
        //public List<ProductoEcommerce> ConsultarEcommerce1(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false, int cantidad_seleccion = 0, string descripcion_url_ecomerce = "*")
        //{
        //	try
        //	{

        //		if (descripcion_url_ecomerce.Equals("undefined") || descripcion_url_ecomerce.Equals(""))
        //		{
        //			descripcion_url_ecomerce = "*";
        //		}

        //		List<TblProductos> datos_retorno = new List<TblProductos>();

        //		TblTransacciones transaccion = new TblTransacciones();
        //		//Obtiene la transacción configurada en los parametros cia para ecommerce, para obtener el valor del producto aplicando descuentos.

        //		Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
        //		TblEmpresas parametros_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

        //		Ctrl_Compania ctrl_param_cia = new Ctrl_Compania(autenticacion);
        //		TblParametrosCia datos_cia = ctrl_param_cia.Consultar();

        //		string codigo_transaccion = string.Empty;

        //		if (!string.IsNullOrEmpty(parametros_empresa.StrTransaccionDocEcommerce))
        //			codigo_transaccion = parametros_empresa.StrTransaccionDocEcommerce;
        //		else
        //			throw new ApplicationException("No se encontró una transacción configurada para el usuario en los parámetros de la compañía.");

        //		Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
        //		transaccion = ctrl_transaccion.Consultar(codigo_transaccion);

        //		if (transaccion == null)
        //			throw new ApplicationException(string.Format("No se encontró la transacción {0}.", codigo_transaccion));


        //		List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, ',');
        //		List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, ',');
        //		List<string> codigos_parametros1 = Cl_Coleccion.ConvertirLista(codigo_parametro1, ',');

        //		Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);

        //		string filtro = string.Empty;

        //		if (orden_datos == 1)
        //			filtro = "x => x.StrIdProducto";
        //		else if (orden_datos == 2)
        //			filtro = "x => x.StrDescripcion";
        //		/*else if (orden_datos == 3)
        //			filtro = "x => x.IntPrecio1";*/



        //		//Construye la lista de categorias, incluyendo las dependencias
        //		if (!codigo_categoria.Equals("*"))
        //		{
        //			Ctrl_Categorias clase_categorias = new Ctrl_Categorias(autenticacion);
        //			List<string> categorias_adicionales = new List<string>();

        //			foreach (var item in codigos_categorias)
        //			{
        //				IEnumerable<TblCategoriasProd> dependencias = clase_categorias.ConsultarDependencias(item);
        //				categorias_adicionales.AddRange(dependencias.Select(x => x.StrIdCategoria));
        //			}

        //			codigos_categorias.AddRange(categorias_adicionales);
        //			codigos_categorias = codigos_categorias.Distinct().ToList();
        //		}

        //		IEnumerable<TblProductos> productos = null;
        //		if (descripcion_url_ecomerce.Equals("*"))
        //		{

        //			productos = (from producto in context.TblProductos
        //						 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
        //						 join categoria_prod in context.TblCategoriasProd on categoria.StrCategoria equals categoria_prod.StrIdCategoria
        //						 join categoria_padre in context.TblCategoriasProd on categoria_prod.StrIdCategoriaPadre equals categoria_padre.StrIdCategoria
        //						 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
        //						 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
        //						 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
        //						 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
        //						 && (codigos_parametros1.Contains(parametro1.StrIdPParametro1) || codigo_parametro1.Equals("*"))
        //						 && ((texto_filtro != "*") ?
        //						 producto.StrIdProducto.Contains(texto_filtro) ||
        //						 producto.StrDescripcion.Contains(texto_filtro) ||
        //						 categoria_prod.StrDescripcion.Contains(texto_filtro) ||
        //						 categoria_padre.StrDescripcion.Contains(texto_filtro) ||
        //						 parametro1.StrDescripcion.Contains(texto_filtro) :
        //						 producto.StrIdProducto != null)
        //						 select producto).Distinct().OrderBy(x => x.StrDescripcion
        //												   ).Skip(cantidad_omision).Take(cantidad_registros).ToList();
        //		}
        //		else
        //		{
        //			productos = (from producto in context.TblProductos
        //						 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
        //						 join categoria_prod in context.TblCategoriasProd on categoria.StrCategoria equals categoria_prod.StrIdCategoria
        //						 join categoria_padre in context.TblCategoriasProd on categoria_prod.StrIdCategoriaPadre equals categoria_padre.StrIdCategoria
        //						 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
        //						 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
        //						 && (producto.StrDescripcionUrlEcomerce.Equals(descripcion_url_ecomerce))
        //						 && (producto.StrIdProducto != null)
        //						 select producto).ToList();
        //		}

        //		List<TblProductos> productos_filtro = new List<TblProductos>();

        //		// validación para filtros del tipo  (1020&1021&999 donde el producto esté en todas las categorías indicadas
        //		if (codigo_categoria.Contains("&") && codigo_categoria.Contains("("))
        //		{
        //			codigo_categoria = "(" + String.Join("&", codigos_categorias.OrderBy(x => x).Select(x => x));

        //			foreach (TblProductos item in productos)
        //			{
        //				string categorias = "(" + String.Join("&", item.TblProductosXCategoria.Where(x => x.IntValor == true).OrderBy(x => x.StrCategoria).Select(x => x.StrCategoria));

        //				if (codigo_categoria.Equals(categorias))
        //					productos_filtro.Add(item);
        //			}
        //			//añade los productos filtrados por las categorías a la lista de productos principal.
        //			productos = productos_filtro;
        //		}


        //		#region Imagenes
        //		Ctrl_Imagenes _imagenes = new Ctrl_Imagenes(autenticacion);

        //		List<TblImagenes> lista_imagenes = _imagenes.ConsultarPorTablayCodigo("TblProductos", codigo_producto);

        //		string ruta_publica = "";
        //		if (lista_imagenes != null)
        //		{
        //			ruta_publica = Cl_Dms.ObtenerUrl(ip_imagenes, autenticacion.Empresa_Identificacion, "1", 1, Cl_Dms.DmsTipo.ProductoImagen);
        //		}
        //		#endregion

        //		int lista_precio = 1;
        //		bool lista_defecto = true;

        //		if (precio_tercero)
        //		{
        //			if (id_comprador != Guid.Empty)
        //			{
        //				Ctrl_EcommerceComprador ctrl_comprador = new Ctrl_EcommerceComprador(autenticacion);
        //				TblEcommerceComprador datos_comprador = ctrl_comprador.Consultar(id_comprador);

        //				if (datos_comprador != null)
        //				{
        //					if (datos_comprador.BitValidadoTercero)
        //					{
        //						Ctrl_Terceros ctrl_tercero = new Ctrl_Terceros(autenticacion);
        //						TblTerceros datos_tercero = ctrl_tercero.Consultar(datos_comprador.StrTipoId, datos_comprador.IntIdentificacion);

        //						if (datos_tercero != null)
        //						{
        //							Ctrl_TiposTercero ctrl_tipo_tercero = new Ctrl_TiposTercero(autenticacion);
        //							TblTiposTercero datos_tipo_tercero = ctrl_tipo_tercero.Consultar(datos_tercero.IntTipoTercero);

        //							if (datos_tipo_tercero != null)
        //							{
        //								lista_precio = (datos_tipo_tercero.IntPrecio.HasValue) ? datos_tipo_tercero.IntPrecio.Value : 1;
        //								lista_defecto = false;
        //							}

        //						}
        //					}
        //				}

        //			}
        //		}

        //		if (lista_defecto)
        //			lista_precio = (datos_cia.IntListaPreciosDef == 0) ? 1 : datos_cia.IntListaPreciosDef;

        //		//Cantidad de decimales para el detalle del documento
        //		int decimales_detalle = transaccion.IntDecimalesDet;


        //		string codigo_bodega = "*";

        //		if (parametros_empresa.IntF8SoloBodega == 1)
        //			codigo_bodega = parametros_empresa.StrBodegaDocEcommerce;

        //		Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(autenticacion);

        //		List<ProductoEcommerce> respuesta = new List<ProductoEcommerce>();
        //		foreach (var item in productos)
        //		{
        //			//Obtiene el precio del producto según la lista configurada en los parametros de la compañía
        //			string col_precio = string.Format("IntPrecio{0}", lista_precio);
        //			PropertyDescriptorCollection cols = TypeDescriptor.GetProperties((item));
        //			PropertyDescriptor campo = cols.Find(col_precio, true);
        //			decimal precio_lista = Convert.ToDecimal(campo.GetValue(item));
        //			bool completa_proceso = true;

        //			ProductoEcommerce item_producto = new ProductoEcommerce();

        //			item_producto.ProductoAgotado = false;
        //			item_producto.CantidadNoDisponible = false;
        //			item_producto.MensajeDisponibilidad = string.Empty;
        //			item_producto.SaldoInventario = 0;

        //			if (transaccion.IntControlExistencias > 1)
        //			{
        //				//Proceso de inventario
        //				List<Sp_Inventario_Result> saldos_producto = ctrl_inventarios.Consultar(item.StrIdProducto, codigo_bodega, "*", "*", "*");

        //				foreach (var item_saldo in saldos_producto)
        //				{
        //					if (item_saldo.IntCantidadFinal.Value > 0)
        //						item_producto.SaldoInventario = item_producto.SaldoInventario + ((item_saldo.IntCantidadFinal.HasValue) ? item_saldo.IntCantidadFinal.Value : 0);
        //				}

        //				if (item_producto.SaldoInventario <= 0)
        //				{
        //					item_producto.MensajeDisponibilidad = "Agotado";
        //					item_producto.ProductoAgotado = true;
        //				}

        //				if (cantidad_seleccion > 0)
        //				{
        //					if (cantidad_seleccion > item_producto.SaldoInventario)
        //					{
        //						item_producto.ProductoAgotado = false;
        //						item_producto.MensajeDisponibilidad = "Cantidad no Disponible";
        //						item_producto.CantidadNoDisponible = true;
        //					}
        //				}
        //			}

        //			item_producto.CodigoProducto = item.StrIdProducto;
        //			item_producto.StrDescripcionUrlEcomerce = item.StrDescripcionUrlEcomerce;
        //			item_producto.DescripcionProducto = item.StrDescripcion;
        //			item_producto.CodigoUnidadPrincipal = item.StrUnidad;
        //			item_producto.PorcentajeIva = (item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0;
        //			item_producto.PrecioLista = decimal.Round(precio_lista, decimales_detalle, MidpointRounding.AwayFromZero);

        //			// Los precios no incluyen IVA
        //			if (transaccion.IntIvaIncluido == 0)
        //			{
        //				if (item_producto.PorcentajeIva != 0)
        //				{
        //					item_producto.PrecioConIva = decimal.Round((precio_lista + (precio_lista * item_producto.PorcentajeIva)), decimales_detalle, MidpointRounding.AwayFromZero);
        //					item_producto.ValorIva = decimal.Round((precio_lista * item_producto.PorcentajeIva), decimales_detalle, MidpointRounding.AwayFromZero);
        //				}
        //			}
        //			else

        //			{
        //				item_producto.PrecioConIva = decimal.Round(precio_lista, decimales_detalle, MidpointRounding.AwayFromZero);
        //				item_producto.ValorIva = item_producto.PrecioConIva - decimal.Round((precio_lista / (1 + item_producto.PorcentajeIva)), decimales_detalle, MidpointRounding.AwayFromZero);
        //			}

        //			item_producto.PrecioSinIva = item_producto.PrecioConIva - item_producto.ValorIva;

        //			item_producto.ValorDescuento = 0;
        //			item_producto.ImagenPresentacion = string.Empty;
        //			item_producto.IdSeguridad = item.IdSeguridad;
        //			item_producto.DescrcipcionCorta = item.StrDescripcionCorta;

        //			#region Imagenes
        //			item_producto.Imagenes = _imagenes.ConsultarPorTablayCodigo("TblProductos", item.StrIdProducto).Select(d => new Imagenes
        //			{
        //				IntOrden = d.IntOrden,
        //				//imagen = Cl_Archivos.ValidarExistenciaArchivoUrl(string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad)) ? string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad) : string.Empty
        //				imagen = string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad)
        //			}).ToList();
        //			#endregion

        //			respuesta.Add(item_producto);

        //		}

        //		if (filtra_precios)
        //			respuesta = respuesta.Where(x => x.PrecioConIva >= menor_precio && x.PrecioConIva <= mayor_precio).ToList();

        //		return respuesta;
        //	}
        //	catch (Exception excepcion)
        //	{
        //		throw new ApplicationException(excepcion.Message, excepcion.InnerException);
        //	}
        //}

        public List<ProductoEcommerce> ConsultarEcommerce(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false, int cantidad_seleccion = 0, string descripcion_url_ecomerce = "*")
        {
            try
            {
                Utilitario.Almacenar("ConsultarEcommerce", "8888");
                if (descripcion_url_ecomerce.Equals("undefined") || descripcion_url_ecomerce.Equals(""))
                {
                    descripcion_url_ecomerce = "*";
                }

                List<TblProductos> datos_retorno = new List<TblProductos>();

                Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas parametros_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                TblTransacciones transaccion = new TblTransacciones();
                Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
                transaccion = ctrl_transaccion.Consultar(parametros_empresa.StrTransaccionDocEcommerce);

                if (transaccion == null)
                    throw new ApplicationException(string.Format("No se encontró la transacción {0}.", parametros_empresa.StrTransaccionDocEcommerce));

                Utilitario.Almacenar("ConsultarEcommerce Transaccion:" + transaccion.StrDescripcion, "8888");
                List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, ',');
                List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, ',');
                List<string> codigos_parametros1 = Cl_Coleccion.ConvertirLista(codigo_parametro1, ',');

                Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);

                string filtro = string.Empty;

                if (orden_datos == 1)
                    filtro = "x => x.StrIdProducto";
                else if (orden_datos == 2)
                    filtro = "x => x.StrDescripcion";
                /*else if (orden_datos == 3)
					filtro = "x => x.IntPrecio1";*/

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

                IEnumerable<TblProductos> productos = null;
                if (descripcion_url_ecomerce.Equals("*"))
                {

                    productos = (from producto in context.TblProductos
                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                 join categoria_prod in context.TblCategoriasProd on categoria.StrCategoria equals categoria_prod.StrIdCategoria
                                 join categoria_padre in context.TblCategoriasProd on categoria_prod.StrIdCategoriaPadre equals categoria_padre.StrIdCategoria
                                 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
                                 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
                                 && (codigos_parametros1.Contains(parametro1.StrIdPParametro1) || codigo_parametro1.Equals("*"))
                                 && ((texto_filtro != "*") ?
                                 producto.StrIdProducto.Contains(texto_filtro) ||
                                 producto.StrCodAlterno.Contains(texto_filtro) ||
                                 producto.StrDescripcion.Contains(texto_filtro) ||
                                 categoria_prod.StrDescripcion.Contains(texto_filtro) ||
                                 categoria_padre.StrDescripcion.Contains(texto_filtro) ||
                                 parametro1.StrDescripcion.Contains(texto_filtro) :
                                 producto.StrIdProducto != null)
                                 select producto).Distinct().OrderBy(x => x.StrOrden).Skip(cantidad_omision).Take(cantidad_registros).ToList();
                }
                else
                {
                    productos = (from producto in context.TblProductos
                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                 join categoria_prod in context.TblCategoriasProd on categoria.StrCategoria equals categoria_prod.StrIdCategoria
                                 join categoria_padre in context.TblCategoriasProd on categoria_prod.StrIdCategoriaPadre equals categoria_padre.StrIdCategoria
                                 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                 && (producto.StrDescripcionUrlEcomerce.Equals(descripcion_url_ecomerce))
                                 && (producto.StrIdProducto != null)
                                 select producto).ToList();
                }

                try
                {
                    Utilitario.Almacenar("ConsultarEcommerce Productos:" + productos.Count(), "8888");
                }
                catch (Exception)
                {
                }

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

                Ctrl_ProductosLote ctrl_lote = new Ctrl_ProductosLote(autenticacion);

                Ctrl_Imagenes _imagenes = new Ctrl_Imagenes(autenticacion);
                string ruta_publica = Cl_Dms.ObtenerUrl(ip_imagenes, autenticacion.Empresa_Identificacion, this.autenticacion.Codigo_Cia, 1, Cl_Dms.DmsTipo.ProductoImagen);

                //Cantidad de decimales para el detalle del documento
                //int decimales_detalle = transaccion.IntDecimalesDet;

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(autenticacion);
                Ctrl_ProdParametro1 ctrl_prm1 = new Ctrl_ProdParametro1(autenticacion);
                Ctrl_ProductosCategoria ctrl_categorias_producto = new Ctrl_ProductosCategoria(autenticacion);
                Ctrl_Categorias ctrl_categoria = new Ctrl_Categorias(autenticacion);

                string descripcion_lote = (!string.IsNullOrWhiteSpace(parametros_empresa.StrNombreLote)) ? parametros_empresa.StrNombreLote : "Lote";
                string descripcion_talla = (!string.IsNullOrWhiteSpace(parametros_empresa.StrInvDesTalla)) ? parametros_empresa.StrInvDesTalla : "Talla";
                string descripcion_color = (!string.IsNullOrWhiteSpace(parametros_empresa.StrInvDesColor)) ? parametros_empresa.StrInvDesColor : "Color";

                List<ProductoEcommerce> respuesta = new List<ProductoEcommerce>();
                foreach (var item in productos)
                {
                    decimal precio_producto1 = 0, precio_producto2 = 0, precio_lista = 0;
                    bool captura_precio_lista = true;
                    ProductoEcommerce item_producto = new ProductoEcommerce();

                    precio_lista = PrecioPorLista(item);

                    item_producto.ProductoAgotado = false;
                    item_producto.MensajeDisponibilidad = string.Empty;
                    item_producto.MensajeDisponibilidad = string.Empty;
                    item_producto.SaldoInventario = 0;


                    //Proceso de inventario
                    List<Sp_Inventario_Result> saldos_producto = null;
                    if (item.IntManLote == 1 || transaccion.IntControlExistencias > 1)
                        saldos_producto = ctrl_inventarios.Consultar(item.StrIdProducto, parametros_empresa.StrBodegaDocEcommerce, "*", "*", "*");

                    if (transaccion.IntControlExistencias > 1)
                    {
                        foreach (var item_saldo in saldos_producto)
                        {
                            if (item_saldo.IntCantidadFinal.Value > 0)
                                item_producto.SaldoInventario = item_producto.SaldoInventario + ((item_saldo.IntCantidadFinal.HasValue) ? item_saldo.IntCantidadFinal.Value : 0);
                        }

                        if (item_producto.SaldoInventario <= 0)
                        {
                            item_producto.MensajeDisponibilidad = "Agotado";
                            item_producto.ProductoAgotado = true;
                        }
                        else
                        {
                            item_producto.InventarioProducto = new List<Inventario>();

                            foreach (var item_inv in saldos_producto)
                            {
                                Inventario item_saldo = new Inventario();
                                item_saldo.IntEmpresa = item_inv.IntEmpresa.Value;
                                item_saldo.StrIdProducto = item_inv.StrIdProducto;
                                item_saldo.IntBodega = item_inv.IntBodega;
                                item_saldo.StrLote = (!string.IsNullOrWhiteSpace(item_inv.StrLote)) ? item_inv.StrLote : "0";
                                item_saldo.IntAno = item_inv.IntAno.Value;
                                item_saldo.IntPeriodo = item_inv.IntPeriodo.Value;
                                item_saldo.StrTalla = (!string.IsNullOrWhiteSpace(item_inv.StrTalla)) ? item_inv.StrTalla : "0";
                                item_saldo.StrColor = (!string.IsNullOrWhiteSpace(item_inv.StrColor)) ? item_inv.StrColor : "0";
                                item_saldo.IntCantidadFinal = item_inv.IntCantidadFinal;
                                item_saldo.IntValorFinal = item_inv.IntValorFinal;
                                item_saldo.StrSKU = item_inv.StrSKU;
                                item_saldo.StrEAN = item_inv.StrEAN;
                                item_saldo.VencimientoLote = item_inv.VencimientoLote;
                                item_saldo.ColorDescripcion = item_inv.ColorDescripcion;
                                item_saldo.TallaDescripcion = item_inv.TallaDescripcion;
                                item_saldo.PrecioLote = item_inv.PrecioLote;
                                item_saldo.Estado = item_inv.Estado;
                                item_saldo.OrdenLote = item_inv.OrdenLote;
                                item_saldo.OrdenColor = item_inv.OrdenColor;
                                item_saldo.OrdenTalla = item_inv.OrdenTalla;

                                string atributos = "{";

                                if (parametros_empresa.IntInventarioLote == 1)
                                {
                                    atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_lote, item_saldo.StrLote);
                                }

                                if (parametros_empresa.IntInvTalla == 1)
                                {
                                    atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_talla, item_saldo.TallaDescripcion);
                                }

                                if (parametros_empresa.IntInvColor == 1)
                                {
                                    atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_color, item_saldo.ColorDescripcion);
                                }

                                atributos = atributos + "}";

                                dynamic obj_atributos = JsonConvert.DeserializeObject<dynamic>(atributos);
                                item_saldo.AtributosProducto = obj_atributos;

                                item_producto.InventarioProducto.Add(item_saldo);
                            }

                            //item_producto.InventarioProducto = saldos_producto;
                        }

                        if (cantidad_seleccion > 0)
                        {
                            if (cantidad_seleccion > item_producto.SaldoInventario)
                            {
                                item_producto.ProductoAgotado = false;
                                item_producto.MensajeDisponibilidad = "Cantidad no Disponible";
                                item_producto.CantidadNoDisponible = true;
                            }
                        }
                    }
                    else
                    {
                        if (item.IntManLote == 1)
                        {
                            //menor y mayor precio
                            List<TblLotes> lista_lotes_producto = ctrl_lote.Consultar(item.StrIdProducto);

                            if (lista_lotes_producto != null)
                            {

                                if (parametros_empresa.IntInventarioLote == 1 || parametros_empresa.IntInvTalla == 1 || parametros_empresa.IntInvColor == 1)
                                {
                                    List<TblLotes> lotes_producto = lista_lotes_producto.Where(x => x.IntPrecio > 0).OrderBy(x => x.IntPrecio).ToList();

                                    if (lotes_producto.Count == 0)
                                        captura_precio_lista = true;
                                    else if (lotes_producto.Count == 1)
                                    {
                                        if (lotes_producto.FirstOrDefault().IntPrecio <= 0)
                                            captura_precio_lista = true;
                                        else
                                        {
                                            precio_producto1 = lotes_producto.FirstOrDefault().IntPrecio;
                                            precio_producto2 = lotes_producto.FirstOrDefault().IntPrecio;
                                        }
                                    }
                                    else
                                    {
                                        precio_producto1 = lotes_producto.FirstOrDefault().IntPrecio;
                                        precio_producto2 = lotes_producto.LastOrDefault().IntPrecio;

                                        item_producto.Precio = precio_producto1;
                                        item_producto.Precio2 = precio_producto2;

                                        captura_precio_lista = false;
                                    }
                                }

                                item_producto.InventarioProducto = new List<Inventario>();

                                Ctrl_Colores ctrl_colores = new Ctrl_Colores(autenticacion);
                                List<TblColores> lista_colores = ctrl_colores.Consultar();

                                Ctrl_Tallas ctrl_tallas = new Ctrl_Tallas(autenticacion);
                                List<TblTallas> lista_tallas = ctrl_tallas.Consultar();

                                foreach (var item_lote in lista_lotes_producto)
                                {
                                    Inventario item_saldo = new Inventario();
                                    item_saldo.StrLote = item_lote.StrLote;

                                    item_saldo.StrTalla = item_lote.StrTalla;

                                    TblTallas talla = lista_tallas.Where(x => x.StrIdTalla.Equals(item_lote.StrTalla)).FirstOrDefault();

                                    if (talla != null)
                                    {
                                        item_saldo.TallaDescripcion = talla.StrDescripcion;
                                        item_saldo.OrdenTalla = talla.IntOrden;
                                    }

                                    item_saldo.StrColor = item_lote.StrColor;

                                    TblColores color = lista_colores.Where(x => x.StrIdColor.Equals(item_lote.StrColor)).FirstOrDefault();

                                    if (color != null)
                                    {
                                        item_saldo.ColorDescripcion = color.StrDescripcion;
                                        item_saldo.OrdenColor = color.IntOrden;
                                    }

                                    item_saldo.PrecioLote = (item_lote.IntPrecio > 0) ? item_lote.IntPrecio : precio_lista;
                                    item_saldo.Estado = item_lote.IntEstado;
                                    item_saldo.OrdenLote = item_lote.IntOrden;

                                    string atributos = "{";

                                    if (parametros_empresa.IntInventarioLote == 1)
                                    {
                                        atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_lote, item_saldo.StrLote);
                                    }

                                    if (parametros_empresa.IntInvTalla == 1)
                                    {
                                        atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_talla, item_saldo.TallaDescripcion);
                                    }

                                    if (parametros_empresa.IntInvColor == 1)
                                    {
                                        atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_color, item_saldo.ColorDescripcion);
                                    }

                                    atributos = atributos + "}";


                                    dynamic obj_atributos = JsonConvert.DeserializeObject<dynamic>(atributos);
                                    item_saldo.AtributosProducto = obj_atributos;

                                    item_producto.InventarioProducto.Add(item_saldo);
                                }
                                item_producto.InventarioProducto = item_producto.InventarioProducto.Where(x => x.Estado == 1).ToList();
                            }
                        }
                    }

                    if (captura_precio_lista)
                    {
                        item_producto.Precio = precio_lista;
                        item_producto.Precio2 = precio_lista;
                    }

                    item_producto.CodigoControl = Regex.Replace(item.StrIdProducto, @"[^0-9A-Za-z ,]", "").Replace(" ", "");
                    item_producto.ManejaLote = item.IntManLote;
                    item_producto.ManejaKardex = item.IntKardex;

                    item_producto.CodigoProducto = item.StrIdProducto;
                    item_producto.CodigoAlterno = (!string.IsNullOrWhiteSpace(item.StrCodAlterno)) ? item.StrCodAlterno : item.StrIdProducto;
                    item_producto.TipoCodigoPrducto = (!item_producto.CodigoProducto.Equals(item_producto.CodigoAlterno)) ? parametros_empresa.IntCodigoProductoEcommerce : (short)0;
                    item_producto.StrDescripcionUrlEcomerce = item.StrDescripcionUrlEcomerce;
                    item_producto.DescripcionProducto = item.StrDescripcion;
                    item_producto.CodigoUnidadPrincipal = item.StrUnidad;
                    item_producto.PorcentajeIva = (item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0;

                    item_producto.IdSeguridad = item.IdSeguridad;
                    item_producto.DescrcipcionCorta = item.StrDescripcionCorta;

                    item_producto.Alto = item.IntAlto;
                    item_producto.Largo = item.IntLargo;
                    item_producto.Ancho = item.IntAncho;
                    item_producto.Peso = item.IntPeso;

                    #region Imagenes

                    List<TblImagenes> imagenes_productos = _imagenes.ConsultarPorTablayCodigo("TblProductos", item.StrIdProducto);


                    try
                    {
                        Guid img = imagenes_productos.Where(x => x.IntOrden == 0).Select(x => x.IdSeguridad).FirstOrDefault();
                        item_producto.ImagenPresentacion = string.Format("{0}/{1}.png", ruta_publica, img.ToString());
                    }
                    catch (Exception)
                    {

                    }


                    if (imagenes_productos != null)
                    {
                        item_producto.Imagenes = imagenes_productos.Where(x => x.IntOrden > 0).Select(d => new Imagenes
                        {
                            IntOrden = d.IntOrden,
                            imagen = string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad)
                        }).ToList();
                    }

                    #endregion

                    //Información Parametro1 del producto
                    if (item.TblProdParametro1 != null)
                    {
                        item_producto.Prm1Codigo = item.TblProdParametro1.StrIdPParametro1;
                        item_producto.Prm1Descripcion = item.TblProdParametro1.StrDescripcion;
                    }
                    else
                    {
                        TblProdParametro1 datos_prm1 = ctrl_prm1.Consultar(item.StrParam1);

                        if (datos_prm1 != null)
                        {
                            item_producto.Prm1Codigo = datos_prm1.StrIdPParametro1;
                            item_producto.Prm1Descripcion = datos_prm1.StrDescripcion;
                        }
                    }

                    List<TblProductosXCategoria> tbl_categorias = new List<TblProductosXCategoria>();
                    List<TblProductosXCategoria> categorias_productos = null;
                    //Información Categorias del producto
                    if (item.TblProductosXCategoria != null)
                    {
                        categorias_productos = item.TblProductosXCategoria.Where(x => x.IntValor == true).ToList();

                        if (categorias_productos != null)
                            tbl_categorias.AddRange(categorias_productos);
                    }
                    else
                    {
                        categorias_productos = ctrl_categorias_producto.Consultar(item.StrIdProducto);

                        if (categorias_productos != null)
                            tbl_categorias.AddRange(categorias_productos);
                    }

                    item_producto.ListaCategorias = new List<Categorias>();
                    foreach (var item_cat in tbl_categorias)
                    {
                        Categorias datos_categoria = new Categorias();

                        datos_categoria.Codigo = item_cat.StrCategoria;



                        if (item_cat.TblCategoriasProd != null)
                        {
                            datos_categoria.Descripcion = item_cat.TblCategoriasProd.StrDescripcion;

                            try
                            {
                                datos_categoria.StrIdCategoriaPadre = item_cat.TblCategoriasProd.StrIdCategoriaPadre;
                                datos_categoria.StrCategoriaPadre = ctrl_categoria.Consultar(item_cat.TblCategoriasProd.StrIdCategoriaPadre).StrDescripcion;
                            }
                            catch (Exception)
                            {
                            }
                        }
                        else
                        {
                            TblCategoriasProd datos_cat = ctrl_categoria.Consultar(item_cat.StrCategoria);

                            if (datos_cat != null)
                            {
                                datos_categoria.Descripcion = datos_cat.StrDescripcion;
                                try
                                {
                                    datos_categoria.StrIdCategoriaPadre = datos_cat.StrIdCategoriaPadre;
                                    datos_categoria.StrCategoriaPadre = ctrl_categoria.Consultar(datos_cat.StrIdCategoriaPadre).StrDescripcion;
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }
                        item_producto.ListaCategorias.Add(datos_categoria);
                    }

                    respuesta.Add(item_producto);

                }

                if (filtra_precios)
                    respuesta = respuesta.Where(x => x.Precio >= menor_precio && x.Precio <= mayor_precio).ToList();

                return respuesta;
            }
            catch (Exception e)
            {
                Utilitario.Almacenar("Error: ConsultarEcommerce" + e.Message, "8888");
                Utilitario.Almacenar("Error: ConsultarEcommerce" + e.StackTrace, "8888");

                throw new ApplicationException(e.Message, e.InnerException);
            }
        }


        public List<ProductoEcommerce> ConsultarEcommercePlugin(Guid id_comprador, string codigo_producto, string codigo_categoria, string codigo_parametro1, string ip_imagenes, int cantidad_registros, int cantidad_omision, string bodegas = "", bool filtra_precios = false, decimal menor_precio = 0, decimal mayor_precio = 0, int tipo_filtro = 0, string texto_filtro = "", int orden_datos = 0, bool precio_tercero = false, int cantidad_seleccion = 0, string descripcion_url_ecomerce = "*")
        {
            try
            {
                Utilitario.Almacenar("ConsultarEcommercePlugin", "8888");
                if (descripcion_url_ecomerce.Equals("undefined") || descripcion_url_ecomerce.Equals(""))
                {
                    descripcion_url_ecomerce = "*";
                }

                List<TblProductos> datos_retorno = new List<TblProductos>();

                Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas parametros_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                TblTransacciones transaccion = new TblTransacciones();
                Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
                transaccion = ctrl_transaccion.Consultar(parametros_empresa.StrTransaccionDocEcommerce);

                if (transaccion == null)
                    throw new ApplicationException(string.Format("No se encontró la transacción {0}.", parametros_empresa.StrTransaccionDocEcommerce));

                List<string> codigos_categorias = Cl_Coleccion.ConvertirLista(codigo_categoria, ',');
                List<string> codigos_productos = Cl_Coleccion.ConvertirLista(codigo_producto, ',');
                List<string> codigos_parametros1 = Cl_Coleccion.ConvertirLista(codigo_parametro1, ',');

                Ctrl_Productos ctrl_productos = new Ctrl_Productos(autenticacion);

                string filtro = string.Empty;

                if (orden_datos == 1)
                    filtro = "x => x.StrIdProducto";
                else if (orden_datos == 2)
                    filtro = "x => x.StrDescripcion";
                /*else if (orden_datos == 3)
					filtro = "x => x.IntPrecio1";*/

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

                IEnumerable<TblProductos> productos = null;
                if (descripcion_url_ecomerce.Equals("*"))
                {

                    productos = (from producto in context.TblProductos
                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                 join categoria_prod in context.TblCategoriasProd on categoria.StrCategoria equals categoria_prod.StrIdCategoria
                                 join categoria_padre in context.TblCategoriasProd on categoria_prod.StrIdCategoriaPadre equals categoria_padre.StrIdCategoria
                                 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                 && (codigos_productos.Contains(producto.StrIdProducto) || codigo_producto.Equals("*"))
                                 && (codigos_categorias.Contains(categoria.StrCategoria) || codigo_categoria.Equals("*"))
                                 && (codigos_parametros1.Contains(parametro1.StrIdPParametro1) || codigo_parametro1.Equals("*"))
                                 && ((texto_filtro != "*") ?
                                 producto.StrIdProducto.Contains(texto_filtro) ||
                                 producto.StrCodAlterno.Contains(texto_filtro) ||
                                 producto.StrDescripcion.Contains(texto_filtro) ||
                                 categoria_prod.StrDescripcion.Contains(texto_filtro) ||
                                 categoria_padre.StrDescripcion.Contains(texto_filtro) ||
                                 parametro1.StrDescripcion.Contains(texto_filtro) :
                                 producto.StrIdProducto != null)
                                 select producto).Distinct().OrderBy(x => x.StrOrden).Skip(cantidad_omision).Take(cantidad_registros).ToList();
                }
                else
                {
                    productos = (from producto in context.TblProductos
                                 join categoria in context.TblProductosXCategoria on producto.StrIdProducto equals categoria.StrProducto
                                 join categoria_prod in context.TblCategoriasProd on categoria.StrCategoria equals categoria_prod.StrIdCategoria
                                 join categoria_padre in context.TblCategoriasProd on categoria_prod.StrIdCategoriaPadre equals categoria_padre.StrIdCategoria
                                 join parametro1 in context.TblProdParametro1 on producto.StrPParametro1 equals parametro1.StrIdPParametro1
                                 where producto.IntHabilitarProd == 1 && producto.IntVigente == 1 && categoria.IntValor.Value == true
                                 && (producto.StrDescripcionUrlEcomerce.Equals(descripcion_url_ecomerce))
                                 && (producto.StrIdProducto != null)
                                 select producto).ToList();
                }

                try
                {
                    Utilitario.Almacenar("ConsultarEcommercePlugin productos: " + productos.Count(), "8888");
                }
                catch (Exception)
                {
                }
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

                Ctrl_ProductosLote ctrl_lote = new Ctrl_ProductosLote(autenticacion);

                Ctrl_Imagenes _imagenes = new Ctrl_Imagenes(autenticacion);
                string ruta_publica = Cl_Dms.ObtenerUrl(ip_imagenes, autenticacion.Empresa_Identificacion, this.autenticacion.Codigo_Cia, 1, Cl_Dms.DmsTipo.ProductoImagen);

                //Cantidad de decimales para el detalle del documento
                //int decimales_detalle = transaccion.IntDecimalesDet;

                Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(autenticacion);
                Ctrl_ProdParametro1 ctrl_prm1 = new Ctrl_ProdParametro1(autenticacion);
                Ctrl_ProductosCategoria ctrl_categorias_producto = new Ctrl_ProductosCategoria(autenticacion);
                Ctrl_Categorias ctrl_categoria = new Ctrl_Categorias(autenticacion);
                Ctrl_Bodegas ctrl_bodegas = new Ctrl_Bodegas(autenticacion);

                string descripcion_lote = (!string.IsNullOrWhiteSpace(parametros_empresa.StrNombreLote)) ? parametros_empresa.StrNombreLote : "Lote";
                string descripcion_talla = (!string.IsNullOrWhiteSpace(parametros_empresa.StrInvDesTalla)) ? parametros_empresa.StrInvDesTalla : "Talla";
                string descripcion_color = (!string.IsNullOrWhiteSpace(parametros_empresa.StrInvDesColor)) ? parametros_empresa.StrInvDesColor : "Color";

                List<ProductoEcommerce> respuesta = new List<ProductoEcommerce>();
                foreach (var item in productos)
                {
                    decimal precio_lista = 0;
                    bool captura_precio_lista = true;
                    ProductoEcommerce item_producto = new ProductoEcommerce();

                    precio_lista = PrecioPorLista(item);

                    item_producto.ProductoAgotado = false;
                    item_producto.MensajeDisponibilidad = string.Empty;
                    item_producto.MensajeDisponibilidad = string.Empty;
                    item_producto.SaldoInventario = 0;

                    List<string> lista_bodegas = new List<string>();

                    if (string.IsNullOrWhiteSpace(bodegas))
                        lista_bodegas.Add(parametros_empresa.StrBodegaDocEcommerce);
                    else
                        lista_bodegas = Cl_Coleccion.ConvertirLista(bodegas, ',');

                    if (item.IntManLote == 1)
                    {
                        //menor y mayor precio
                        List<TblLotes> lista_lotes_producto = ctrl_lote.Consultar(item.StrIdProducto);

                        Ctrl_Colores ctrl_colores = new Ctrl_Colores(autenticacion);
                        List<TblColores> lista_colores = ctrl_colores.Consultar();

                        Ctrl_Tallas ctrl_tallas = new Ctrl_Tallas(autenticacion);
                        List<TblTallas> lista_tallas = ctrl_tallas.Consultar();

                        if (lista_lotes_producto != null)
                        {
                            item_producto.InventarioProducto = new List<Inventario>();

                            foreach (var item_lote in lista_lotes_producto)
                            {
                                Inventario item_saldo = new Inventario();
                                item_saldo.StrLote = (!string.IsNullOrWhiteSpace(item_lote.StrLote)) ? item_lote.StrLote : "0";
                                item_saldo.StrTalla = (!string.IsNullOrWhiteSpace(item_lote.StrTalla)) ? item_lote.StrTalla : "0";
                                item_saldo.StrColor = (!string.IsNullOrWhiteSpace(item_lote.StrColor)) ? item_lote.StrColor : "0";
                                item_saldo.StrIdProducto = item.StrIdProducto;

                                var consulta_datos = true;

                                List<InventarioBodega> inventario_bodegas = new List<InventarioBodega>();
                                Sp_Inventario_Result inv_producto = null;

                                foreach (var bodega in lista_bodegas)
                                {
                                    inv_producto = ctrl_inventarios.Consultar(item.StrIdProducto, bodega, item_lote.StrLote, item_lote.StrTalla, item_lote.StrColor).FirstOrDefault();

                                    if (inv_producto != null)
                                    {
                                        consulta_datos = false;
                                        item_saldo.IntAno = inv_producto.IntAno.Value;
                                        item_saldo.IntPeriodo = inv_producto.IntPeriodo.Value;
                                        item_saldo.TallaDescripcion = inv_producto.TallaDescripcion;
                                        item_saldo.ColorDescripcion = inv_producto.ColorDescripcion;
                                        item_saldo.IntCantidadFinal = inv_producto.IntCantidadFinal;
                                        item_saldo.IntValorFinal = inv_producto.IntValorFinal;
                                        item_saldo.VencimientoLote = inv_producto.VencimientoLote;
                                        item_saldo.PrecioLote = inv_producto.PrecioLote;

                                        InventarioBodega item_inv_bodega = new InventarioBodega();
                                        item_inv_bodega.IntBodega = inv_producto.IntBodega;
                                        item_inv_bodega.IntCantidadBodega = (inv_producto.IntCantidadFinal.HasValue) ? inv_producto.IntCantidadFinal.Value : 0;

                                        TblBodegas datos_bodega = ctrl_bodegas.Consultar(inv_producto.IntBodega);

                                        if (datos_bodega != null)
                                            item_inv_bodega.StrBodega = datos_bodega.StrBodega;

                                        if (item_inv_bodega.IntCantidadBodega > 0)
                                            inventario_bodegas.Add(item_inv_bodega);
                                    }
                                }


                                if (inventario_bodegas.Count > 0)
                                {
                                    item_saldo.IntCantidadFinal = inventario_bodegas.Sum(x => x.IntCantidadBodega);
                                    item_saldo.InventarioBodegas = inventario_bodegas;
                                }

                                if (consulta_datos)
                                {
                                    item_saldo.IntCantidadFinal = 0;
                                    item_saldo.IntValorFinal = 0;
                                    item_saldo.PrecioLote = (item_lote.IntPrecio > 0) ? item_lote.IntPrecio : precio_lista;

                                    item_saldo.StrTalla = item_lote.StrTalla;

                                    TblTallas talla = lista_tallas.Where(x => x.StrIdTalla.Equals(item_lote.StrTalla)).FirstOrDefault();

                                    if (talla != null)
                                    {
                                        item_saldo.TallaDescripcion = talla.StrDescripcion;
                                        item_saldo.OrdenTalla = talla.IntOrden;
                                    }

                                    item_saldo.StrColor = item_lote.StrColor;

                                    TblColores color = lista_colores.Where(x => x.StrIdColor.Equals(item_lote.StrColor)).FirstOrDefault();

                                    if (color != null)
                                    {
                                        item_saldo.ColorDescripcion = color.StrDescripcion;
                                        item_saldo.OrdenColor = color.IntOrden;
                                    }
                                }

                                item_saldo.Estado = item_lote.IntEstado;
                                item_saldo.OrdenLote = item_lote.IntOrden;

                                string atributos = "{";

                                if (parametros_empresa.IntInventarioLote == 1) { atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_lote, item_saldo.StrLote); }
                                if (parametros_empresa.IntInvTalla == 1) { atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_talla, item_saldo.TallaDescripcion); }
                                if (parametros_empresa.IntInvColor == 1) { atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_color, item_saldo.ColorDescripcion); }

                                atributos = atributos + "}";

                                dynamic obj_atributos = JsonConvert.DeserializeObject<dynamic>(atributos);
                                item_saldo.AtributosProducto = obj_atributos;

                                item_producto.InventarioProducto.Add(item_saldo);
                            }

                            item_producto.InventarioProducto = item_producto.InventarioProducto.Where(x => x.Estado == 1).ToList();
                            item_producto.SaldoInventario = item_producto.InventarioProducto.Sum(x => (x.IntCantidadFinal.HasValue) ? x.IntCantidadFinal.Value : 0);
                        }
                    }
                    else
                    {
                        List<InventarioBodega> inventario_bodegas = new List<InventarioBodega>();
                        Inventario item_saldo = new Inventario();

                        foreach (var bodega in lista_bodegas)
                        {
                            List<Sp_Inventario_Result> inv_producto_list = ctrl_inventarios.Consultar(item.StrIdProducto, bodega, "*", "*", "*");
                            Sp_Inventario_Result inv_producto = inv_producto_list.FirstOrDefault();

                            if (inv_producto != null)
                            {
                                item_saldo.IntCantidadFinal = inv_producto_list.Where(x => x.IntCantidadFinal > 0).Sum(x => (x.IntCantidadFinal.HasValue) ? x.IntCantidadFinal.Value : 0);
                                item_saldo.IntEmpresa = inv_producto.IntEmpresa.Value;
                                item_saldo.StrIdProducto = inv_producto.StrIdProducto;
                                item_saldo.IntBodega = inv_producto.IntBodega;
                                item_saldo.StrLote = (!string.IsNullOrWhiteSpace(inv_producto.StrLote)) ? inv_producto.StrLote : "0";
                                item_saldo.IntAno = inv_producto.IntAno.Value;
                                item_saldo.IntPeriodo = inv_producto.IntPeriodo.Value;
                                item_saldo.StrTalla = (!string.IsNullOrWhiteSpace(inv_producto.StrTalla)) ? inv_producto.StrTalla : "0";
                                item_saldo.StrColor = (!string.IsNullOrWhiteSpace(inv_producto.StrColor)) ? inv_producto.StrColor : "0";
                                item_saldo.IntValorFinal = inv_producto.IntValorFinal;
                                item_saldo.StrSKU = inv_producto.StrSKU;
                                item_saldo.StrEAN = inv_producto.StrEAN;
                                item_saldo.VencimientoLote = inv_producto.VencimientoLote;
                                item_saldo.ColorDescripcion = inv_producto.ColorDescripcion;
                                item_saldo.TallaDescripcion = inv_producto.TallaDescripcion;
                                item_saldo.PrecioLote = inv_producto.PrecioLote;
                                item_saldo.Estado = inv_producto.Estado;
                                item_saldo.OrdenLote = inv_producto.OrdenLote;
                                item_saldo.OrdenColor = inv_producto.OrdenColor;
                                item_saldo.OrdenTalla = inv_producto.OrdenTalla;

                                string atributos = "{";

                                if (parametros_empresa.IntInventarioLote == 1) { atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_lote, item_saldo.StrLote); }
                                if (parametros_empresa.IntInvTalla == 1) { atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_talla, item_saldo.TallaDescripcion); }
                                if (parametros_empresa.IntInvColor == 1) { atributos = string.Format("{0}'{1}':'{2}',", atributos, descripcion_color, item_saldo.ColorDescripcion); }

                                atributos = atributos + "}";

                                dynamic obj_atributos = JsonConvert.DeserializeObject<dynamic>(atributos);
                                item_saldo.AtributosProducto = obj_atributos;

                                InventarioBodega item_inv_bodega = new InventarioBodega();
                                item_inv_bodega.IntBodega = inv_producto.IntBodega;
                                item_inv_bodega.IntCantidadBodega = (item_saldo.IntCantidadFinal.HasValue) ? item_saldo.IntCantidadFinal.Value : 0;

                                TblBodegas datos_bodega = ctrl_bodegas.Consultar(inv_producto.IntBodega);

                                if (datos_bodega != null)
                                    item_inv_bodega.StrBodega = datos_bodega.StrBodega;

                                if (item_saldo.IntCantidadFinal > 0)
                                    inventario_bodegas.Add(item_inv_bodega);
                            }
                        }

                        if (inventario_bodegas.Count > 0)
                        {
                            item_producto.SaldoInventario = inventario_bodegas.Sum(x => x.IntCantidadBodega);
                            item_saldo.IntCantidadFinal = inventario_bodegas.Sum(x => x.IntCantidadBodega);
                            item_saldo.InventarioBodegas = inventario_bodegas;
                        }

                        item_producto.InventarioProducto = new List<Inventario>();
                        item_producto.InventarioProducto.Add(item_saldo);
                    }

                    if (captura_precio_lista)
                    {
                        item_producto.Precio = precio_lista;
                        item_producto.Precio2 = precio_lista;
                    }

                    item_producto.CodigoControl = Regex.Replace(item.StrIdProducto, @"[^0-9A-Za-z ,]", "").Replace(" ", "");
                    item_producto.ManejaLote = item.IntManLote;
                    item_producto.ManejaKardex = item.IntKardex;

                    item_producto.CodigoProducto = item.StrIdProducto;
                    item_producto.CodigoAlterno = (!string.IsNullOrWhiteSpace(item.StrCodAlterno)) ? item.StrCodAlterno : item.StrIdProducto;
                    item_producto.TipoCodigoPrducto = (!item_producto.CodigoProducto.Equals(item_producto.CodigoAlterno)) ? parametros_empresa.IntCodigoProductoEcommerce : (short)0;
                    item_producto.StrDescripcionUrlEcomerce = item.StrDescripcionUrlEcomerce;
                    item_producto.DescripcionProducto = item.StrDescripcion;
                    item_producto.CodigoUnidadPrincipal = item.StrUnidad;
                    item_producto.PorcentajeIva = (item.TblIvas.intValor.HasValue) ? item.TblIvas.intValor.Value : 0;

                    item_producto.IdSeguridad = item.IdSeguridad;
                    item_producto.DescrcipcionCorta = item.StrDescripcionCorta;

                    item_producto.Alto = item.IntAlto;
                    item_producto.Largo = item.IntLargo;
                    item_producto.Ancho = item.IntAncho;
                    item_producto.Peso = item.IntPeso;

                    #region Imagenes

                    List<TblImagenes> imagenes_productos = _imagenes.ConsultarPorTablayCodigo("TblProductos", item.StrIdProducto);


                    try
                    {
                        Guid img = imagenes_productos.Where(x => x.IntOrden == 0).Select(x => x.IdSeguridad).FirstOrDefault();
                        item_producto.ImagenPresentacion = string.Format("{0}/{1}.png", ruta_publica, img.ToString());
                    }
                    catch (Exception)
                    {

                    }


                    if (imagenes_productos != null)
                    {
                        item_producto.Imagenes = imagenes_productos.Where(x => x.IntOrden > 0).Select(d => new Imagenes
                        {
                            IntOrden = d.IntOrden,
                            imagen = string.Format("{0}/{1}.png", ruta_publica, d.IdSeguridad)
                        }).ToList();
                    }

                    #endregion

                    //Información Parametro1 del producto
                    if (item.TblProdParametro1 != null)
                    {
                        item_producto.Prm1Codigo = item.TblProdParametro1.StrIdPParametro1;
                        item_producto.Prm1Descripcion = item.TblProdParametro1.StrDescripcion;
                    }
                    else
                    {
                        TblProdParametro1 datos_prm1 = ctrl_prm1.Consultar(item.StrParam1);

                        if (datos_prm1 != null)
                        {
                            item_producto.Prm1Codigo = datos_prm1.StrIdPParametro1;
                            item_producto.Prm1Descripcion = datos_prm1.StrDescripcion;
                        }
                    }

                    List<TblProductosXCategoria> tbl_categorias = new List<TblProductosXCategoria>();
                    List<TblProductosXCategoria> categorias_productos = null;
                    //Información Categorias del producto
                    if (item.TblProductosXCategoria != null)
                    {
                        categorias_productos = item.TblProductosXCategoria.Where(x => x.IntValor == true).ToList();

                        if (categorias_productos != null)
                            tbl_categorias.AddRange(categorias_productos);
                    }
                    else
                    {
                        categorias_productos = ctrl_categorias_producto.Consultar(item.StrIdProducto);

                        if (categorias_productos != null)
                            tbl_categorias.AddRange(categorias_productos);
                    }

                    item_producto.ListaCategorias = new List<Categorias>();
                    foreach (var item_cat in tbl_categorias)
                    {
                        Categorias datos_categoria = new Categorias();

                        datos_categoria.Codigo = item_cat.StrCategoria;



                        if (item_cat.TblCategoriasProd != null)
                        {
                            datos_categoria.Descripcion = item_cat.TblCategoriasProd.StrDescripcion;

                            try
                            {
                                datos_categoria.StrIdCategoriaPadre = item_cat.TblCategoriasProd.StrIdCategoriaPadre;
                                datos_categoria.StrCategoriaPadre = ctrl_categoria.Consultar(item_cat.TblCategoriasProd.StrIdCategoriaPadre).StrDescripcion;
                            }
                            catch (Exception)
                            {
                            }
                        }
                        else
                        {
                            TblCategoriasProd datos_cat = ctrl_categoria.Consultar(item_cat.StrCategoria);

                            if (datos_cat != null)
                            {
                                datos_categoria.Descripcion = datos_cat.StrDescripcion;
                                try
                                {
                                    datos_categoria.StrIdCategoriaPadre = datos_cat.StrIdCategoriaPadre;
                                    datos_categoria.StrCategoriaPadre = ctrl_categoria.Consultar(datos_cat.StrIdCategoriaPadre).StrDescripcion;
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }
                        item_producto.ListaCategorias.Add(datos_categoria);
                    }

                    respuesta.Add(item_producto);

                }

                if (filtra_precios)
                    respuesta = respuesta.Where(x => x.Precio >= menor_precio && x.Precio <= mayor_precio).ToList();

                return respuesta;
            }
            catch (Exception excepcion)
            {
                Utilitario.Almacenar("Error: ConsultarEcommercePlugin" + excepcion.Message, "8888");
                Utilitario.Almacenar("Error: ConsultarEcommercePlugin" + excepcion.StackTrace, "8888");
                string msg_inner = (excepcion.InnerException != null) ? excepcion.InnerException.Message : string.Empty;
                string stack = (excepcion.StackTrace != null) ? excepcion.StackTrace : string.Empty;
                string mensaje_exc = string.Format("{0} - {1} - {2}", excepcion.Message, msg_inner, stack);

                throw new ApplicationException(mensaje_exc, excepcion.InnerException);
            }
        }


        /// <summary>
        /// Obtiene el precio según la lista indicada.
        /// si el parametro lista_precio es igual a cero, obtiene la lista de la compañía
        /// si esta se encuentra en cero, captura la 1 por defecto
        /// </summary>
        /// <param name="producto"></param>
        /// <param name="lista_precio"></param>
        /// <returns></returns>
        public decimal PrecioPorLista(TblProductos producto, int lista_precio = 0)
        {
            try
            {
                decimal precio_lista = 0;
                if (lista_precio == 0)
                {
                    Ctrl_Compania ctrl_param_cia = new Ctrl_Compania(autenticacion);
                    TblParametrosCia datos_cia = ctrl_param_cia.Consultar();

                    lista_precio = (datos_cia.IntListaPreciosDef == 0) ? 1 : datos_cia.IntListaPreciosDef;
                }

                if (lista_precio == 0)
                    lista_precio = 1;

                //Obtiene el precio del producto según la lista configurada en los parametros de la compañía
                string col_precio = string.Format("IntPrecio{0}", lista_precio);
                PropertyDescriptorCollection cols = TypeDescriptor.GetProperties((producto));
                PropertyDescriptor campo = cols.Find(col_precio, true);
                precio_lista = Convert.ToDecimal(campo.GetValue(producto));

                return precio_lista;
            }
            catch (Exception Exception)
            {
                throw new ApplicationException(Exception.Message, Exception.InnerException);
            }
        }

        /// <summary>
        /// Valida el saldo de inventario y genera la clave de seguridad de un producto.
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public ProductoEcommerce ValidarCantProductoEcommerce(ProductoEcommerce producto)
        {
            try
            {
                Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas parametros_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                string codigo_bodega = "*";

                if (parametros_empresa.IntF8SoloBodega == 1)
                    codigo_bodega = parametros_empresa.StrBodegaDocEcommerce;

                TblTransacciones transaccion = new TblTransacciones();
                Ctrl_Transacciones ctrl_transaccion = new Ctrl_Transacciones(autenticacion);
                transaccion = ctrl_transaccion.Consultar(parametros_empresa.StrTransaccionDocEcommerce);

                if (transaccion.IntControlExistencias > 1)
                {

                    Ctrl_Inventarios ctrl_inventarios = new Ctrl_Inventarios(autenticacion);

                    //Proceso de inventario
                    List<Sp_Inventario_Result> saldos_producto = ctrl_inventarios.Consultar(producto.CodigoProducto, codigo_bodega, producto.CodigoLoteSeleccion, producto.CodigoTallaSeleccion, producto.CodigoColorSeleccion);

                    producto.SaldoInventario = 0;

                    producto.ProductoAgotado = false;
                    producto.CantidadNoDisponible = false;
                    producto.MensajeDisponibilidad = string.Empty;

                    foreach (var item_saldo in saldos_producto)
                    {
                        if (item_saldo.IntCantidadFinal.Value > 0)
                            producto.SaldoInventario = producto.SaldoInventario + ((item_saldo.IntCantidadFinal.HasValue) ? item_saldo.IntCantidadFinal.Value : 0);
                    }

                    if (producto.SaldoInventario <= 0)
                    {
                        producto.MensajeDisponibilidad = "Agotado";
                        producto.ProductoAgotado = true;
                    }
                    else if (producto.CantidadProducto > producto.SaldoInventario)
                    {
                        producto.MensajeDisponibilidad = "Cantidad no Disponible";
                        producto.CantidadNoDisponible = true;
                    }

                }
                else
                {
                    producto.ProductoAgotado = false;
                    producto.CantidadNoDisponible = false;
                }

                Ctrl_ValidacionesEcommerce ctrl_ecommerce = new Ctrl_ValidacionesEcommerce();
                producto.ClaveSeguridad = ctrl_ecommerce.GenerarClave(producto);

                return producto;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<ProductoEcommerce> ValidarListaEcommerce(List<ProductoEcommerce> lista_ecommerce)
        {
            try
            {
                List<ProductoEcommerce> lista_retorno = new List<ProductoEcommerce>();

                Ctrl_ValidacionesEcommerce ctrl_validaciones = new Ctrl_ValidacionesEcommerce();
                ctrl_validaciones.ValidarItems(lista_ecommerce);

                foreach (var item in lista_ecommerce)
                {
                    lista_retorno.Add(ValidarCantProductoEcommerce(item));
                }

                return lista_retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Consulta de Saldos de Productos
        /// </summary>
        /// <param name="id_producto">id de producto</param>
        /// <returns>Resultado de sp de consulta de saldos en json</returns>
        public ObjectResult<Sp_SaldosProductos_Result> ConsultarSaldos(string id_producto)
        {

            var datos = context.Sp_SaldosProductos(id_producto, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            return datos;
        }


        /// <summary>
        /// Consulta las entradas de un Producto
        /// </summary>
        /// <param name="id_producto">id de producto</param>
        /// <returns>Rusultado de sp de consulta de entradas en json</returns>
        public ObjectResult<Sp_EntradasProductos_Result> ConsultarEntradas(string id_producto)
        {

            ObjectResult<Sp_EntradasProductos_Result> datos = context.Sp_EntradasProductos(id_producto, autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            return datos;
        }

        /// <summary>
        /// Consulta las salidas de un Producto
        /// </summary>
        /// <param name="id_producto">id de producto</param>
        /// <returns>Rusultado de sp de consulta de salidas en json</returns>
        public ObjectResult<Sp_SalidasProductos_Result> ConsultarSalidas(string id_producto)
        {

            var datos = context.Sp_SalidasProductos(id_producto, autenticacion.App_Parametros.UsuarioCodigoEmpresa);

            return datos;
        }

        #region Productos_Kardex
        public List<TblProductos> ConsultarKardex()
        {
            context.Configuration.LazyLoadingEnabled = false;
            var datos = (from item in context.TblProductos.AsNoTracking()
                         where item.IntKardex == 1
                         && item.IntVigente == 1
                         select item).ToList();

            return datos;
        }

        #endregion

        #region ConsultarCodigo
        /// <summary>
        /// Obtiene el producto por el codigo
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoItem(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblProductos prod = (from item in context.TblProductos
                                     where item.StrIdProducto.Equals(producto)
                                     select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrIdProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = GetProductoAuxiliar(producto, tercero);
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el codigo del producto por el codigo auxiliar
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoAuxiliar(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblProductos prod = (from item in context.TblProductos
                                     where item.Strauxiliar.Equals(producto)
                                     select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrIdProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = GetProductoCodigoAlterno(producto, tercero);
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el codigo del producto por el codigo alterno
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoCodigoAlterno(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblProductos prod = (from item in context.TblProductos
                                     where item.StrCodAlterno.Equals(producto)
                                     select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrIdProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = GetProductoEquivalente(producto, tercero, false);
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el codigo del producto por la tabla de equivalentes
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoEquivalente(string producto, string tercero, bool soloEquivalente = false)
        {
            string codigo = "";
            try
            {
                TblProductosEquivalentes prod = (from item in context.TblProductosEquivalentes
                                                 where item.StrEquivalente.Equals(producto)
                                                 select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    if (soloEquivalente)
                    {
                        codigo = "";
                    }
                    else
                    {
                        codigo = GetProductoLote(producto, tercero);
                    }
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el codigo del producto por lote
        /// </summary>
        /// <param name="producto"></param>
        /// <param name="soloEquivalente"></param>
        /// <returns></returns>
        public string GetProductoLote(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblLotes prod = (from item in context.TblLotes
                                 where item.StrLote.Equals(producto)
                                 select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = GetProductoLoteXEan(producto, tercero);
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el producto por el ean del lote
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoLoteXEan(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblLotes prod = (from item in context.TblLotes
                                 where item.StrEAN.Equals(producto)
                                 select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = GetProductoLoteXSku(producto, tercero);
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el producto por el sku del lote
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoLoteXSku(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblLotes prod = (from item in context.TblLotes
                                 where item.StrSKU.Equals(producto)
                                 select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = GetProductoTercero(producto, tercero);
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene el producto por el tercero
        /// </summary>
        /// <param name="producto"></param>
        /// <returns></returns>
        public string GetProductoTercero(string producto, string tercero)
        {
            string codigo = "";
            try
            {
                TblProductosTercero prod = (from item in context.TblProductosTercero
                                            where item.StrRefTercero.Equals(producto)
                                            && item.StrTercero.Equals(tercero)
                                            select item).FirstOrDefault();

                if (prod != null)
                {
                    codigo = prod.StrProducto;
                }

                if (string.IsNullOrEmpty(codigo))
                {
                    codigo = producto;
                }

                return codigo;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        #endregion

        #endregion

        #region Insertar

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


                #region Validar Edición 
                //Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
                //es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
                if (autenticacion.App_Edicion_Codigo < 1)
                {
                    objeto.StrUndCompra = "0";
                    objeto.StrProveedor = "0";
                    objeto.StrMoneda = "0";
                    objeto.StrLinea = "0";
                    objeto.StrGrupo = "0";
                    objeto.StrClase = "0";
                    objeto.StrTipo = "0";
                    objeto.StrParam1 = "0";
                    objeto.StrParam2 = "0";
                    objeto.StrParam3 = "0";
                    objeto.StrParam4 = "0";
                    objeto.StrParam5 = "0";
                    objeto.StrParam6 = "0";
                    objeto.StrParam7 = "0";
                    objeto.StrParam8 = "0";
                    objeto.StrParam9 = "0";
                    objeto.StrPParametro1 = "0";
                    objeto.StrPParametro2 = "0";
                    objeto.StrPParametro3 = "0";
                    objeto.StrPParametro4 = "0";
                    objeto.StrPParametro5 = "0";
                    objeto.StrPParametro6 = "0";
                    objeto.IntPuntos = 0;
                    objeto.IntVigente = 1;
                }

                objeto.IntVigente = 1;
                objeto.StrCodAlterno = objeto.StrIdProducto;
                objeto.StrProductoPpal = objeto.StrIdProducto;
                objeto.StrUndCompra = objeto.StrUnidad;
                objeto.StrOrden = objeto.StrIdProducto;

                #endregion

                objeto.DatFechaAct = DateTime.Now;

                if (string.IsNullOrWhiteSpace(objeto.StrConceptoPago))
                    objeto.StrConceptoPago = "0";

                objeto_retorno = this.Add(objeto);
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        public List<string> InsertarDesdeEcommerce(List<ProductoEcommerce> lista_items)
        {
            try
            {
                List<string> lista_excepciones = new List<string>();

                Ctrl_Unidades ctrl_unidades = new Ctrl_Unidades(autenticacion);
                Ctrl_TarifasIva ctrl_ivas = new Ctrl_TarifasIva(autenticacion);
                Ctrl_ProdParametro1 ctrl_prm1 = new Ctrl_ProdParametro1(autenticacion);

                Ctrl_Categorias ctrl_categorias = new Ctrl_Categorias(autenticacion);
                Ctrl_ProductosCategoria ctrl_categorias_prod = new Ctrl_ProductosCategoria(autenticacion);
                Ctrl_Imagenes ctrl_imagenes = new Ctrl_Imagenes(autenticacion);
                Ctrl_ProductosLote ctrl_lote = new Ctrl_ProductosLote(autenticacion);
                Ctrl_Tallas ctrl_tallas = new Ctrl_Tallas(autenticacion);
                Ctrl_Colores ctrl_colores = new Ctrl_Colores(autenticacion);

                Ctrl_Empresas ctrl_empresa = new Ctrl_Empresas(autenticacion);
                TblEmpresas parametros_empresa = ctrl_empresa.Consultar(autenticacion.App_Parametros.UsuarioCodigoEmpresa);

                foreach (ProductoEcommerce item in lista_items)
                {
                    try
                    {
                        TblProductos producto_existe = Consultar(item.CodigoProducto);

                        TblProductos nuevo_producto = new TblProductos();

                        if (producto_existe != null)
                            nuevo_producto = producto_existe;

                        if (!string.IsNullOrWhiteSpace(item.StrDescripcionUrlEcomerce))
                        {

                            List<TblProductos> lista_productos = (from p in context.TblProductos
                                                                  where !p.StrIdProducto.Equals(item.CodigoProducto)
                                                                  && p.StrDescripcionUrlEcomerce.Equals(item.StrDescripcionUrlEcomerce)
                                                                  select p).ToList();

                            if (lista_productos.Count > 0)
                                throw new ApplicationException(string.Format("La URL Ecommerce del producto {0}, ya se encuentra asignada.", item.CodigoProducto));
                            else
                                nuevo_producto.StrDescripcionUrlEcomerce = item.StrDescripcionUrlEcomerce;
                        }

                        nuevo_producto.StrIdProducto = item.CodigoProducto;
                        nuevo_producto.StrCodAlterno = item.CodigoAlterno;
                        nuevo_producto.StrDescripcion = item.DescripcionProducto;
                        nuevo_producto.StrDescripcionCorta = item.DescrcipcionCorta;
                        nuevo_producto.IntPrecio1 = item.Precio;
                        nuevo_producto.IntAlto = Convert.ToInt32(item.Alto);
                        nuevo_producto.IntAncho = Convert.ToInt32(item.Ancho);
                        nuevo_producto.IntLargo = Convert.ToInt32(item.Largo);
                        nuevo_producto.IntPeso = item.Peso;
                        nuevo_producto.IntKardex = item.ManejaKardex;
                        nuevo_producto.IntManLote = item.ManejaLote;
                        nuevo_producto.IntDescuento = item.ValorDescuento;
                        nuevo_producto.IntVigente = 1;
                        nuevo_producto.IntHabilitarProd = 1;
                        nuevo_producto.IntImpuesto1 = (!string.IsNullOrWhiteSpace(parametros_empresa.TblImpuesto1Def) ? parametros_empresa.TblImpuesto1Def : "0");
                        nuevo_producto.IntImpuesto2 = (!string.IsNullOrWhiteSpace(parametros_empresa.TblImpuesto1Def) ? parametros_empresa.TblImpuesto1Def : "0");
                        nuevo_producto.IntRetencion = (!string.IsNullOrWhiteSpace(parametros_empresa.TblRetencionFteDef) ? parametros_empresa.TblRetencionFteDef : "0");

                        TblUnidades unidad_producto = ctrl_unidades.Consultar(item.CodigoUnidadPrincipal);
                        if (unidad_producto != null)
                            nuevo_producto.StrUnidad = item.CodigoUnidadPrincipal;
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(parametros_empresa.TblUnidadesDef))
                                nuevo_producto.StrUnidad = parametros_empresa.TblUnidadesDef;
                            else
                                throw new ApplicationException(string.Format("No se encontró la unidad con código {0} para el producto {1}.", item.CodigoUnidadPrincipal, item.CodigoProducto));
                        }

                        TblIvas iva_producto = ctrl_ivas.ConsultarPorValor(item.PorcentajeIva).FirstOrDefault();
                        if (iva_producto != null)
                            nuevo_producto.IntIva = iva_producto.IntIdIva;
                        else
                            throw new ApplicationException(string.Format("No se encontró el IVA con valor {0} para el producto {1}.", item.ValorIva, item.CodigoProducto));

                        TblProdParametro1 prm1_producto = ctrl_prm1.Consultar(item.Prm1Codigo);
                        if (prm1_producto != null)
                            nuevo_producto.StrParam1 = item.Prm1Codigo;
                        else
                            throw new ApplicationException(string.Format("No se encontró el parámetro1 con código {0} para el producto {1}.", item.Prm1Codigo, item.CodigoProducto));

                        //Almacena o actualiza el producto.
                        if (producto_existe == null)
                        {
                            nuevo_producto = Insertar(nuevo_producto);

                            if (item.InventarioProducto == null)
                                item.InventarioProducto = new List<Inventario>();

                            Inventario lote_Defecto = new Inventario();
                            lote_Defecto.StrIdProducto = item.CodigoProducto;
                            lote_Defecto.StrLote = "0";
                            lote_Defecto.StrTalla = "0";
                            lote_Defecto.StrColor = "0";
                            lote_Defecto.PrecioLote = 0;
                            item.InventarioProducto.Add(lote_Defecto);

                            Ctrl_ProductosPresentacion ctrl_presentacion = new Ctrl_ProductosPresentacion(autenticacion);
                            TblPresentacion presentacion_producto = new TblPresentacion();
                            presentacion_producto.StrProducto = item.CodigoProducto;
                            presentacion_producto.StrUnidad = nuevo_producto.StrUnidad;
                            presentacion_producto.IntCantidad = 1;
                            ctrl_presentacion.Insertar(presentacion_producto);

                        }
                        else
                        {
                            nuevo_producto = Actualizar(nuevo_producto);
                        }

                        ctrl_categorias_prod.EliminarPorProducto(nuevo_producto.StrIdProducto);
                        ctrl_imagenes.EliminarPorProducto(nuevo_producto.StrIdProducto);

                        //Procesa las categorias asociadas al producto.
                        foreach (Categorias item_categorias in item.ListaCategorias)
                        {
                            try
                            {
                                TblCategoriasProd cat_prod = ctrl_categorias.Consultar(item_categorias.Codigo);
                                if (cat_prod != null)
                                {
                                    TblProductosXCategoria nueva_categoria = new TblProductosXCategoria();
                                    nueva_categoria.IdSeguridad = Guid.NewGuid();
                                    nueva_categoria.StrProducto = item.CodigoProducto;
                                    nueva_categoria.StrCategoria = item_categorias.Codigo;
                                    nueva_categoria.IntValor = true;

                                    try
                                    {
                                        TblProductosXCategoria categoria_asociada = ctrl_categorias_prod.Consultar(item.CodigoProducto, item_categorias.Codigo);

                                        if (categoria_asociada == null)
                                            ctrl_categorias_prod.Insertar(nueva_categoria);
                                        else
                                            ctrl_categorias_prod.Actualizar(nueva_categoria);
                                    }
                                    catch (Exception)
                                    {
                                        lista_excepciones.Add(string.Format("Ocurrió un error al asociar la categoria {0} al producto {1}.", nueva_categoria.StrCategoria, item.CodigoProducto));
                                    }

                                }
                                else
                                    throw new ApplicationException(string.Format("No se encontró la categoría con código {0} para ser asociada al producto {1}.", item_categorias.Codigo, item.CodigoProducto));

                            }
                            catch (Exception exception)
                            {
                                lista_excepciones.Add(exception.Message);
                            }
                        }

                        //Inserta imagen de presentación del producto
                        if (!string.IsNullOrWhiteSpace(item.ImagenPresentacion))
                        {
                            TblImagenes imagen_presentacion = new TblImagenes();
                            imagen_presentacion.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                            imagen_presentacion.StrTabla = "TblProductos";
                            imagen_presentacion.StrIdCodigo = item.CodigoProducto;
                            imagen_presentacion.IntOrden = 0;
                            imagen_presentacion.StrArchivo = string.Empty;

                            byte[] imageBytes = null;
                            try
                            {
                                using (var webClient = new WebClient())
                                {
                                    imageBytes = webClient.DownloadData(item.ImagenPresentacion);
                                }
                            }
                            catch (Exception) { }

                            try
                            {
                                if (imageBytes != null)
                                {
                                    imagen_presentacion.Imagen = imageBytes;
                                    ctrl_imagenes.Insertar(imagen_presentacion);
                                }
                            }
                            catch (Exception exception)
                            {
                                lista_excepciones.Add(string.Format("Ocurrió un error al insertar la imagen de presentación {0} del producto {1}.", imagen_presentacion.Imagen, item.CodigoProducto));
                            }
                        }

                        //Inserta imagenes del producto
                        if (item.Imagenes != null)
                        {
                            int orden = 1;
                            foreach (Imagenes item_imagenes in item.Imagenes)
                            {
                                TblImagenes imagen_producto = new TblImagenes();
                                imagen_producto.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                                imagen_producto.StrTabla = "TblProductos";
                                imagen_producto.StrIdCodigo = item.CodigoProducto;
                                imagen_producto.IntOrden = orden;
                                imagen_producto.StrArchivo = string.Empty;

                                byte[] imageBytes = null;

                                try
                                {
                                    using (var webClient = new WebClient())
                                    {
                                        imageBytes = webClient.DownloadData(item_imagenes.imagen);
                                    }
                                }
                                catch (Exception) { }

                                if (imageBytes != null)
                                {
                                    try
                                    {
                                        imagen_producto.Imagen = imageBytes;
                                        ctrl_imagenes.Insertar(imagen_producto);
                                        orden++;
                                    }
                                    catch (Exception exception)
                                    {
                                        lista_excepciones.Add(string.Format("Ocurrió un error al insertar la imagen {0} del producto {1}.", imagen_producto.Imagen, item.CodigoProducto));
                                    }
                                }
                            }
                        }


                        //Inserta los lotes del producto
                        if (item.InventarioProducto != null)
                        {
                            foreach (var item_lotes in item.InventarioProducto)
                            {
                                try
                                {
                                    TblLotes lote_producto = ctrl_lote.Consultar(item.CodigoProducto, item_lotes.StrLote, item_lotes.StrTalla, item_lotes.StrColor);

                                    if (lote_producto == null)
                                    {
                                        TblTallas talla_lote = ctrl_tallas.Consultar(item_lotes.StrTalla);
                                        if (talla_lote == null)
                                            throw new ApplicationException(string.Format("No se encontró la talla con código {0} para el producto {1}.", item_lotes.StrTalla, item.CodigoProducto));

                                        TblColores color_lote = ctrl_colores.Consultar(item_lotes.StrColor);
                                        if (color_lote == null)
                                            throw new ApplicationException(string.Format("No se encontró la color con código {0} para el producto {1}.", item_lotes.StrColor, item.CodigoProducto));

                                        TblLotes nuevo_lote = new TblLotes();
                                        nuevo_lote.StrProducto = item.CodigoProducto;
                                        nuevo_lote.StrLote = item_lotes.StrLote;
                                        nuevo_lote.StrTalla = item_lotes.StrTalla;
                                        nuevo_lote.StrColor = item_lotes.StrColor;
                                        nuevo_lote.IntEstado = 1;
                                        nuevo_lote.IntPrecio = item_lotes.PrecioLote;
                                        nuevo_lote.StrUbicacion = parametros_empresa.IntUbicacionLote.ToString();
                                        nuevo_lote.StrUltUbicacion = parametros_empresa.IntUltUbicacionLote.ToString();
                                        nuevo_lote.StrUsuarioUbico = parametros_empresa.IntUsuarioLote.ToString();

                                        try
                                        {
                                            ctrl_lote.Insertar(nuevo_lote);
                                        }
                                        catch (Exception exception)
                                        {
                                            lista_excepciones.Add(string.Format("Ocurrió un error al insertar la variación {0} - {1} - {2} del producto {3}.", item_lotes.StrLote, item_lotes.StrTalla, item_lotes.StrColor, item.CodigoProducto));
                                        }

                                    }
                                }
                                catch (Exception exception)
                                {
                                    lista_excepciones.Add(exception.Message);
                                }

                            }
                        }
                    }
                    catch (Exception exception)
                    {
                        lista_excepciones.Add(exception.Message);
                    }
                }

                return lista_excepciones;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        #region Actualizar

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


                #region Validar Edición 
                //Si la edición es mayor a 1 entonces podemos actualizar ese campo, de lo contrario
                //es mejor dejar el campo con su valor por defecto ya que la vista enviaria un null o undefined
                if (autenticacion.App_Edicion_Codigo >= 1)
                {
                    objeto_retorno.StrLinea = objeto.StrLinea;
                    objeto_retorno.StrGrupo = objeto.StrGrupo;
                    objeto_retorno.StrClase = objeto.StrClase;
                    objeto_retorno.StrTipo = objeto.StrTipo;
                    objeto_retorno.StrUndCompra = objeto.StrUndCompra;
                    objeto_retorno.StrMoneda = objeto.StrMoneda;
                    objeto_retorno.StrCodAlterno = objeto.StrCodAlterno;
                    objeto_retorno.StrProveedor = objeto.StrProveedor;
                    objeto_retorno.StrOrden = objeto.StrOrden;
                    objeto_retorno.StrProductoPpal = objeto.StrProductoPpal;
                    objeto_retorno.IntPrecio2 = objeto.IntPrecio2;
                    objeto_retorno.IntPrecio3 = objeto.IntPrecio3;
                    objeto_retorno.IntPrecio4 = objeto.IntPrecio4;
                    objeto_retorno.IntPrecio5 = objeto.IntPrecio5;
                    objeto_retorno.IntPrecio6 = objeto.IntPrecio6;
                    objeto_retorno.IntPrecio7 = objeto.IntPrecio7;
                    objeto_retorno.IntPrecio8 = objeto.IntPrecio8;
                    objeto_retorno.IntPrecioCompra = objeto.IntPrecioCompra;
                    objeto_retorno.IntCapturaCantidad = objeto.IntCapturaCantidad;
                    objeto_retorno.IntKardex = objeto.IntKardex;
                    objeto_retorno.IntMovil = objeto.IntMovil;
                    objeto_retorno.IntMarcado = objeto.IntMarcado;
                    objeto_retorno.IntPuntos = objeto.IntPuntos;
                    objeto_retorno.IntIca = objeto.IntIca;
                    objeto_retorno.IntVigente = objeto.IntVigente;
                    objeto_retorno.IntIvaMonofasico = objeto.IntIvaMonofasico;
                    objeto_retorno.IntActualizaPrecio = objeto.IntActualizaPrecio;
                    objeto_retorno.IntListaChequeo = objeto.IntListaChequeo;
                    objeto_retorno.IntDescuento = objeto.IntDescuento;
                }

                if (autenticacion.App_Edicion_Codigo > 1)
                {
                    objeto_retorno.IntPorDesc2 = objeto.IntPorDesc2;
                    objeto_retorno.IntPorDesc3 = objeto.IntPorDesc3;
                    objeto_retorno.IntPorDesc4 = objeto.IntPorDesc4;
                    objeto_retorno.IntPorDesc5 = objeto.IntPorDesc5;
                    objeto_retorno.IntPorDesc6 = objeto.IntPorDesc6;
                    objeto_retorno.IntPorDesc7 = objeto.IntPorDesc7;
                    objeto_retorno.IntPorDesc8 = objeto.IntPorDesc8;
                    objeto_retorno.IntManLote = objeto.IntManLote;

                    objeto_retorno.StrParam1 = objeto.StrParam1;
                    objeto_retorno.StrParam2 = objeto.StrParam2;
                    objeto_retorno.StrParam3 = objeto.StrParam3;
                    objeto_retorno.StrParam4 = objeto.StrParam4;
                    objeto_retorno.StrParam5 = objeto.StrParam5;
                    objeto_retorno.StrParam6 = objeto.StrParam6;
                    objeto_retorno.StrParam7 = objeto.StrParam7;
                    objeto_retorno.StrParam8 = objeto.StrParam8;
                    objeto_retorno.StrParam9 = objeto.StrParam9;

                    objeto_retorno.StrPParametro1 = objeto.StrPParametro1;
                    objeto_retorno.StrPParametro2 = objeto.StrPParametro2;
                    objeto_retorno.StrPParametro3 = objeto.StrPParametro3;
                    objeto_retorno.StrPParametro4 = objeto.StrPParametro4;
                    objeto_retorno.StrPParametro5 = objeto.StrPParametro5;
                    objeto_retorno.StrPParametro6 = objeto.StrPParametro6;
                    objeto_retorno.StrConceptoPago = objeto.StrConceptoPago;
                }
                #endregion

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
                        HGICtrlAdministrativo.Ctrl_ProductosPresentacion _presentacion = new HGICtrlAdministrativo.Ctrl_ProductosPresentacion(autenticacion);
                        presentacion = _presentacion.Insertar(presentacion);
                    }
                }

                #endregion

                objeto_retorno.IntVigente = objeto.IntVigente;
                objeto_retorno.StrDescripcion = objeto.StrDescripcion;
                objeto_retorno.StrUnidad = objeto.StrUnidad;
                objeto_retorno.IntIva = objeto.IntIva;
                objeto_retorno.IntRetencion = objeto.IntRetencion;
                objeto_retorno.Strauxiliar = objeto.Strauxiliar;
                objeto_retorno.IntPrecio1 = objeto.IntPrecio1;
                objeto_retorno.IntAIU = objeto.IntAIU;
                objeto_retorno.IntPorDesc1 = objeto.IntPorDesc1;
                objeto_retorno.IntImpConsumo = objeto.IntImpConsumo;
                objeto_retorno.IntImpuesto1 = objeto.IntImpuesto1;
                objeto_retorno.IntImpuesto2 = objeto.IntImpuesto2;
                objeto_retorno.IntImpPlastico = objeto.IntImpPlastico;
                objeto_retorno.IntProductoExcluido = objeto.IntProductoExcluido;
                objeto_retorno.IntPeso = objeto.IntPeso;


                objeto_retorno = this.Edit(objeto_retorno);

                if (actualizar_presentacion == true)
                {
                    objeto_retorno.TblPresentacion.Add(presentacion);
                }


            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion

        #region Eliminar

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
                throw new ApplicationException(e.Message, e.InnerException);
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

        #endregion

        #region Servicios web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        ///  Obtiene el valor del Producto según la lista de precio.
        /// </summary>
        /// <param name="producto">producto</param>
        /// <param name="tipo_tercero">tipo_tercero</param>
        /// <returns>Producto según la lista de precio.</returns>
        public decimal ConsultarPrecioProducto(TblProductos producto, string tipo_tercero)
        {
            try
            {
                Ctrl_TiposTercero ctrl_tipo_tercero = new Ctrl_TiposTercero(autenticacion);

                TblTiposTercero tbl_tipo = ctrl_tipo_tercero.ConsultarLista(tipo_tercero).FirstOrDefault();

                if (tbl_tipo.IntPrecio == 0)
                    tbl_tipo.IntPrecio = 1;

                decimal valor = 0;

                string col_precio = string.Format("IntPrecio{0}", tbl_tipo.IntPrecio);

                PropertyDescriptorCollection cols = TypeDescriptor.GetProperties((producto));

                PropertyDescriptor campo = cols.Find(col_precio, true);

                valor = Convert.ToDecimal(campo.GetValue(producto));

                return valor;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Calcula el precio de venta del producto, aplicando los descuentos según la parametrización en el ERP.
        /// </summary>
        /// <param name="producto">producto</param>
        /// <param name="codigo_tercero">codigo_tercero</param>
        /// <param name="codigo_bodega">codigo_bodega</param>
        /// <param name="lote_producto">lote_producto</param>
        /// <param name="talla_producto">talla_producto</param>
        /// <param name="color_producto">color_producto</param>
        /// <param name="unidad_medida">unidad_medida</param>
        /// <param name="tran_doc">tran_doc</param>
        /// <param name="codigo_transaccion">codigo_transaccion</param>
        /// <param name="porcentaje_encabezado">porcentaje_encabezado</param>
        /// <param name="porcentaje_detalle">porcentaje_detalle</param>
        /// <param name="codigo_vinvulado">codigo_vinvulado</param>
        /// <param name="valor_unitario">valor_unitario</param>
        /// <param name="cantidad">cantidad</param>
        /// <param name="producto_gratis">producto_gratis</param>
        /// <param name="factor">factor</param>
        /// <returns>Calculo del precio de venta del producto</returns>
        [DataObjectMethod(DataObjectMethodType.Insert)]
        public ValoresProducto ProcesoPrecioVenta(TblProductos producto, string codigo_tercero, string codigo_bodega, string lote_producto, string talla_producto, string color_producto, string unidad_medida, TblTransacciones tran_doc = null, string codigo_transaccion = "", double porcentaje_encabezado = 0, double porcentaje_detalle = 0, string codigo_vinvulado = "0", double valor_unitario = 0, int cantidad = 1, bool producto_gratis = false, decimal factor = 0)
        {
            try
            {
                ObjVariablesGlobales obj_var_globales = new ObjVariablesGlobales();
                obj_var_globales.EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                obj_var_globales.IdAplicativo = autenticacion.App_Codigo;
                obj_var_globales.IdEdicion = autenticacion.App_Edicion_Codigo;
                obj_var_globales.AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                obj_var_globales.PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                obj_var_globales.MesActual = autenticacion.App_Parametros.UsuarioPeriodo;
                obj_var_globales.NombreAplicacion = Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(autenticacion.App_Codigo));
                obj_var_globales.BaseDatosSql = autenticacion.BD_Nombre;
                obj_var_globales.servidor_sql = autenticacion.BD_Servidor;
                obj_var_globales.base_datos = autenticacion.BD_Nombre;
                obj_var_globales.usuario_bd = autenticacion.BD_Usuario;
                obj_var_globales.clave_bd = autenticacion.BD_Clave;

                ValoresProducto valores_producto = new ValoresProducto();

                decimal valor_iva = 0;
                decimal porcentaje_iva = 0;
                double valor_descuento = 0;

                //LibreriaGlobalHGInet.Formato.ConfiguracionRegional.Predeterminar();

                // establecer conexión
                //Cl_Conexion.Establecer(this.IdAplicativo, this.Conexion.EmpresaNit, this.CodigoEmpresa, Fecha.GetFecha().Year, Fecha.GetFecha().Month, this.Usuario, this.Conexion.EmpresaServidor, this.Conexion.EmpresaBaseDatos, this.Conexion.UsuarioBaseDatos, this.Conexion.ClaveBaseDatos, this.Conexion.ModoAutenticacion.ToString());

                if (tran_doc == null)
                {
                    // obtiene la información de la transacción


                    DataTable Transacciones = Cl_FuncionesBD.GetTabla("TblTransacciones", codigo_transaccion, 0, ref obj_var_globales);

                    // convierte el DataTable al objeto
                    tran_doc = ConexionDatosHGInet.Convertir.DataTableToList2<TblTransacciones>(Transacciones).FirstOrDefault();
                }

                if (tran_doc.IntGratis == 1 && producto_gratis)
                    producto_gratis = true;
                else
                    producto_gratis = false;


                decimal precio_unitario = 0;
                //Si llega diferente de 0 el valor_unitario es por que la transaccion permite cambiarlo y con ese se debe calcular los demas valores
                if (valor_unitario == 0)
                {
                    if (string.IsNullOrEmpty(unidad_medida))
                        unidad_medida = producto.StrUnidad;
                    Cl_FuncionesDocErp cl_FuncionesDocErp = new Cl_FuncionesDocErp(autenticacion);
                    //Obtiene el precio unitario base del producto segun parametrizacion del producto, tercero y transaccion.
                    precio_unitario = cl_FuncionesDocErp.ProductoVrUnitario(codigo_bodega, codigo_tercero, codigo_vinvulado, producto.StrIdProducto, lote_producto, "", "", cantidad, Cl_Fecha.GetFecha(), tran_doc.IntIdTransaccion);
                }
                else
                {

                    precio_unitario = (decimal)valor_unitario;
                }
                double porcentaje_descuento = 0;

                if (!producto_gratis)
                {
                    //Obtiene el porcentaje de descuento del producto según la parametrización
                    porcentaje_descuento = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(codigo_tercero, codigo_vinvulado, producto.StrIdProducto, tran_doc.IntIdTransaccion, porcentaje_encabezado, porcentaje_detalle);

                    if (porcentaje_descuento == 0)
                    {
                        porcentaje_descuento = porcentaje_detalle;

                        valor_descuento = Cl_FuncionesDoc.GetVrDescuento((double)precio_unitario, cantidad, codigo_tercero, codigo_vinvulado, producto.StrIdProducto, tran_doc.IntIdTransaccion, porcentaje_encabezado, porcentaje_detalle, ref obj_var_globales);
                    }
                }

                Ctrl_TarifasImpto1 tarifa_imp_bd = new Ctrl_TarifasImpto1(autenticacion);
                

                //Valida si hay que calcular IVA al documento
                ObjVariablesGlobales obj_variables_globales = null;
                bool calcula_Iva = Cl_FuncionesBD.GetTerceroIva(codigo_tercero, tran_doc.IntIdTransaccion, ref obj_variables_globales);

                if (calcula_Iva)
                {
                    if (tran_doc.IntIvaIncluido == 1)
                    {
                        valores_producto.PrecioFinal = (double)precio_unitario;

                        //porcentaje iva 
                        porcentaje_iva = producto.TblIvas.intValor.Value;

                        decimal porcentaje_imp1 = 0, porcentaje_imp2 = 0;

                        if (producto.IntAIU == 5)
                        {
                            if (tran_doc.IntManImpuesto2 == 1)
                            {
                                valores_producto.ValorImpuesto2 = cantidad * producto.IntImpConsumo;
                                precio_unitario = precio_unitario - (decimal)Convert.ToDouble(valores_producto.ValorImpuesto2);
                            }
                        }
                        else
                        {
                            //Aplica los valores de impuesto 1 y 2sobre el precio unitario base, según transacción e item de documento.
                            if (tran_doc.IntManImpuesto1 == 1)
                            {
                                if (producto.IntImpConsumo > 0)
                                {
                                    valores_producto.ValorImpuesto1 = cantidad * producto.IntImpConsumo;
                                    precio_unitario = precio_unitario - (decimal)Convert.ToDouble(valores_producto.ValorImpuesto1);
                                }
                                else
                                {
                                    TblImpuesto1 tarifaImpuesto1 = tarifa_imp_bd.ConsultarCodigo(producto.IntImpuesto1).FirstOrDefault();
                                    porcentaje_imp1 = tarifaImpuesto1.intValor;
                                }
                            }

                            if (tran_doc.IntManImpuesto2 == 1)
                            {
                                TblImpuesto1 tarifaImpuesto2 = tarifa_imp_bd.ConsultarCodigo(producto.IntImpuesto2).FirstOrDefault();
                                porcentaje_imp2 = tarifaImpuesto2.intValor;
                            }
                        }

                        double base_impuesto = 0;

                        if (valores_producto.ValorImpuesto1 > 0)
                            base_impuesto = ((double)cantidad * (double)precio_unitario * Convert.ToDouble(factor)) / (1 + (Convert.ToDouble(porcentaje_imp1) + Convert.ToDouble(porcentaje_imp2)));
                        else
                            base_impuesto = ((double)cantidad * (double)precio_unitario * Convert.ToDouble(factor)) / (1 + (Convert.ToDouble(porcentaje_imp1) + Convert.ToDouble(porcentaje_imp2) + Convert.ToDouble(porcentaje_iva)));


                        //Calcula el valor del descuento
                        if (porcentaje_descuento > 0)
                        {
                            valor_descuento = base_impuesto * porcentaje_descuento;
                        }
                        else
                        {
                            porcentaje_descuento = porcentaje_detalle;
                        }

                        //halla el valor del iva
                        valor_iva = Convert.ToDecimal(base_impuesto - valor_descuento) * porcentaje_iva;
                        precio_unitario = precio_unitario - (decimal)Convert.ToDouble(valor_iva);

                        if (tran_doc.IntManImpuesto1 == 1 && porcentaje_imp1 > 0)
                        {
                            valores_producto.ValorImpuesto1 = Convert.ToDecimal(base_impuesto - valor_descuento) * porcentaje_imp1;
                            precio_unitario = precio_unitario - (decimal)Convert.ToDouble(valores_producto.ValorImpuesto1);
                        }

                        if (tran_doc.IntManImpuesto2 == 1 && porcentaje_imp2 > 0)
                        {
                            valores_producto.ValorImpuesto2 = Convert.ToDecimal(base_impuesto - valor_descuento) * porcentaje_imp2;
                            precio_unitario = precio_unitario - (decimal)Convert.ToDouble(valores_producto.ValorImpuesto2);
                        }

                        valores_producto.PrecioBase = base_impuesto;
                    }
                    else
                    {
                        //Calcula el valor del descuento
                        if (porcentaje_descuento > 0)
                        {
                            valor_descuento = (double)precio_unitario * porcentaje_descuento;
                        }
                        else
                        {
                            porcentaje_descuento = porcentaje_detalle;
                        }

                        if (producto.IntAIU == 5)
                        {
                            valores_producto.ValorImpuesto2 = cantidad * producto.IntImpConsumo;
                        }
                        else
                        {
                            //Aplica los valores de impuesto 1 y 2sobre el precio unitario base, según transacción e item de documento.
                            if (tran_doc.IntManImpuesto1 == 1)
                            {
                                TblImpuesto1 tarifaImpuesto1 = tarifa_imp_bd.ConsultarCodigo(producto.IntImpuesto1).FirstOrDefault();

                                if (producto.IntImpConsumo > 0)
                                    valores_producto.ValorImpuesto1 = cantidad * producto.IntImpConsumo;
                                else
                                    valores_producto.ValorImpuesto1 = Convert.ToDecimal((double)precio_unitario - valor_descuento) * tarifaImpuesto1.intValor;
                            }

                            if (tran_doc.IntManImpuesto2 == 1)
                            {
                                TblImpuesto1 tarifaImpuesto2 = tarifa_imp_bd.ConsultarCodigo(producto.IntImpuesto2).FirstOrDefault();
                                valores_producto.ValorImpuesto2 = Convert.ToDecimal((double)precio_unitario - valor_descuento) * tarifaImpuesto2.intValor;
                            }
                        }

                        valores_producto.PrecioBase = (double)precio_unitario;

                        //porcentaje iva
                        porcentaje_iva = producto.TblIvas.intValor.Value;


                        //Calcula el valor del iva
                        valor_iva = Convert.ToDecimal(((double)precio_unitario - valor_descuento) * Convert.ToDouble(porcentaje_iva));

                        //calcula el precio de venta del producto
                        precio_unitario = precio_unitario - (decimal)valor_descuento;
                        //multiplica el iva al valor unitario
                        precio_unitario = precio_unitario + (precio_unitario * (decimal)Convert.ToDouble(porcentaje_iva));

                        valores_producto.PrecioFinal = (double)precio_unitario;
                    }
                }
                else
                {
                    valores_producto.PrecioBase = (double)precio_unitario;

                    //Calcula el valor del descuento
                    if (porcentaje_descuento > 0)
                    {
                        valor_descuento = (double)precio_unitario * porcentaje_descuento;
                    }
                    else
                    {
                        porcentaje_descuento = porcentaje_detalle;
                    }
                    //calcula el precio de venta del producto
                    precio_unitario = precio_unitario - (decimal)valor_descuento;

                    valores_producto.PrecioFinal = (double)precio_unitario;
                }

                if (producto_gratis)
                {
                    valor_descuento = 0;
                    porcentaje_descuento = 0;
                }

                valores_producto.PorcentajeDescuento = porcentaje_descuento;
                valores_producto.ValorDescuento = valor_descuento;
                valores_producto.ValorIva = valor_iva;

                return valores_producto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


        #endregion

    }
}
