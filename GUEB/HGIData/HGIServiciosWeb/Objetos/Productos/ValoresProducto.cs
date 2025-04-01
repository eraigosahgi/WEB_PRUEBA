using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Productos
{
    public class ValoresProducto
    {
            public double PrecioBase { get; set; }
            public decimal ValorIva { get; set; }
            public double ValorDescuento { get; set; }
            public double PrecioFinal { get; set; }
            public double PorcentajeDescuento { get; set; }
            public decimal ValorImpuesto1 { get; set; }
            public decimal ValorImpuesto2 { get; set; }

        #region Convertir
        /*
         Al añadir o eliminar propiedades de los metodos convertir, se debe replicar  el cambio en el metodo convertir de la clase ProductosEcommerceBD.
         */

        /// <summary>
        /// Convierte los datos de producto a producto ecommerce
        /// </summary>
        /// <param name="producto">datos del producto</param>
        /// <param name="categorias">categorías del producto</param>
        /// <param name="equivalentes">productos equivalentes del producto</param>
        /// <param name="imagenes">imágenes del producto</param>
        /// <returns>producto ecommerce</returns>
        public Producto Convertir(TblProductos _objeto, List<TblImagenes> imagenes, bool incluir_foto = false, string ruta_WS = "", string nit = "")
        {
            try
            {
                if (_objeto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblProductos", "Línea"));

                Producto objeto_serv = new Producto();               

                List<TblProductosEquivalentes> tbl_equivalentes = _objeto.TblProductosEquivalentes.ToList();

                objeto_serv.Codigo = _objeto.StrIdProducto;
                objeto_serv.Descripcion = _objeto.StrDescripcion;
                objeto_serv.CodigoEAN = _objeto.Strauxiliar;
                objeto_serv.CodigoAlterno = _objeto.StrCodAlterno;
                objeto_serv.CodigoLinea = _objeto.StrLinea;
                objeto_serv.CodigoGrupo = _objeto.StrGrupo;
                objeto_serv.CodigoClase = _objeto.StrClase;
                objeto_serv.CodigoTipo = _objeto.StrTipo;
                objeto_serv.CodigoUnidad = _objeto.StrUnidad;
                objeto_serv.CodigoUnidadCompra = _objeto.StrUndCompra;
                objeto_serv.Precio1 = _objeto.IntPrecio1;
                objeto_serv.Precio2 = _objeto.IntPrecio2;
                objeto_serv.Precio3 = _objeto.IntPrecio3;
                objeto_serv.Precio4 = _objeto.IntPrecio4;
                objeto_serv.Precio5 = _objeto.IntPrecio5;
                objeto_serv.Precio6 = _objeto.IntPrecio6;
                objeto_serv.Precio7 = _objeto.IntPrecio7;
                objeto_serv.Precio8 = _objeto.IntPrecio8;
                objeto_serv.Precio1 = _objeto.IntPrecio1;
                objeto_serv.Precio2 = _objeto.IntPrecio2;
                objeto_serv.Precio3 = _objeto.IntPrecio3;
                objeto_serv.Precio4 = _objeto.IntPrecio4;
                objeto_serv.Precio5 = _objeto.IntPrecio5;
                objeto_serv.Precio6 = _objeto.IntPrecio6;
                objeto_serv.Precio7 = _objeto.IntPrecio7;
                objeto_serv.Precio8 = _objeto.IntPrecio8;
                //objeto_serv.PrecioCompra = _objeto.IntPrecioCompra;
                objeto_serv.ImpuestoConsumo = _objeto.IntImpConsumo;
                objeto_serv.ValidarKardex = _objeto.IntKardex;
                objeto_serv.ManejaLote = _objeto.IntManLote;
                objeto_serv.CodigoTarifaIVA = _objeto.IntIva;
                objeto_serv.CodigoTarifaRteFte = _objeto.IntRetencion;
                objeto_serv.CodigoTarifaImpuesto1 = _objeto.IntImpuesto1;
                objeto_serv.CodigoTarifaImpuesto2 = _objeto.IntImpuesto2;
                objeto_serv.AplicaICA = _objeto.IntIca;
                objeto_serv.Vigente = _objeto.IntVigente;
                objeto_serv.Marcado = _objeto.IntMarcado;
                objeto_serv.AIU = _objeto.IntAIU;
                objeto_serv.CodigoMoneda = _objeto.StrMoneda;
                objeto_serv.CodigoProveedor = _objeto.StrProveedor;
                objeto_serv.Porcentaje = _objeto.IntPorcentaje;
                objeto_serv.ActualizaPrecio = _objeto.IntActualizaPrecio;
                objeto_serv.Orden = _objeto.StrOrden;
                objeto_serv.ParametroTexto1 = _objeto.StrParam1;
                objeto_serv.ParametroTexto2 = _objeto.StrParam2;
                objeto_serv.ParametroTexto3 = _objeto.StrParam3;
                objeto_serv.CodigoParametro1 = _objeto.StrPParametro1;
                objeto_serv.CodigoParametro2 = _objeto.StrPParametro2;
                objeto_serv.CodigoParametro3 = _objeto.StrPParametro3;
                objeto_serv.CodigoParametro4 = _objeto.StrPParametro4;
                objeto_serv.CodigoParametro5 = _objeto.StrPParametro5;
                objeto_serv.CodigoParametro6 = _objeto.StrPParametro6;
                objeto_serv.Puntos = (_objeto.IntPuntos.HasValue) ? (_objeto.IntPuntos.Value) : (short)0;
                objeto_serv.Descuento = _objeto.IntDescuento;
                objeto_serv.DescuentoPromocion = _objeto.IntDescPromocion;
                objeto_serv.Ecommerce = _objeto.IntHabilitarProd;
                objeto_serv.Movil = _objeto.IntMovil;
                ////objeto_serv.Incentivo = _objeto.IntIncentivo;
                objeto_serv.FechaActualizacion = (_objeto.DatFechaAct.HasValue) ? _objeto.DatFechaAct.Value : new DateTime(1990, 1, 1);
                objeto_serv.FechaConsulta = (_objeto.DatFechaSmart.HasValue) ? _objeto.DatFechaSmart.Value : new DateTime(1990, 1, 1);
                objeto_serv.PorcentajeProduccion = _objeto.IntPorcentajeProduccion;

                if (_objeto.DatFechaIPromocion.HasValue)
                    objeto_serv.FechaInicioPromocion = _objeto.DatFechaIPromocion.Value;

                if (_objeto.DatFechaFPromocion.HasValue)
                    objeto_serv.FechaFinPromocion = _objeto.DatFechaFPromocion.Value;

                if (incluir_foto && imagenes.Count > 0)
                {
                    //valida si se deben actualizar los archivos.
                    //bool actualizar = validarActualizacion(_objeto);
                    //objeto_serv.Actualiza = actualizar;

                    if (!string.IsNullOrWhiteSpace(ruta_WS))
                    {
                        //Ctrl_ProductoImagen clase_imagenes = new Ctrl_ProductoImagen(auntenticacion);

                        //objeto_serv.ProductosImagenUrl = clase_imagenes.GestionImagenes(imagenes, _objeto.StrIdProducto, ruta_WS, nit, actualizar);
                        objeto_serv.FotosUrl = objeto_serv.ProductosImagenUrl.Select(x => x.Url).ToList();
                        objeto_serv.FotoEcommerce = objeto_serv.FotosUrl.FirstOrDefault();
                    }

                    //string imgBase64 = Convert.ToBase64String(imagenes.First().Imagen.ToArray());
                    TblImagenes imagen_b64 = imagenes.Where(x => x.IntOrden == 1 && x.Imagen != null).FirstOrDefault();

                    if (imagen_b64 != null)
                    {
                        string imgBase64 = Convert.ToBase64String(imagen_b64.Imagen.ToArray());
                        objeto_serv.FotoEcommerceB64 = imgBase64;
                    }
                    else
                        objeto_serv.FotoEcommerceB64 = string.Empty;
                }

                objeto_serv.ValorIva = Convert.ToDecimal(_objeto.TblIvas.intValor);

                MaximoMinimo maximo_min = new MaximoMinimo();

                if (_objeto.TblMaximoMinimo.Any())
                    objeto_serv.MaximoMinimo = (from maximo_minimo in _objeto.TblMaximoMinimo select maximo_min.Convertir(maximo_minimo)).ToList();

                ProductoCategoria produc_category = new ProductoCategoria();
                if (_objeto.TblProductosXCategoria.Any())
                    //objeto_serv.product_categ = (from categoria in _objeto.TblProductosXCategoria select produc_category.Convertir(categoria)).ToList();

                objeto_serv.DescripcionCortaEcommerce = _objeto.StrDescripcionCorta;
                objeto_serv.FechaHabilitadoInicio = (_objeto.DatFechaIProdHab.HasValue) ? _objeto.DatFechaIProdHab.Value : new DateTime(1990, 1, 1);
                objeto_serv.FechaHabilitadoFin = (_objeto.DatFechaFProdHab.HasValue) ? _objeto.DatFechaFProdHab.Value : new DateTime(1990, 1, 1);
                //objeto_serv.ProductosEquivalentes = tbl_equivalentes.Where(s => s.IntProceso == 0).Select(a => a.StrEquivalente).ToList();
                objeto_serv.ProductosRelacionados = tbl_equivalentes.Where(s => s.IntProceso == 1).Select(a => a.StrEquivalente).ToList();
                objeto_serv.ProductosRentables = tbl_equivalentes.Where(s => s.IntProceso == 2).Select(a => a.StrEquivalente).ToList();
                objeto_serv.ProductosCruzados = tbl_equivalentes.Where(s => s.IntProceso == 3).Select(a => a.StrEquivalente).ToList();
                objeto_serv.IdSeguridad = objeto_serv.IdSeguridad;
                //objeto_serv.IvaMonofasico = _objeto.IntIvaMonofasico;
                //objeto_serv.ListaChequeo = _objeto.IntListaChequeo;
                //objeto_serv.ActualizaDescripcion = _objeto.IntActualizaDescripcion;
                //objeto_serv.DescuentoMaximo = _objeto.IntDescuentoMax;
                //objeto_serv.ImpuestoPlastico = _objeto.IntImpPlastico;
                //objeto_serv.ProductoExcluido = _objeto.IntProductoExcluido;
                //objeto_serv.Control = _objeto.IntControl;
                //objeto_serv.Peso = _objeto.IntPeso;
                //objeto_serv.Ancho = _objeto.IntAncho;
                //objeto_serv.Alto = _objeto.IntAlto;
                //objeto_serv.Largo = _objeto.IntLargo;
                //objeto_serv.ParametroTexto4 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto5 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto6 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto7 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto8 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto9 = _objeto.StrParam1;
                //objeto_serv.CodigoProductoPrincipal = _objeto.StrProductoPpal;
                //objeto_serv.CodigoConceptoPago = _objeto.StrConceptoPago;
                //objeto_serv.Visibilidad = _objeto.IntVisibilidad;
                //objeto_serv.Maximos = _objeto.IntMaximos;
                //objeto_serv.Minimos = _objeto.IntMinimos;
                //objeto_serv.DescripcionUrlEcommerce = _objeto.StrDescripcionUrlEcomerce;
                //objeto_serv.HabilitaMensaje = _objeto.IntHabilitar;
                //objeto_serv.BajoPedido = _objeto.IntBajoPedido;
                //objeto_serv.MostrarProducto = _objeto.IntMostrarPedido;

                return objeto_serv;
            }
            catch (Exception excepcion)
            {
                string cod = _objeto.StrIdProducto;
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="_objeto" type="TblProductos">objeto de base de datos</param>
        /// <returns type="Producto">objeto de servicios</returns>
        public static Producto Convertir(TblProductos _objeto, bool incluir_foto = false)
        {
            try
            {
                if (_objeto == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblProductos", "Producto"));

                Producto objeto_serv = new Producto();
                TblProductos objeto_servTbl = new TblProductos();

                objeto_serv.Codigo = _objeto.StrIdProducto;
                objeto_serv.Descripcion = _objeto.StrDescripcion;
                objeto_serv.CodigoEAN = _objeto.Strauxiliar;
                objeto_serv.CodigoAlterno = _objeto.StrCodAlterno;
                objeto_serv.CodigoLinea = _objeto.StrLinea;
                objeto_serv.CodigoGrupo = _objeto.StrGrupo;
                objeto_serv.CodigoClase = _objeto.StrClase;
                objeto_serv.CodigoTipo = _objeto.StrTipo;
                objeto_serv.CodigoUnidad = _objeto.StrUnidad;
                objeto_serv.CodigoUnidadCompra = _objeto.StrUndCompra;
                objeto_serv.Precio1 = _objeto.IntPrecio1;
                objeto_serv.Precio2 = _objeto.IntPrecio2;
                objeto_serv.Precio3 = _objeto.IntPrecio3;
                objeto_serv.Precio4 = _objeto.IntPrecio4;
                objeto_serv.Precio5 = _objeto.IntPrecio5;
                objeto_serv.Precio6 = _objeto.IntPrecio6;
                objeto_serv.Precio7 = _objeto.IntPrecio7;
                objeto_serv.Precio8 = _objeto.IntPrecio8;
                objeto_serv.PorcentajeDescuento1 = _objeto.IntPorDesc1;
                //objeto_serv.PorcentajeDescuento2 = _objeto.IntPorDesc2;
                //objeto_serv.PorcentajeDescuento3 = _objeto.IntPorDesc3;
                //objeto_serv.PorcentajeDescuento4 = _objeto.IntPorDesc4;
                //objeto_serv.PorcentajeDescuento5 = _objeto.IntPorDesc5;
                //objeto_serv.PorcentajeDescuento6 = _objeto.IntPorDesc6;
                //objeto_serv.PorcentajeDescuento7 = _objeto.IntPorDesc7;
                //objeto_serv.PorcentajeDescuento8 = _objeto.IntPorDesc8;
                //objeto_serv.PrecioCompra = _objeto.IntPrecioCompra;
                objeto_serv.ImpuestoConsumo = _objeto.IntImpConsumo;
                objeto_serv.ValidarKardex = _objeto.IntKardex;
                objeto_serv.ManejaLote = _objeto.IntManLote;
                objeto_serv.CodigoTarifaIVA = _objeto.IntIva;
                objeto_serv.CodigoTarifaRteFte = _objeto.IntRetencion;
                objeto_serv.CodigoTarifaImpuesto1 = _objeto.IntImpuesto1;
                objeto_serv.CodigoTarifaImpuesto2 = _objeto.IntImpuesto2;
                objeto_serv.AplicaICA = _objeto.IntIca;
                objeto_serv.Vigente = _objeto.IntVigente;
                objeto_serv.Marcado = _objeto.IntMarcado;
                objeto_serv.AIU = _objeto.IntAIU;
                objeto_serv.CodigoMoneda = _objeto.StrMoneda;
                objeto_serv.CodigoProveedor = _objeto.StrProveedor;
                objeto_serv.Porcentaje = _objeto.IntPorcentaje;
                objeto_serv.ActualizaPrecio = _objeto.IntActualizaPrecio;
                objeto_serv.Orden = _objeto.StrOrden;
                objeto_serv.ParametroTexto1 = _objeto.StrParam1;
                objeto_serv.ParametroTexto2 = _objeto.StrParam2;
                objeto_serv.ParametroTexto3 = _objeto.StrParam3;
                objeto_serv.CodigoParametro1 = _objeto.StrPParametro1;
                objeto_serv.CodigoParametro2 = _objeto.StrPParametro2;
                objeto_serv.CodigoParametro3 = _objeto.StrPParametro3;
                objeto_serv.CodigoParametro4 = _objeto.StrPParametro4;
                objeto_serv.CodigoParametro5 = _objeto.StrPParametro5;
                objeto_serv.CodigoParametro6 = _objeto.StrPParametro6;
                objeto_serv.Puntos = (_objeto.IntPuntos.HasValue) ? (_objeto.IntPuntos.Value) : (short)0;
                objeto_serv.Descuento = _objeto.IntDescuento;
                objeto_serv.DescuentoPromocion = _objeto.IntDescPromocion;
                objeto_serv.Ecommerce = _objeto.IntHabilitarProd;
                objeto_serv.Movil = _objeto.IntMovil;
                //objeto_serv.Incentivo = _objeto.IntIncentivo;
                objeto_serv.FechaActualizacion = (_objeto.DatFechaAct.HasValue) ? _objeto.DatFechaAct.Value : new DateTime(1990, 1, 1);
                objeto_serv.FechaConsulta = (_objeto.DatFechaSmart.HasValue) ? _objeto.DatFechaSmart.Value : new DateTime(1990, 1, 1);
                objeto_serv.IdSeguridad = (_objeto.IdSeguridad != null) ? _objeto.IdSeguridad : Guid.Empty;
                objeto_serv.PorcentajeProduccion = _objeto.IntPorcentajeProduccion;
                //objeto_serv.IvaMonofasico = _objeto.IntIvaMonofasico;
                //objeto_serv.ListaChequeo = _objeto.IntListaChequeo;
                //objeto_serv.ActualizaDescripcion = _objeto.IntActualizaDescripcion;
                //objeto_serv.DescuentoMaximo = _objeto.IntDescuentoMax;
                //objeto_serv.ImpuestoPlastico = _objeto.IntImpPlastico;
                //objeto_serv.ProductoExcluido = _objeto.IntProductoExcluido;
                //objeto_serv.Control = _objeto.IntControl;
                //objeto_serv.Peso = _objeto.IntPeso;
                //objeto_serv.Ancho = _objeto.IntAncho;
                //objeto_serv.Alto = _objeto.IntAlto;
                //objeto_serv.Largo = _objeto.IntLargo;
                //objeto_serv.ParametroTexto4 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto5 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto6 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto7 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto8 = _objeto.StrParam1;
                //objeto_serv.ParametroTexto9 = _objeto.StrParam1;
                //objeto_serv.CodigoProductoPrincipal = _objeto.StrProductoPpal;
                //objeto_serv.CodigoConceptoPago = _objeto.StrConceptoPago;
                //objeto_serv.Visibilidad = _objeto.IntVisibilidad;
                //objeto_serv.Maximos = _objeto.IntMaximos;
                //objeto_serv.Minimos = _objeto.IntMinimos;
                //objeto_serv.DescripcionUrlEcommerce = _objeto.StrDescripcionUrlEcomerce;
                objeto_serv.FechaHabilitadoInicio = (_objeto.DatFechaIProdHab.HasValue) ? _objeto.DatFechaIProdHab.Value : new DateTime(1990, 1, 1);
                objeto_serv.FechaHabilitadoFin = (_objeto.DatFechaFProdHab.HasValue) ? _objeto.DatFechaFProdHab.Value : new DateTime(1990, 1, 1);
                //objeto_serv.FechaProductoNuevoInicio = (_objeto.DatFechaIProdNuevo.HasValue) ? _objeto.DatFechaIProdNuevo.Value : new DateTime(1990, 1, 1);
                //objeto_serv.FechaProductoNuevoFin = (_objeto.DatFechaFProdNuevo.HasValue) ? _objeto.DatFechaFProdNuevo.Value : new DateTime(1990, 1, 1);
                //objeto_serv.HabilitaMensaje = _objeto.IntHabilitar;
                //objeto_serv.BajoPedido = _objeto.IntBajoPedido;
                //objeto_serv.MostrarProducto = _objeto.IntMostrarPedido;

                if (_objeto.DatFechaIPromocion.HasValue)
                    objeto_serv.FechaInicioPromocion = _objeto.DatFechaIPromocion.Value;

                if (_objeto.DatFechaFPromocion.HasValue)
                    objeto_serv.FechaFinPromocion = _objeto.DatFechaFPromocion.Value;

                MaximoMinimo max_min = new MaximoMinimo();

                if (_objeto.TblMaximoMinimo.Any())
                    objeto_serv.MaximoMinimo = (from maximo_minimo in _objeto.TblMaximoMinimo select max_min.Convertir(maximo_minimo)).ToList();

                Presentacion presentation = new Presentacion();
                if (_objeto.TblPresentacion.Any())
                    objeto_serv.Presentacion = (from presentacion in _objeto.TblPresentacion select presentation.Convertir(presentacion)).ToList();

                return objeto_serv;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="Producto">objeto de servicios</param>
        /// <returns type="TblProductos">objeto de base de datos</returns>
        public static TblProductos Convertir(Producto _objeto_serv)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Producto", "Línea"));

                //_objeto_serv.Validar();

                TblProductos _objeto = new TblProductos();
                _objeto.StrIdProducto = _objeto_serv.Codigo;
                _objeto.StrDescripcion = _objeto_serv.Descripcion;
                _objeto.Strauxiliar = _objeto_serv.CodigoEAN;
                _objeto.StrCodAlterno = _objeto_serv.CodigoAlterno;
                _objeto.StrLinea = _objeto_serv.CodigoLinea;
                _objeto.StrGrupo = _objeto_serv.CodigoGrupo;
                _objeto.StrClase = _objeto_serv.CodigoClase;
                _objeto.StrTipo = _objeto_serv.CodigoTipo;
                _objeto.StrUnidad = _objeto_serv.CodigoUnidad;
                _objeto.StrUndCompra = _objeto_serv.CodigoUnidadCompra;
                _objeto.IntPrecio1 = _objeto_serv.Precio1;
                _objeto.IntPrecio2 = _objeto_serv.Precio2;
                _objeto.IntPrecio3 = _objeto_serv.Precio3;
                _objeto.IntPrecio4 = _objeto_serv.Precio4;
                _objeto.IntPrecio5 = _objeto_serv.Precio5;
                _objeto.IntPrecio6 = _objeto_serv.Precio6;
                _objeto.IntPrecio7 = _objeto_serv.Precio7;
                _objeto.IntPrecio8 = _objeto_serv.Precio8;
                _objeto.IntPorDesc1 = _objeto_serv.PorcentajeDescuento1;
                //_objeto.IntPorDesc2 = _objeto_serv.PorcentajeDescuento2;
                //_objeto.IntPorDesc3 = _objeto_serv.PorcentajeDescuento3;
                //_objeto.IntPorDesc4 = _objeto_serv.PorcentajeDescuento4;
                //_objeto.IntPorDesc5 = _objeto_serv.PorcentajeDescuento5;
                //_objeto.IntPorDesc6 = _objeto_serv.PorcentajeDescuento6;
                //_objeto.IntPorDesc7 = _objeto_serv.PorcentajeDescuento7;
                //_objeto.IntPorDesc8 = _objeto_serv.PorcentajeDescuento8;
                //_objeto.IntPrecioCompra = _objeto_serv.PrecioCompra;
                _objeto.IntImpConsumo = _objeto_serv.ImpuestoConsumo;
                _objeto.IntKardex = _objeto_serv.ValidarKardex;
                _objeto.IntManLote = _objeto_serv.ManejaLote;
                _objeto.IntIva = _objeto_serv.CodigoTarifaIVA;
                _objeto.IntRetencion = _objeto_serv.CodigoTarifaRteFte;
                _objeto.IntImpuesto1 = _objeto_serv.CodigoTarifaImpuesto1;
                _objeto.IntImpuesto2 = _objeto_serv.CodigoTarifaImpuesto2;
                _objeto.IntIca = _objeto_serv.AplicaICA;
                _objeto.IntVigente = _objeto_serv.Vigente;
                _objeto.IntMarcado = _objeto_serv.Marcado;
                //_objeto.IntAIU = _objeto_serv.AIU;
                _objeto.StrMoneda = _objeto_serv.CodigoMoneda;
                _objeto.StrProveedor = _objeto_serv.CodigoProveedor;
                //_objeto.IntPorcentaje = _objeto_serv.Porcentaje;
                //_objeto.IntActualizaPrecio = _objeto_serv.ActualizaPrecio;
                _objeto.StrOrden = _objeto_serv.Orden;
                _objeto.StrParam1 = _objeto_serv.ParametroTexto1;
                _objeto.StrParam2 = _objeto_serv.ParametroTexto2;
                _objeto.StrParam3 = _objeto_serv.ParametroTexto3;
                _objeto.StrPParametro1 = _objeto_serv.CodigoParametro1;
                _objeto.IntPuntos = _objeto_serv.Puntos;
                _objeto.IntDescuento = _objeto_serv.Descuento;
                _objeto.IntDescPromocion = _objeto_serv.DescuentoPromocion;
                _objeto.IntMovil = _objeto_serv.Movil;
                _objeto.IntHabilitarProd = _objeto_serv.Ecommerce;
                //_objeto.IntIncentivo = _objeto_serv.Incentivo;
                _objeto.DatFechaAct = _objeto_serv.FechaActualizacion;
                _objeto.DatFechaSmart = _objeto_serv.FechaConsulta;
                _objeto.IdSeguridad = _objeto_serv.IdSeguridad;
                _objeto.IntPorcentajeProduccion = _objeto_serv.PorcentajeProduccion;
                //_objeto.IntIvaMonofasico = _objeto_serv.IvaMonofasico;
                //_objeto.IntListaChequeo = _objeto_serv.ListaChequeo;
                //_objeto.IntActualizaDescripcion = _objeto_serv.ActualizaDescripcion;
                //_objeto.IntDescuentoMax = _objeto_serv.DescuentoMaximo;
                //_objeto.IntImpPlastico = _objeto_serv.ImpuestoPlastico;
                //_objeto.IntProductoExcluido = _objeto_serv.ProductoExcluido;
                //_objeto.IntControl = _objeto_serv.Control;
                //_objeto.IntPeso = _objeto_serv.Peso;
                //_objeto.IntAncho = _objeto_serv.Ancho;
                //_objeto.IntAlto = _objeto_serv.Alto;
                //_objeto.IntLargo = _objeto_serv.Largo;
                //_objeto.StrParam4 = _objeto_serv.ParametroTexto4;
                //_objeto.StrParam5 = _objeto_serv.ParametroTexto5;
                //_objeto.StrParam6 = _objeto_serv.ParametroTexto6;
                //_objeto.StrParam7 = _objeto_serv.ParametroTexto7;
                //_objeto.StrParam8 = _objeto_serv.ParametroTexto8;
                //_objeto.StrParam9 = _objeto_serv.ParametroTexto9;
                //_objeto.StrProductoPpal = _objeto_serv.CodigoProductoPrincipal;
                //_objeto.StrConceptoPago = _objeto_serv.CodigoConceptoPago;
                //_objeto.IntVisibilidad = _objeto_serv.Visibilidad;
                //_objeto.IntMaximos = _objeto_serv.Maximos;
                //_objeto.IntMinimos = _objeto_serv.Minimos;
                //_objeto.StrDescripcionUrlEcomerce = _objeto_serv.DescripcionUrlEcommerce;
                _objeto.DatFechaIProdHab = _objeto_serv.FechaHabilitadoInicio;
                _objeto.DatFechaFProdHab = _objeto_serv.FechaHabilitadoFin;
                //_objeto.DatFechaIProdNuevo = (_objeto_serv.FechaProductoNuevoInicio == DateTime.MinValue) ? new DateTime(1990, 1, 1) : _objeto_serv.FechaProductoNuevoInicio;
                //_objeto.DatFechaFProdNuevo = (_objeto_serv.FechaProductoNuevoFin == DateTime.MinValue) ? new DateTime(1990, 1, 1) : _objeto_serv.FechaProductoNuevoFin;
                //_objeto.IntHabilitar = _objeto_serv.HabilitaMensaje;
                //_objeto.IntBajoPedido = _objeto_serv.BajoPedido;
                //_objeto.IntMostrarPedido = _objeto_serv.MostrarProducto;

                if (_objeto_serv.FechaInicioPromocion != null)
                    _objeto.DatFechaIPromocion = _objeto_serv.FechaInicioPromocion;

                if (_objeto_serv.FechaFinPromocion != null)
                    _objeto.DatFechaFPromocion = _objeto_serv.FechaFinPromocion;

                //MaximoMinimo max_min = new MaximoMinimo();
                //if (_objeto_serv.MaximoMinimo != null && _objeto_serv.MaximoMinimo.Count > 0)
                //    _objeto.TblMaximoMinimo.AddRange(from maximo_minimo in _objeto_serv.MaximoMinimo select max_min.Convertir(maximo_minimo));

                return _objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
