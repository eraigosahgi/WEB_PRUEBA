namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DblParametrosContabilidad")]
    public partial class DblParametrosContabilidad
    {
        public int Id { get; set; }

        public int? IntEmpresa { get; set; }

        public short? IntTipo { get; set; }

        public short? IntTransaccion { get; set; }

        [StringLength(50)]
        public string StrLinea { get; set; }

        [StringLength(50)]
        public string IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPorcentaje { get; set; }

        public short? StrNaturaleza { get; set; }

        [StringLength(50)]
        public string StrCuenta { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [StringLength(10)]
        public string StrComprobante { get; set; }

        public DateTime? StrFecha { get; set; }

        [StringLength(50)]
        public string StrDocumento { get; set; }

        [StringLength(50)]
        public string StrDocRef { get; set; }

        [StringLength(50)]
        public string StrNit { get; set; }

        [StringLength(50)]
        public string StrAgrupar { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        [StringLength(50)]
        public string IntBase { get; set; }

        public short? IntVigente { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        [StringLength(50)]
        public string StrIva { get; set; }

        [StringLength(50)]
        public string StrCartera { get; set; }

        public short? IntCabeza { get; set; }

        [StringLength(50)]
        public string StrFPago { get; set; }

        public int? IntTipoTercero { get; set; }

        public int? IntRegimenTercero { get; set; }

        [StringLength(50)]
        public string IntBase2 { get; set; }
    }
}
