using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ProductoEcommerce : Producto
    {
        public decimal Peso { get; set; }
        public string DescripcionCorta { get; set; }
        public System.Nullable<System.DateTime> FechaInicialProductoHabilitado { get; set; }
        public System.Nullable<System.DateTime> FechaFinalProductoHabilitado { get; set; }
        public System.Nullable<System.DateTime> FechaInicialProductoNuevo { get; set; }
        public System.Nullable<System.DateTime> FechaFinalProductoNuevo { get; set; }
        public short Habilitar { get; set; }
        public short BajoPedido { get; set; }
        public short MostrarPedido { get; set; }
        public short Visibilidad { get; set; }
        public short Maximos { get; set; }
        public short Minimos { get; set; }
        public List<ProductoEquivalente> ProductosEquivalentes { get; set; }
        public List<ProductoCategoria> Categorias { get; set; }
        public string[] IdsCategorias { get; set; }
        public List<ProductoImagen> Imagenes { get; set; }


        /// <summary>
		/// Convierte los datos de producto a producto ecommerce
		/// </summary>
		/// <param name="objeto_bd">datos del producto</param>
		/// <param name="categorias">categorías del producto</param>
		/// <param name="equivalentes">productos equivalentes del producto</param>
		/// <param name="imagenes">imágenes del producto</param>
		/// <returns>producto ecommerce</returns>
		public ProductoEcommerce Convertir(TblProductos objeto_bd, List<TblImagenes> imagenes_producto, string nit_empresa, string ruta_ws)
        {
            try
            {

                List<TblProductosXCategoria> categorias = new List<TblProductosXCategoria>();
                if (objeto_bd.TblProductosXCategoria.Any())
                    categorias = objeto_bd.TblProductosXCategoria.Where(_categoria => _categoria.IntValor.Value).ToList();

                //Obtiene la lista de categorías del producto.
                ProductoCategoria producto_Categoria = new ProductoCategoria();
                List<ProductoCategoria> lista_categorias = (categorias.Any()) ? (from categoria in categorias select producto_Categoria.Convertir(categoria)).ToList() : null;

                List<TblProductosEquivalentes> retorno = new List<TblProductosEquivalentes>();
                if (objeto_bd.TblProductosEquivalentes.Any())
                    retorno = objeto_bd.TblProductosEquivalentes.ToList();

                //Obtiene la lista de equivalentes del producto.
                ProductoEquivalente producto_Equivalente = new ProductoEquivalente();
                List<ProductoEquivalente> lista_equivalentes = (retorno.Any()) ? (from item in retorno select producto_Equivalente.Convertir(item)).ToList() : null;

                Producto _producto = new Producto();       
                Producto producto_padre = _producto.Convertir(objeto_bd, imagenes_producto, false, ruta_ws, nit_empresa);

                ProductoEcommerce productoEcommerce = new ProductoEcommerce
                {
                    Codigo = objeto_bd.StrIdProducto,
                    Descripcion = objeto_bd.StrDescripcion,
                    CodigoAlterno = objeto_bd.StrCodAlterno,
                    CodigoLinea = objeto_bd.StrLinea,
                    CodigoGrupo = objeto_bd.StrGrupo,
                    CodigoClase = objeto_bd.StrClase,
                    CodigoTipo = objeto_bd.StrTipo,
                    CodigoUnidad = objeto_bd.StrUnidad,
                    CodigoUnidadCompra = objeto_bd.StrUndCompra,
                    CodigoMoneda = objeto_bd.StrMoneda,
                    //StrProveedor
                    Precio1 = objeto_bd.IntPrecio1,
                    Precio2 = objeto_bd.IntPrecio2,
                    Precio3 = objeto_bd.IntPrecio3,
                    Precio4 = objeto_bd.IntPrecio4,
                    Precio5 = objeto_bd.IntPrecio5,
                    Precio6 = objeto_bd.IntPrecio6,
                    Precio7 = objeto_bd.IntPrecio7,
                    Precio8 = objeto_bd.IntPrecio8,
                    ImpuestoConsumo = objeto_bd.IntImpConsumo,
                    //IntPrecioSug
                    //IntPrecioCompra
                    ValidarKardex = objeto_bd.IntKardex,
                    ManejaLote = objeto_bd.IntManLote,
                    CodigoTarifaIVA = objeto_bd.IntIva,
                    //IntRetencion
                    CodigoTarifaImpuesto1 = objeto_bd.IntImpuesto1,
                    CodigoTarifaImpuesto2 = objeto_bd.IntImpuesto2,
                    AplicaICA = objeto_bd.IntIca,
                    Vigente = objeto_bd.IntVigente,
                    Marcado = objeto_bd.IntMarcado,
                    AIU = objeto_bd.IntAIU,
                    Porcentaje = objeto_bd.IntPorcentaje,
                    //IntPFactor
                    //IntActualizaDescripcion
                    ActualizaPrecio = objeto_bd.IntActualizaPrecio,
                    // StrDescripcion1
                    Orden = objeto_bd.StrOrden,
                    ParametroTexto1 = objeto_bd.StrParam1,
                    ParametroTexto2 = objeto_bd.StrParam2,
                    ParametroTexto3 = objeto_bd.StrParam3,

                    // Códigos de parametros
                    CodigoParametro1 = objeto_bd.StrPParametro1,
                    CodigoParametro2 = objeto_bd.StrPParametro2,
                    CodigoParametro3 = objeto_bd.StrPParametro3,
                    CodigoParametro4 = objeto_bd.StrPParametro4,
                    CodigoParametro5 = objeto_bd.StrPParametro5,
                    CodigoParametro6 = objeto_bd.StrPParametro6,

                    // StrPParametro1
                    Puntos = objeto_bd.IntPuntos,
                    // IntPresupuesto
                    //IntTotalCoef
                    Descuento = objeto_bd.IntDescuento,
                    // IntDescuentoMax
                    DescuentoPromocion = objeto_bd.IntDescPromocion,
                    FechaInicioPromocion = objeto_bd.DatFechaIPromocion,
                    FechaFinPromocion = objeto_bd.DatFechaFPromocion,
                    //  IntControl
                    // Foto = objeto_bd.Foto,
                    Peso = objeto_bd.IntPeso,
                    DescripcionCorta = objeto_bd.StrDescripcionCorta,
                    FechaInicialProductoHabilitado = objeto_bd.DatFechaIProdHab,
                    FechaFinalProductoHabilitado = objeto_bd.DatFechaFProdHab,
                    FechaInicialProductoNuevo = objeto_bd.DatFechaIProdNuevo,
                    FechaFinalProductoNuevo = objeto_bd.DatFechaFProdNuevo,
                    Habilitar = objeto_bd.IntHabilitar,
                    BajoPedido = objeto_bd.IntBajoPedido,
                    MostrarPedido = objeto_bd.IntMostrarPedido,
                    Visibilidad = objeto_bd.IntVisibilidad,
                    Maximos = objeto_bd.IntMaximos,
                    Minimos = objeto_bd.IntMinimos,
                    Ecommerce = objeto_bd.IntHabilitarProd,
                    CodigoEAN = producto_padre.CodigoEAN,
                    FotosUrl = producto_padre.FotosUrl,
                    MaximoMinimo = producto_padre.MaximoMinimo,
                    FotoEcommerce = producto_padre.FotoEcommerce,
                    DescripcionCortaEcommerce = producto_padre.DescripcionCortaEcommerce,
                    ProductosImagenUrl = producto_padre.ProductosImagenUrl,

                    ProductosEquivalentes = lista_equivalentes,

                    //construye la lista de códigos de los productos rentables.
                    ProductosRentables = retorno.Where(s => s.IntProceso == 2).Select(a => a.StrEquivalente).ToList(),
                    //construye la lista de códigos de los productos relacionados.
                    ProductosRelacionados = retorno.Where(s => s.IntProceso == 1).Select(a => a.StrEquivalente).ToList(),
                    //construye la lista de códigos de los productos cruzados.
                    ProductosCruzados = retorno.Where(s => s.IntProceso == 3).Select(a => a.StrEquivalente).ToList(),

                    Categorias = lista_categorias,
                    IdSeguridad = producto_padre.IdSeguridad,
                };

                return productoEcommerce;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte los datos de producto a producto ecommerce
        /// </summary>
        /// <param name="producto">datos del producto</param>
        /// <param name="categorias">categorías del producto</param>
        /// <param name="equivalentes">productos equivalentes del producto</param>
        /// <param name="imagenes">imágenes del producto</param>
        /// <returns>producto ecommerce</returns>
        public ProductoEcommerce Convertir(TblProductos objeto_bd, List<TblProductosXCategoria> categorias, List<TblProductosEquivalentes> equivalentes, List<TblImagenes> imagenes)
        {
            try
            {
                ProductoEcommerce retorno = new ProductoEcommerce();

                retorno.Codigo = objeto_bd.StrIdProducto;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoAlterno = objeto_bd.StrCodAlterno;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.CodigoGrupo = objeto_bd.StrGrupo;
                retorno.CodigoClase = objeto_bd.StrClase;
                retorno.CodigoTipo = objeto_bd.StrTipo;
                retorno.CodigoUnidad = objeto_bd.StrUnidad;
                retorno.CodigoUnidadCompra = objeto_bd.StrUndCompra;
                retorno.CodigoMoneda = objeto_bd.StrMoneda;
                // StrProveedor
                retorno.Precio1 = objeto_bd.IntPrecio1;
                retorno.Precio2 = objeto_bd.IntPrecio2;
                retorno.Precio3 = objeto_bd.IntPrecio3;
                retorno.Precio4 = objeto_bd.IntPrecio4;
                retorno.Precio5 = objeto_bd.IntPrecio5;
                retorno.Precio6 = objeto_bd.IntPrecio6;
                retorno.Precio7 = objeto_bd.IntPrecio7;
                retorno.Precio8 = objeto_bd.IntPrecio8;
                retorno.ImpuestoConsumo = objeto_bd.IntImpConsumo;
                // IntPrecioSug
                // IntPrecioCompra
                retorno.ValidarKardex = objeto_bd.IntKardex;
                retorno.ManejaLote = objeto_bd.IntManLote;
                retorno.CodigoTarifaIVA = objeto_bd.IntIva;
                // IntRetencion
                retorno.CodigoTarifaImpuesto1 = objeto_bd.IntImpuesto1;
                retorno.CodigoTarifaImpuesto2 = objeto_bd.IntImpuesto2;
                retorno.AplicaICA = objeto_bd.IntIca;
                retorno.Vigente = objeto_bd.IntVigente;
                retorno.Marcado = objeto_bd.IntMarcado;
                retorno.AIU = objeto_bd.IntAIU;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                // IntPFactor
                // IntActualizaDescripcion
                retorno.ActualizaPrecio = objeto_bd.IntActualizaPrecio;
                // StrDescripcion1
                retorno.Orden = objeto_bd.StrOrden;
                retorno.ParametroTexto1 = objeto_bd.StrParam1;
                retorno.ParametroTexto2 = objeto_bd.StrParam2;
                retorno.ParametroTexto3 = objeto_bd.StrParam3;
                // StrPParametro1
                retorno.Puntos = objeto_bd.IntPuntos;

                retorno.CodigoParametro1 = objeto_bd.StrPParametro1;
                retorno.CodigoParametro2 = objeto_bd.StrPParametro2;
                retorno.CodigoParametro3 = objeto_bd.StrPParametro3;
                retorno.CodigoParametro4 = objeto_bd.StrPParametro4;
                retorno.CodigoParametro5 = objeto_bd.StrPParametro5;
                retorno.CodigoParametro6 = objeto_bd.StrPParametro6;

                // IntPresupuesto
                // IntTotalCoef
                retorno.Descuento = objeto_bd.IntDescuento;
                // IntDescuentoMax
                retorno.DescuentoPromocion = objeto_bd.IntDescPromocion;
                retorno.FechaInicioPromocion = objeto_bd.DatFechaIPromocion;
                retorno.FechaFinPromocion = objeto_bd.DatFechaFPromocion;
                // IntControl
                //retorno.Foto = objeto_bd.Foto;
                retorno.Peso = objeto_bd.IntPeso;
                retorno.DescripcionCorta = objeto_bd.StrDescripcionCorta;
                retorno.FechaInicialProductoHabilitado = objeto_bd.DatFechaIProdHab;
                retorno.FechaFinalProductoHabilitado = objeto_bd.DatFechaFProdHab;
                retorno.FechaInicialProductoNuevo = objeto_bd.DatFechaIProdNuevo;
                retorno.FechaFinalProductoNuevo = objeto_bd.DatFechaFProdNuevo;
                retorno.Habilitar = objeto_bd.IntHabilitar;
                retorno.BajoPedido = objeto_bd.IntBajoPedido;
                retorno.MostrarPedido = objeto_bd.IntMostrarPedido;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;
                retorno.Maximos = objeto_bd.IntMaximos;
                retorno.Minimos = objeto_bd.IntMinimos;
                retorno.Ecommerce = objeto_bd.IntHabilitarProd;
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                ProductoCategoria producto_Categoria = new ProductoCategoria();
                if (categorias.Any())
                    retorno.Categorias = (from cat in categorias select producto_Categoria.Convertir(cat)).ToList();

                ProductoEquivalente producto_Equivalente = new ProductoEquivalente();
                if (equivalentes.Any())
                    retorno.ProductosEquivalentes = (from equ in equivalentes select producto_Equivalente.Convertir(equ)).ToList();

                ProductoImagen producto_Imagen = new ProductoImagen();
                if (imagenes.Any())
                    retorno.Imagenes = (from img in imagenes select producto_Imagen.Convertir(img)).ToList();

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
