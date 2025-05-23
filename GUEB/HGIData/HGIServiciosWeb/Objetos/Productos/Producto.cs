using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Producto
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CodigoEAN { get; set; }
        public string CodigoAlterno { get; set; }
        public string CodigoLinea { get; set; }
        public string CodigoGrupo { get; set; }
        public string CodigoClase { get; set; }
        public string CodigoTipo { get; set; }
        public string CodigoUnidad { get; set; }
        public string CodigoUnidadCompra { get; set; }
        public decimal Precio1 { get; set; }
        public decimal Precio2 { get; set; }
        public decimal Precio3 { get; set; }
        public decimal Precio4 { get; set; }
        public decimal Precio5 { get; set; }
        public decimal Precio6 { get; set; }
        public decimal Precio7 { get; set; }
        public decimal Precio8 { get; set; }
        public decimal ImpuestoConsumo { get; set; }
        public short ValidarKardex { get; set; }
        public short ManejaLote { get; set; }
        public string CodigoTarifaIVA { get; set; }
        public string CodigoTarifaRteFte { get; set; }
        public string CodigoTarifaImpuesto1 { get; set; }
        public string CodigoTarifaImpuesto2 { get; set; }
        public short AplicaICA { get; set; }
        public short Vigente { get; set; }
        public short Marcado { get; set; }
        public short? AIU { get; set; }
        public string CodigoMoneda { get; set; }
        public decimal? Porcentaje { get; set; }
        public short? ActualizaPrecio { get; set; }
        public string Orden { get; set; }
        public short? Compuesto { get; set; }
        public string ParametroTexto1 { get; set; }
        public string ParametroTexto2 { get; set; }
        public string ParametroTexto3 { get; set; }
        public string CodigoParametro1 { get; set; }
        public string CodigoParametro2 { get; set; }
        public string CodigoParametro3 { get; set; }
        public string CodigoParametro4 { get; set; }
        public string CodigoParametro5 { get; set; }
        public string CodigoParametro6 { get; set; }
        public System.Nullable<short> Puntos { get; set; }
        public decimal Descuento { get; set; }
        public decimal DescuentoPromocion { get; set; }
        public System.Nullable<System.DateTime> FechaInicioPromocion { get; set; }
        public System.Nullable<System.DateTime> FechaFinPromocion { get; set; }
        public List<ProductoImagen> Fotos { get; set; }
        public string FotoEcommerce { get; set; }
        public decimal ValorIva { get; set; }
        public List<MaximoMinimo> MaximoMinimo { get; set; }
        public List<ProductoCategoria> ProductoCategoria { get; set; }
        public short Ecommerce { get; set; }
        public short Movil { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime FechaConsulta { get; set; }
        public bool Actualiza { get; set; }
        public List<string> FotosUrl { get; set; }
        public string FotoEcommerceB64 { get; set; }
        public List<Lote> Lotes { get; set; }
        public string DescripcionCortaEcommerce { get; set; }
        public DateTime FechaHabilitadoInicio { get; set; }
        public DateTime FechaHabilitadoFin { get; set; }
        public List<string> ProductosRelacionados { get; set; }
        public List<string> ProductosRentables { get; set; }
        public List<string> ProductosCruzados { get; set; }
        public List<ProductoImagenUrl> ProductosImagenUrl { get; set; }
        public Guid IdSeguridad { get; set; }
        public decimal PorcentajeProduccion { get; set; }
        public List<Presentacion> Presentacion { get; set; }
        public Error Error { get; set; }
        public string CodigoProveedor { get; set; }
        public decimal PorcentajeDescuento1 { get; set; }
        public decimal PorcentajeDescuento2 { get; set; }
        public decimal PorcentajeDescuento3 { get; set; }
        public decimal PorcentajeDescuento4 { get; set; }
        public decimal PorcentajeDescuento5 { get; set; }
        public decimal PorcentajeDescuento6 { get; set; }
        public decimal PorcentajeDescuento7 { get; set; }
        public decimal PorcentajeDescuento8 { get; set; }
        public decimal PrecioCompra { get; set; }
        public short CapturaCantidad { get; set; }
        public short Incentivo { get; set; }
        public short IvaMonofasico { get; set; }
        public short ListaChequeo { get; set; }
        public short ActualizaDescripcion { get; set; }
        public decimal DescuentoMaximo { get; set; }
        public short ImpuestoPlastico { get; set; }
        public short ProductoExcluido { get; set; }
        public decimal Control { get; set; }
        public decimal Peso { get; set; }
        public int Ancho { get; set; }
        public int Alto { get; set; }
        public int Largo { get; set; }
        public short EmbalajeIndividual { get; set; }
        public string ParametroTexto4 { get; set; }
        public string ParametroTexto5 { get; set; }
        public string ParametroTexto6 { get; set; }
        public string ParametroTexto7 { get; set; }
        public string ParametroTexto8 { get; set; }
        public string ParametroTexto9 { get; set; }
        public string CodigoProductoPrincipal { get; set; }
        public string CodigoConceptoPago { get; set; }
        public List<string> ProductosEquivalentes { get; set; }
        public short Visibilidad { get; set; }
        public short Maximos { get; set; }
        public short Minimos { get; set; }
        public string DescripcionUrlEcommerce { get; set; }
        public DateTime FechaProductoNuevoInicio { get; set; }
        public DateTime FechaProductoNuevoFin { get; set; }
        public short HabilitaMensaje { get; set; }
        public short BajoPedido { get; set; }
        public short MostrarProducto { get; set; }

        public Producto()
        {
            this.CodigoGrupo = "01";
            this.CodigoClase = "0";
            this.CodigoTipo = "01";
            this.CodigoUnidad = "Und";
            this.CodigoUnidadCompra = "Und";
            this.ValidarKardex = 1;
            this.CodigoTarifaRteFte = "1";
            this.CodigoTarifaImpuesto1 = "0";
            this.CodigoTarifaImpuesto2 = "0";
            this.Vigente = 1;
            this.CodigoMoneda = "01";
            this.CodigoParametro1 = "01";
        }


        /// <summary>
        /// Convierte los datos de producto a producto ecommerce
        /// </summary>
        /// <param name="producto">datos del producto</param>
        /// <param name="categorias">categorías del producto</param>
        /// <param name="equivalentes">productos equivalentes del producto</param>
        /// <param name="imagenes">imágenes del producto</param>
        /// <returns>producto ecommerce</returns>
        public Producto Convertir(TblProductos objeto_bd, List<TblImagenes> imagenes, bool incluir_foto = false, string ruta_WS = "", string nit = "")
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblProductos", "Línea"));

                Producto retorno = new Producto();

                List<TblProductosEquivalentes> tbl_equivalentes = objeto_bd.TblProductosEquivalentes.ToList();

                retorno.Codigo = objeto_bd.StrIdProducto;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoEAN = objeto_bd.Strauxiliar;
                retorno.CodigoAlterno = objeto_bd.StrCodAlterno;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.CodigoGrupo = objeto_bd.StrGrupo;
                retorno.CodigoClase = objeto_bd.StrClase;
                retorno.CodigoTipo = objeto_bd.StrTipo;
                retorno.CodigoUnidad = objeto_bd.StrUnidad;
                retorno.CodigoUnidadCompra = objeto_bd.StrUndCompra;
                retorno.Precio1 = objeto_bd.IntPrecio1;
                retorno.Precio2 = objeto_bd.IntPrecio2;
                retorno.Precio3 = objeto_bd.IntPrecio3;
                retorno.Precio4 = objeto_bd.IntPrecio4;
                retorno.Precio5 = objeto_bd.IntPrecio5;
                retorno.Precio6 = objeto_bd.IntPrecio6;
                retorno.Precio7 = objeto_bd.IntPrecio7;
                retorno.Precio8 = objeto_bd.IntPrecio8;
                retorno.Precio1 = objeto_bd.IntPrecio1;
                retorno.Precio2 = objeto_bd.IntPrecio2;
                retorno.Precio3 = objeto_bd.IntPrecio3;
                retorno.Precio4 = objeto_bd.IntPrecio4;
                retorno.Precio5 = objeto_bd.IntPrecio5;
                retorno.Precio6 = objeto_bd.IntPrecio6;
                retorno.Precio7 = objeto_bd.IntPrecio7;
                retorno.Precio8 = objeto_bd.IntPrecio8;
                retorno.PrecioCompra = objeto_bd.IntPrecioCompra;
                retorno.ImpuestoConsumo = objeto_bd.IntImpConsumo;
                retorno.ValidarKardex = objeto_bd.IntKardex;
                retorno.ManejaLote = objeto_bd.IntManLote;
                retorno.CodigoTarifaIVA = objeto_bd.IntIva;
                retorno.CodigoTarifaRteFte = objeto_bd.IntRetencion;
                retorno.CodigoTarifaImpuesto1 = objeto_bd.IntImpuesto1;
                retorno.CodigoTarifaImpuesto2 = objeto_bd.IntImpuesto2;
                retorno.AplicaICA = objeto_bd.IntIca;
                retorno.Vigente = objeto_bd.IntVigente;
                retorno.Marcado = objeto_bd.IntMarcado;
                retorno.AIU = objeto_bd.IntAIU;
                retorno.CodigoMoneda = objeto_bd.StrMoneda;
                retorno.CodigoProveedor = objeto_bd.StrProveedor;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.ActualizaPrecio = objeto_bd.IntActualizaPrecio;
                retorno.Orden = objeto_bd.StrOrden;
                retorno.ParametroTexto1 = objeto_bd.StrParam1;
                retorno.ParametroTexto2 = objeto_bd.StrParam2;
                retorno.ParametroTexto3 = objeto_bd.StrParam3;
                retorno.CodigoParametro1 = objeto_bd.StrPParametro1;
                retorno.CodigoParametro2 = objeto_bd.StrPParametro2;
                retorno.CodigoParametro3 = objeto_bd.StrPParametro3;
                retorno.CodigoParametro4 = objeto_bd.StrPParametro4;
                retorno.CodigoParametro5 = objeto_bd.StrPParametro5;
                retorno.CodigoParametro6 = objeto_bd.StrPParametro6;
                retorno.Puntos = (objeto_bd.IntPuntos.HasValue) ? (objeto_bd.IntPuntos.Value) : (short)0;
                retorno.Descuento = objeto_bd.IntDescuento;
                retorno.DescuentoPromocion = objeto_bd.IntDescPromocion;
                retorno.Ecommerce = objeto_bd.IntHabilitarProd;
                retorno.Movil = objeto_bd.IntMovil;
                retorno.Incentivo = objeto_bd.IntIncentivo;
                retorno.FechaActualizacion = (objeto_bd.DatFechaAct.HasValue) ? objeto_bd.DatFechaAct.Value : new DateTime(1990, 1, 1);
                retorno.FechaConsulta = (objeto_bd.DatFechaSmart.HasValue) ? objeto_bd.DatFechaSmart.Value : new DateTime(1990, 1, 1);
                retorno.PorcentajeProduccion = objeto_bd.IntPorcentajeProduccion;

                if (objeto_bd.DatFechaIPromocion.HasValue)
                    retorno.FechaInicioPromocion = objeto_bd.DatFechaIPromocion.Value;

                if (objeto_bd.DatFechaFPromocion.HasValue)
                    retorno.FechaFinPromocion = objeto_bd.DatFechaFPromocion.Value;

                if (incluir_foto && imagenes.Count > 0)
                {
                    //valida si se deben actualizar los archivos.
                    //bool actualizar = validarActualizacion(objeto_bd);
                    //retorno.Actualiza = actualizar;

                    if (!string.IsNullOrWhiteSpace(ruta_WS))
                    {
                        //ProductoImagen clase_imagenes = new ProductoImagen();

                        //retorno.ProductosImagenUrl = clase_imagenes.GestionImagenes(imagenes, objeto_bd.StrIdProducto, ruta_WS, nit, actualizar);
                        retorno.FotosUrl = retorno.ProductosImagenUrl.Select(x => x.Url).ToList();
                        retorno.FotoEcommerce = retorno.FotosUrl.FirstOrDefault();
                    }

                    //string imgBase64 = Convert.ToBase64String(imagenes.First().Imagen.ToArray());
                    TblImagenes imagen_b64 = imagenes.Where(x => x.IntOrden == 1 && x.Imagen != null).FirstOrDefault();

                    if (imagen_b64 != null)
                    {
                        string imgBase64 = Convert.ToBase64String(imagen_b64.Imagen.ToArray());
                        retorno.FotoEcommerceB64 = imgBase64;
                    }
                    else
                        retorno.FotoEcommerceB64 = string.Empty;
                }

                retorno.ValorIva = Convert.ToDecimal(objeto_bd.TblIvas.intValor);

                MaximoMinimo maximo_Minimo = new MaximoMinimo();
                ProductoCategoria producto_Categoria = new ProductoCategoria();

                if (objeto_bd.TblMaximoMinimo.Any())
                    retorno.MaximoMinimo = (from maximo_minimo in objeto_bd.TblMaximoMinimo select maximo_Minimo.Convertir(maximo_minimo)).ToList();

                if (objeto_bd.TblProductosXCategoria.Any())
                    retorno.ProductoCategoria = (from categoria in objeto_bd.TblProductosXCategoria select producto_Categoria.Convertir(categoria)).ToList();

                retorno.DescripcionCortaEcommerce = objeto_bd.StrDescripcionCorta;
                retorno.FechaHabilitadoInicio = (objeto_bd.DatFechaIProdHab.HasValue) ? objeto_bd.DatFechaIProdHab.Value : new DateTime(1990, 1, 1);
                retorno.FechaHabilitadoFin = (objeto_bd.DatFechaFProdHab.HasValue) ? objeto_bd.DatFechaFProdHab.Value : new DateTime(1990, 1, 1);
                retorno.ProductosEquivalentes = tbl_equivalentes.Where(s => s.IntProceso == 0).Select(a => a.StrEquivalente).ToList();
                retorno.ProductosRelacionados = tbl_equivalentes.Where(s => s.IntProceso == 1).Select(a => a.StrEquivalente).ToList();
                retorno.ProductosRentables = tbl_equivalentes.Where(s => s.IntProceso == 2).Select(a => a.StrEquivalente).ToList();
                retorno.ProductosCruzados = tbl_equivalentes.Where(s => s.IntProceso == 3).Select(a => a.StrEquivalente).ToList();
                retorno.IdSeguridad = retorno.IdSeguridad;
                retorno.IvaMonofasico = objeto_bd.IntIvaMonofasico;
                retorno.ListaChequeo = objeto_bd.IntListaChequeo;
                retorno.ActualizaDescripcion = objeto_bd.IntActualizaDescripcion;
                retorno.DescuentoMaximo = objeto_bd.IntDescuentoMax;
                retorno.ImpuestoPlastico = objeto_bd.IntImpPlastico;
                retorno.ProductoExcluido = objeto_bd.IntProductoExcluido;
                retorno.Control = objeto_bd.IntControl;
                retorno.Peso = objeto_bd.IntPeso;
                retorno.Ancho = objeto_bd.IntAncho;
                retorno.Alto = objeto_bd.IntAlto;
                retorno.Largo = objeto_bd.IntLargo;
                retorno.ParametroTexto4 = objeto_bd.StrParam1;
                retorno.ParametroTexto5 = objeto_bd.StrParam1;
                retorno.ParametroTexto6 = objeto_bd.StrParam1;
                retorno.ParametroTexto7 = objeto_bd.StrParam1;
                retorno.ParametroTexto8 = objeto_bd.StrParam1;
                retorno.ParametroTexto9 = objeto_bd.StrParam1;
                retorno.CodigoProductoPrincipal = objeto_bd.StrProductoPpal;
                retorno.CodigoConceptoPago = objeto_bd.StrConceptoPago;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;
                retorno.Maximos = objeto_bd.IntMaximos;
                retorno.Minimos = objeto_bd.IntMinimos;
                retorno.DescripcionUrlEcommerce = objeto_bd.StrDescripcionUrlEcomerce;
                retorno.HabilitaMensaje = objeto_bd.IntHabilitar;
                retorno.BajoPedido = objeto_bd.IntBajoPedido;
                retorno.MostrarProducto = objeto_bd.IntMostrarPedido;

                return retorno;
            }
            catch (Exception excepcion)
            {
                string cod = objeto_bd.StrIdProducto;
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblProductos">objeto de base de datos</param>
        /// <returns type="Producto">objeto de servicios</returns>
        public Producto Convertir(TblProductos objeto_bd, bool incluir_foto = false)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblProductos", "Producto"));

                Producto retorno = new Producto();

                retorno.Codigo = objeto_bd.StrIdProducto;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.CodigoEAN = objeto_bd.Strauxiliar;
                retorno.CodigoAlterno = objeto_bd.StrCodAlterno;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.CodigoGrupo = objeto_bd.StrGrupo;
                retorno.CodigoClase = objeto_bd.StrClase;
                retorno.CodigoTipo = objeto_bd.StrTipo;
                retorno.CodigoUnidad = objeto_bd.StrUnidad;
                retorno.CodigoUnidadCompra = objeto_bd.StrUndCompra;
                retorno.Precio1 = objeto_bd.IntPrecio1;
                retorno.Precio2 = objeto_bd.IntPrecio2;
                retorno.Precio3 = objeto_bd.IntPrecio3;
                retorno.Precio4 = objeto_bd.IntPrecio4;
                retorno.Precio5 = objeto_bd.IntPrecio5;
                retorno.Precio6 = objeto_bd.IntPrecio6;
                retorno.Precio7 = objeto_bd.IntPrecio7;
                retorno.Precio8 = objeto_bd.IntPrecio8;
                retorno.PorcentajeDescuento1 = objeto_bd.IntPorDesc1;
                retorno.PorcentajeDescuento2 = objeto_bd.IntPorDesc2;
                retorno.PorcentajeDescuento3 = objeto_bd.IntPorDesc3;
                retorno.PorcentajeDescuento4 = objeto_bd.IntPorDesc4;
                retorno.PorcentajeDescuento5 = objeto_bd.IntPorDesc5;
                retorno.PorcentajeDescuento6 = objeto_bd.IntPorDesc6;
                retorno.PorcentajeDescuento7 = objeto_bd.IntPorDesc7;
                retorno.PorcentajeDescuento8 = objeto_bd.IntPorDesc8;
                retorno.PrecioCompra = objeto_bd.IntPrecioCompra;
                retorno.ImpuestoConsumo = objeto_bd.IntImpConsumo;
                retorno.ValidarKardex = objeto_bd.IntKardex;
                retorno.ManejaLote = objeto_bd.IntManLote;
                retorno.CodigoTarifaIVA = objeto_bd.IntIva;
                retorno.CodigoTarifaRteFte = objeto_bd.IntRetencion;
                retorno.CodigoTarifaImpuesto1 = objeto_bd.IntImpuesto1;
                retorno.CodigoTarifaImpuesto2 = objeto_bd.IntImpuesto2;
                retorno.AplicaICA = objeto_bd.IntIca;
                retorno.Vigente = objeto_bd.IntVigente;
                retorno.Marcado = objeto_bd.IntMarcado;
                retorno.AIU = objeto_bd.IntAIU;
                retorno.CodigoMoneda = objeto_bd.StrMoneda;
                retorno.CodigoProveedor = objeto_bd.StrProveedor;
                retorno.Porcentaje = objeto_bd.IntPorcentaje;
                retorno.ActualizaPrecio = objeto_bd.IntActualizaPrecio;
                retorno.Orden = objeto_bd.StrOrden;
                retorno.ParametroTexto1 = objeto_bd.StrParam1;
                retorno.ParametroTexto2 = objeto_bd.StrParam2;
                retorno.ParametroTexto3 = objeto_bd.StrParam3;
                retorno.CodigoParametro1 = objeto_bd.StrPParametro1;
                retorno.CodigoParametro2 = objeto_bd.StrPParametro2;
                retorno.CodigoParametro3 = objeto_bd.StrPParametro3;
                retorno.CodigoParametro4 = objeto_bd.StrPParametro4;
                retorno.CodigoParametro5 = objeto_bd.StrPParametro5;
                retorno.CodigoParametro6 = objeto_bd.StrPParametro6;
                retorno.Puntos = (objeto_bd.IntPuntos.HasValue) ? (objeto_bd.IntPuntos.Value) : (short)0;
                retorno.Descuento = objeto_bd.IntDescuento;
                retorno.DescuentoPromocion = objeto_bd.IntDescPromocion;
                retorno.Ecommerce = objeto_bd.IntHabilitarProd;
                retorno.Movil = objeto_bd.IntMovil;
                retorno.Incentivo = objeto_bd.IntIncentivo;
                retorno.FechaActualizacion = (objeto_bd.DatFechaAct.HasValue) ? objeto_bd.DatFechaAct.Value : new DateTime(1990, 1, 1);
                retorno.FechaConsulta = (objeto_bd.DatFechaSmart.HasValue) ? objeto_bd.DatFechaSmart.Value : new DateTime(1990, 1, 1);
                retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;
                retorno.PorcentajeProduccion = objeto_bd.IntPorcentajeProduccion;
                retorno.IvaMonofasico = objeto_bd.IntIvaMonofasico;
                retorno.ListaChequeo = objeto_bd.IntListaChequeo;
                retorno.ActualizaDescripcion = objeto_bd.IntActualizaDescripcion;
                retorno.DescuentoMaximo = objeto_bd.IntDescuentoMax;
                retorno.ImpuestoPlastico = objeto_bd.IntImpPlastico;
                retorno.ProductoExcluido = objeto_bd.IntProductoExcluido;
                retorno.Control = objeto_bd.IntControl;
                retorno.Peso = objeto_bd.IntPeso;
                retorno.Ancho = objeto_bd.IntAncho;
                retorno.Alto = objeto_bd.IntAlto;
                retorno.Largo = objeto_bd.IntLargo;
                retorno.ParametroTexto4 = objeto_bd.StrParam1;
                retorno.ParametroTexto5 = objeto_bd.StrParam1;
                retorno.ParametroTexto6 = objeto_bd.StrParam1;
                retorno.ParametroTexto7 = objeto_bd.StrParam1;
                retorno.ParametroTexto8 = objeto_bd.StrParam1;
                retorno.ParametroTexto9 = objeto_bd.StrParam1;
                retorno.CodigoProductoPrincipal = objeto_bd.StrProductoPpal;
                retorno.CodigoConceptoPago = objeto_bd.StrConceptoPago;
                retorno.Visibilidad = objeto_bd.IntVisibilidad;
                retorno.Maximos = objeto_bd.IntMaximos;
                retorno.Minimos = objeto_bd.IntMinimos;
                retorno.DescripcionUrlEcommerce = objeto_bd.StrDescripcionUrlEcomerce;
                retorno.FechaHabilitadoInicio = (objeto_bd.DatFechaIProdHab.HasValue) ? objeto_bd.DatFechaIProdHab.Value : new DateTime(1990, 1, 1);
                retorno.FechaHabilitadoFin = (objeto_bd.DatFechaFProdHab.HasValue) ? objeto_bd.DatFechaFProdHab.Value : new DateTime(1990, 1, 1);
                retorno.FechaProductoNuevoInicio = (objeto_bd.DatFechaIProdNuevo.HasValue) ? objeto_bd.DatFechaIProdNuevo.Value : new DateTime(1990, 1, 1);
                retorno.FechaProductoNuevoFin = (objeto_bd.DatFechaFProdNuevo.HasValue) ? objeto_bd.DatFechaFProdNuevo.Value : new DateTime(1990, 1, 1);
                retorno.HabilitaMensaje = objeto_bd.IntHabilitar;
                retorno.BajoPedido = objeto_bd.IntBajoPedido;
                retorno.MostrarProducto = objeto_bd.IntMostrarPedido;

                if (objeto_bd.DatFechaIPromocion.HasValue)
                    retorno.FechaInicioPromocion = objeto_bd.DatFechaIPromocion.Value;

                if (objeto_bd.DatFechaFPromocion.HasValue)
                    retorno.FechaFinPromocion = objeto_bd.DatFechaFPromocion.Value;

                MaximoMinimo maximo_Minimo = new MaximoMinimo();
                if (objeto_bd.TblMaximoMinimo.Any())
                    retorno.MaximoMinimo = (from maximo_minimo in objeto_bd.TblMaximoMinimo select maximo_Minimo.Convertir(maximo_minimo)).ToList();

                Presentacion presentacion = new Presentacion();
                if (objeto_bd.TblPresentacion.Any())
                    retorno.Presentacion = (from item in objeto_bd.TblPresentacion select presentacion.Convertir(item)).ToList();

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_bd_serv" type="Producto">objeto de servicios</param>
        /// <returns type="TblProductos">objeto de base de datos</returns>
        public TblProductos Convertir(Producto objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Producto", "Línea"));

                //objeto_ws.Validar();

                TblProductos retorno = new TblProductos();
                retorno.StrIdProducto = objeto_ws.Codigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.Strauxiliar = objeto_ws.CodigoEAN;
                retorno.StrCodAlterno = objeto_ws.CodigoAlterno;
                retorno.StrLinea = objeto_ws.CodigoLinea;
                retorno.StrGrupo = objeto_ws.CodigoGrupo;
                retorno.StrClase = objeto_ws.CodigoClase;
                retorno.StrTipo = objeto_ws.CodigoTipo;
                retorno.StrUnidad = objeto_ws.CodigoUnidad;
                retorno.StrUndCompra = objeto_ws.CodigoUnidadCompra;
                retorno.IntPrecio1 = objeto_ws.Precio1;
                retorno.IntPrecio2 = objeto_ws.Precio2;
                retorno.IntPrecio3 = objeto_ws.Precio3;
                retorno.IntPrecio4 = objeto_ws.Precio4;
                retorno.IntPrecio5 = objeto_ws.Precio5;
                retorno.IntPrecio6 = objeto_ws.Precio6;
                retorno.IntPrecio7 = objeto_ws.Precio7;
                retorno.IntPrecio8 = objeto_ws.Precio8;
                retorno.IntPorDesc1 = objeto_ws.PorcentajeDescuento1;
                retorno.IntPorDesc2 = objeto_ws.PorcentajeDescuento2;
                retorno.IntPorDesc3 = objeto_ws.PorcentajeDescuento3;
                retorno.IntPorDesc4 = objeto_ws.PorcentajeDescuento4;
                retorno.IntPorDesc5 = objeto_ws.PorcentajeDescuento5;
                retorno.IntPorDesc6 = objeto_ws.PorcentajeDescuento6;
                retorno.IntPorDesc7 = objeto_ws.PorcentajeDescuento7;
                retorno.IntPorDesc8 = objeto_ws.PorcentajeDescuento8;
                retorno.IntPrecioCompra = objeto_ws.PrecioCompra;
                retorno.IntImpConsumo = objeto_ws.ImpuestoConsumo;
                retorno.IntKardex = objeto_ws.ValidarKardex;
                retorno.IntManLote = objeto_ws.ManejaLote;
                retorno.IntIva = objeto_ws.CodigoTarifaIVA;
                retorno.IntRetencion = objeto_ws.CodigoTarifaRteFte;
                retorno.IntImpuesto1 = objeto_ws.CodigoTarifaImpuesto1;
                retorno.IntImpuesto2 = objeto_ws.CodigoTarifaImpuesto2;
                retorno.IntIca = objeto_ws.AplicaICA;
                retorno.IntVigente = objeto_ws.Vigente;
                retorno.IntMarcado = objeto_ws.Marcado;
                //retorno.IntAIU = objeto_ws.AIU;
                retorno.StrMoneda = objeto_ws.CodigoMoneda;
                retorno.StrProveedor = objeto_ws.CodigoProveedor;
                //retorno.IntPorcentaje = objeto_ws.Porcentaje;
                //retorno.IntActualizaPrecio = objeto_ws.ActualizaPrecio;
                retorno.StrOrden = objeto_ws.Orden;
                retorno.StrParam1 = objeto_ws.ParametroTexto1;
                retorno.StrParam2 = objeto_ws.ParametroTexto2;
                retorno.StrParam3 = objeto_ws.ParametroTexto3;
                retorno.StrPParametro1 = objeto_ws.CodigoParametro1;
                retorno.IntPuntos = objeto_ws.Puntos;
                retorno.IntDescuento = objeto_ws.Descuento;
                retorno.IntDescPromocion = objeto_ws.DescuentoPromocion;
                retorno.IntMovil = objeto_ws.Movil;
                retorno.IntHabilitarProd = objeto_ws.Ecommerce;
                retorno.IntIncentivo = objeto_ws.Incentivo;
                retorno.DatFechaAct = objeto_ws.FechaActualizacion;
                retorno.DatFechaSmart = objeto_ws.FechaConsulta;
                retorno.IdSeguridad = objeto_ws.IdSeguridad;
                retorno.IntPorcentajeProduccion = objeto_ws.PorcentajeProduccion;
                retorno.IntIvaMonofasico = objeto_ws.IvaMonofasico;
                retorno.IntListaChequeo = objeto_ws.ListaChequeo;
                retorno.IntActualizaDescripcion = objeto_ws.ActualizaDescripcion;
                retorno.IntDescuentoMax = objeto_ws.DescuentoMaximo;
                retorno.IntImpPlastico = objeto_ws.ImpuestoPlastico;
                retorno.IntProductoExcluido = objeto_ws.ProductoExcluido;
                retorno.IntControl = objeto_ws.Control;
                retorno.IntPeso = objeto_ws.Peso;
                retorno.IntAncho = objeto_ws.Ancho;
                retorno.IntAlto = objeto_ws.Alto;
                retorno.IntLargo = objeto_ws.Largo;
                retorno.StrParam4 = objeto_ws.ParametroTexto4;
                retorno.StrParam5 = objeto_ws.ParametroTexto5;
                retorno.StrParam6 = objeto_ws.ParametroTexto6;
                retorno.StrParam7 = objeto_ws.ParametroTexto7;
                retorno.StrParam8 = objeto_ws.ParametroTexto8;
                retorno.StrParam9 = objeto_ws.ParametroTexto9;
                retorno.StrProductoPpal = objeto_ws.CodigoProductoPrincipal;
                retorno.StrConceptoPago = objeto_ws.CodigoConceptoPago;
                retorno.IntVisibilidad = objeto_ws.Visibilidad;
                retorno.IntMaximos = objeto_ws.Maximos;
                retorno.IntMinimos = objeto_ws.Minimos;
                retorno.StrDescripcionUrlEcomerce = objeto_ws.DescripcionUrlEcommerce;
                retorno.DatFechaIProdHab = objeto_ws.FechaHabilitadoInicio;
                retorno.DatFechaFProdHab = objeto_ws.FechaHabilitadoFin;
                retorno.DatFechaIProdNuevo = (objeto_ws.FechaProductoNuevoInicio == DateTime.MinValue) ? new DateTime(1990, 1, 1) : objeto_ws.FechaProductoNuevoInicio;
                retorno.DatFechaFProdNuevo = (objeto_ws.FechaProductoNuevoFin == DateTime.MinValue) ? new DateTime(1990, 1, 1) : objeto_ws.FechaProductoNuevoFin;
                retorno.IntHabilitar = objeto_ws.HabilitaMensaje;
                retorno.IntBajoPedido = objeto_ws.BajoPedido;
                retorno.IntMostrarPedido = objeto_ws.MostrarProducto;

                if (objeto_ws.FechaInicioPromocion != null)
                    retorno.DatFechaIPromocion = objeto_ws.FechaInicioPromocion;

                if (objeto_ws.FechaFinPromocion != null)
                    retorno.DatFechaFPromocion = objeto_ws.FechaFinPromocion;

                MaximoMinimo maximo_Minimo = new MaximoMinimo();
                if (objeto_ws.MaximoMinimo != null && objeto_ws.MaximoMinimo.Count > 0)
                    (
                        (List<TblMaximoMinimo>)retorno.TblMaximoMinimo).AddRange(from item in objeto_ws.MaximoMinimo select maximo_Minimo.Convertir(item)
                    );

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
