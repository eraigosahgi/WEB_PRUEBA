using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoDetalleReporte
    {
        public short Anyo { get; set; }
        public short Mes { get; set; }
        public int Dia { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public string NombreVendedor { get; set; }
        public string CodigoLinea { get; set; }
        public string NombreLinea { get; set; }
        public string CodigoGrupo { get; set; }
        public string NombreGrupo { get; set; }
        public string CodigoParametro1Producto { get; set; }
        public string NombreParametro1Producto { get; set; }
        public string CodigoAlterno { get; set; }
        public string CodigoEAN { get; set; }
        public string Dato3Producto { get; set; }
        public string NitProveedor { get; set; }
        public string NombreProveedor { get; set; }
        public string NombreCiudadProveedor { get; set; }
        public string CodigoUnidadMedida { get; set; }
        public string NombreUnidadMedida { get; set; }
        public string CodigoTransaccion { get; set; }
        public string NombreTransaccion { get; set; }
        public int NumeroDocumento { get; set; }
        public string CodigoBodega { get; set; }
        public string NombreBodega { get; set; }
        public string Lote { get; set; }
        public string CodigoSubcentroCosto { get; set; }
        public string NombreSubcentroCosto { get; set; }
        public string NombreTercero { get; set; }
        public string NitTercero { get; set; }
        public string NombreZonaTercero { get; set; }
        public string DireccionTercero { get; set; }
        public string TelefonoTercero { get; set; }
        public string NombreCiudadTercero { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal CantidadDocumento { get; set; }
        public decimal ValorTotalDetalle { get; set; }
        public decimal ValorNeto { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal CostoTotal { get; set; }
        public decimal IvaUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorDescuentoDetalle { get; set; }
        public decimal ValorDescuentoTotal { get; set; }
        public decimal IvaTotal { get; set; }
        public decimal MargenUtilidad { get; set; }
        public int Id { get; set; }
        public System.Nullable<DateTime> FechaVencimientoLote { get; set; }
        public int NumeroPedido { get; set; }
        public string FotoProducto { get; set; }
        public bool ActualizaFoto { get; set; }
        public string TipoEvento { get; set; }
        public string DescripcionTipoEvento { get; set; }
    }
}
