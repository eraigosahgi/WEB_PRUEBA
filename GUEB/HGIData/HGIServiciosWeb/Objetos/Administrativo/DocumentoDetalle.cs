using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public class DocumentoDetalle
    {
        public short Empresa { get; set; }
        public string Transaccion { get; set; }
        public int Documento { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public string Serie2 { get; set; }
        public string Producto { get; set; }
        public string Lote { get; set; }
        public string Bodega { get; set; }
        public string Serie { get; set; }
        public string Serie1 { get; set; }
        public int Id { get; set; }
        public decimal CantidadDocumento { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
        public decimal Factor { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal ValorDescuento { get; set; }
        public decimal ValorIva { get; set; }
        public decimal ValorImpuesto1 { get; set; }
        public decimal ValorImpuesto2 { get; set; }
        public decimal ValorCosto { get; set; }
        public int DocumentoRerenciaD { get; set; }
        public decimal CostoAgregado { get; set; }
        public decimal ReteFte { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal ValorUnitarioSaldoI { get; set; }
        public decimal SaldoFinal { get; set; }
        public decimal ValorUnitarioSaldoF { get; set; }
        public System.Nullable<System.DateTime> Fecha1 { get; set; }
        public System.Nullable<System.DateTime> Fecha2 { get; set; }
        public string Sucursal { get; set; }
        public string CentroCosto { get; set; }
        public string SubcentroCosto { get; set; }
        public string Descripcion1 { get; set; }
        public string Tercero { get; set; }
        public string Vinculado { get; set; }
        public string Vendedor { get; set; }
        public short Tipo { get; set; }
        public Error Error { get; set; }
        public string Serie3 { get; set; }
        public System.Guid IdSeguridad { get; set; }
        public bool ProductoGratis { get; set; }
        public string CodigoUbicacion { get; set; }
        public decimal ValorBaseImpuesto { get; set; }
        public string ProductoDescripcion { get; set; }
        public string ActivoFijo { get; set; }
        public bool RegistroTransporte { get; set; }
    }
}
