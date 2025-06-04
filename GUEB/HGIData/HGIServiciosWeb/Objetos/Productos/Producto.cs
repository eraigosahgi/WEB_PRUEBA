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

        //Los convertir están en Ctrl_Productos
    }
}
