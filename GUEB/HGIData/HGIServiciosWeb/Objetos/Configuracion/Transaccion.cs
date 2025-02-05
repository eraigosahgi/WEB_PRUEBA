using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Transaccion
    {
        public short Empresa { get; set; }
        public string Codigo { get; set; }
        public short Estado { get; set; }
        public string Descripcion { get; set; }
        public short TipoTransaccion { get; set; }
        public short IvaIncluido { get; set; }
        public short Descuento { get; set; }
        public short ImprimeCantidad0 { get; set; }
        public short CapturaDescuento { get; set; }
        public short CapturaPorDescuento { get; set; }
        public short ValidaPorDescuento { get; set; }
        public string Resolucion { get; set; }
        public string Observaciones { get; set; }
        public int ObservacionTercero { get; set; }
        public short ManejaConsecutivo { get; set; }
        public short Visible { get; set; }
        public short Fletes { get; set; }
        public short IvaFlete { get; set; }
        public string BodegaDefecto { get; set; }
        public string TerceroDefecto { get; set; }
        public short ControlaFecha { get; set; }
        public int Cuadre { get; set; }
        public short BloqueoFecha { get; set; }
        public string Prefijo { get; set; }
        public System.Nullable<System.DateTime> FechaResolucion { get; set; }
        public int DocumentoInicial { get; set; }
        public int DocumentoFinal { get; set; }
        public short ControlRangos { get; set; }
        public int ControlExistencias { get; set; }
        public int PlazoDocumento { get; set; }
        public TransaccionOpcionExtra PermisoTransaccion { get; set; }
        public short CuentaPorCobrar { get; set; }
        public short CarteraPredeterminada { get; set; }
        public short PrecioUnitario { get; set; }
        public int CalculoIva { get; set; }
        public string TipoReciboPago { get; set; }
        public short OrigenConceptoPago { get; set; }
        public short TerceroRefCia { get; set; }
        public string NombreTerceroRef { get; set; }
        public string FactorDescripcion { get; set; }
        public short FactorHabilita { get; set; }
        public short FactorValidaCantidad { get; set; }
        public short FactorTotalCantidad { get; set; }
        public short FactorNoCantidad { get; set; }
        public short FactorCalculoSeries { get; set; }
        public short Ajuste { get; set; }
        public short PuntoVenta { get; set; }
        public short ValidaDocRef { get; set; }
        public short ManejaPuntos { get; set; }
        public short BodegaDetalle { get; set; }
        public short VinculadoDetalle { get; set; }
        public short EncBodega { get; set; }
        public short DetDescripcion1 { get; set; }
        public short DetLote { get; set; }
        public short DetTalla { get; set; }
        public short DetColor { get; set; }
        public short DetAutoincrementaSerie { get; set; }
        public short DetSerie { get; set; }
        public short DetSerie1 { get; set; }
        public short DetSerie2 { get; set; }
        public short DetSerie3 { get; set; }
        public short ManejaCuotas { get; set; }
        public short SmartPdfAdjunto { get; set; }
        public string CampaniaMail { get; set; }
        public int ValorUnitarioProduccion { get; set; }
        public short DocVendedorUsuario { get; set; }
        public short DocVendedor { get; set; }
        public short ManejaProductoGratis { get; set; }
        public short FormatoMovil { get; set; }
        public bool PosicionTextoFormatoMovil { get; set; }
        public string TextoFormatoMovil { get; set; }
        public short ManejaMenudeo { get; set; }
        public short OrigenPrecioUnitario { get; set; }
        public short ManejaImpuesto1 { get; set; }
        public short ManejaImpuesto2 { get; set; }

    }
}
