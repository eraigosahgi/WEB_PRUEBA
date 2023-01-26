namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDetallePagos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTipoRecibo { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntRecibo { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntRegistro { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        public int IntDocumento { get; set; }

        public int IntCuota { get; set; }

        [StringLength(50)]
        public string StrConcepto { get; set; }

        [StringLength(50)]
        public string StrGrupo { get; set; }

        [StringLength(50)]
        public string StrTipoCartera { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPago { get; set; }

        public short IntGrupo { get; set; }

        [StringLength(50)]
        public string IntDocRef { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero2 { get; set; }

        public int IntNaturaleza { get; set; }

        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase2 { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [StringLength(500)]
        public string StrDetalle { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        public virtual TblConceptosPago TblConceptosPago { get; set; }

        public virtual TblDocPagos TblDocPagos { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }

        public virtual TblPlanContableNIIF TblPlanContableNIIF { get; set; }

        public virtual TblPlanContablePCGA TblPlanContablePCGA { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
