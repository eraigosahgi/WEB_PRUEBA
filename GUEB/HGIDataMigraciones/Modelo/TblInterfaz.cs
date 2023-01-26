namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblInterfaz")]
    public partial class TblInterfaz
    {
        [Key]
        public int IntId { get; set; }

        public int? IntOrigen { get; set; }

        public int? IntSeccion { get; set; }

        public int? IntEmpresa { get; set; }

        [StringLength(6)]
        public string StrComprobante { get; set; }

        public int? IntDocumento { get; set; }

        public int? IntAno { get; set; }

        public int? IntPeriodo { get; set; }

        public DateTime? DatFecha { get; set; }

        public short? IntForPago { get; set; }

        [StringLength(50)]
        public string StrBanco { get; set; }

        [StringLength(50)]
        public string StrConcepto { get; set; }

        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDocRef { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrTercero2 { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [StringLength(50)]
        public string StrActivo { get; set; }

        [StringLength(500)]
        public string StrDetalle { get; set; }

        public short? IntNaturaleza { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntBase2 { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntEstado { get; set; }
    }
}
