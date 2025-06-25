using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class PedidoPendienteReporte
    {
        public short Empresa { get; set; }
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public string CodigoProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public string NitTercero { get; set; }
        public string NombreTercero { get; set; }
        public string CodigoZona { get; set; }
        public string NombreZona { get; set; }
        public string OtrosDatosTercero { get; set; }
        public string CodigoSucursal { get; set; }
        public string NombreSucursal { get; set; }
        public string CodigoVendedor { get; set; }
        public string NombreVendedor { get; set; }
        public System.DateTime FechaDocumento { get; set; }
        public string Estado { get; set; }
        public string CodigoTransaccion { get; set; }
        public string NombreTransaccion { get; set; }
        public int NumeroDocumento { get; set; }
        public string DocumentoReferencia { get; set; }
        public System.Nullable<decimal> ValorUnitario { get; set; }
        public System.Nullable<decimal> ValorTotalDetalle { get; set; }
        public System.Nullable<decimal> CantidadDocumento { get; set; }
        public System.Nullable<decimal> Despachado { get; set; }
        public System.Nullable<decimal> Cancelado { get; set; }
        public System.Nullable<decimal> SaldoFinal { get; set; }
        public string CodigoBodega { get; set; }
        public string CodigoReferencia { get; set; }
        public string NombreReferencia { get; set; }
        public System.Nullable<int> Id { get; set; }
        public string Observacion { get; set; }
        public string TipoEvento { get; set; }
        public string DescripcionEvento { get; set; }
    }
    

    public class PedidoPendienteEncabezado
    {
        public short Empresa { get; set; }
        public short Anyo { get; set; }
        public short Periodo { get; set; }
        public System.DateTime FechaDocumento { get; set; }
        public string Estado { get; set; }
        public string CodigoTransaccion { get; set; }
        public string NombreTransaccion { get; set; }
        public int NumeroDocumento { get; set; }
        public string NitTercero { get; set; }
        public string NombreTercero { get; set; }
        public List<PedidoPendienteReporte> DetallesPedido { get; set; }
        public short Gestion { get; set; }
    }
}