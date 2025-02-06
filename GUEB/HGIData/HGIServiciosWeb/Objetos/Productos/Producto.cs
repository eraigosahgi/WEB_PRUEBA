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

    }
}
