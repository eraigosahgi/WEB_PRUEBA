namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDetalleDocumentosGastos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntRegistro { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCcosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCcosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero2 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrActivo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase2 { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTRet { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrRet { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTIva { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrIva { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTRIva { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrRIva { get; set; }

        public int IntNaturaleza { get; set; }

        [StringLength(500)]
        public string StrDetalle { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCCosto TblCCosto { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }

        public virtual TblPlanContableNIIF TblPlanContableNIIF { get; set; }

        public virtual TblPlanContablePCGA TblPlanContablePCGA { get; set; }

        public virtual TblSubCCosto TblSubCCosto { get; set; }

        public virtual TblSucursales TblSucursales { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
