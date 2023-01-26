namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblConActivos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblConActivos()
        {
            TblConDetalleDocumentos = new HashSet<TblConDetalleDocumentos>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdActivo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public DateTime DatFecha { get; set; }

        public int IntVrAdquisicion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrActivoPpal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrGrupo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSerie { get; set; }

        [StringLength(50)]
        public string StrResponsable { get; set; }

        [StringLength(1000)]
        public string StrGarantia { get; set; }

        [StringLength(1000)]
        public string StrPignoracion { get; set; }

        [StringLength(1000)]
        public string StrObservaciones { get; set; }

        public short? IntEstado { get; set; }

        public DateTime? DatFechaRetiro { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaActivo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaDep { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaGasto { get; set; }

        public int IntTiempo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDepreciacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDepPeriodo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrPorDepreciar { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaActivoNiif { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaDepNiif { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaGastoNiif { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaDesmantelamientoNiif { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaDesmantelamientoGastoNiif { get; set; }

        public int IntMetodoNiif { get; set; }

        [Required]
        [StringLength(50)]
        public string IntVariableNiif { get; set; }

        public int IntVidaUtilNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDepreciacionNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDepPeriodoNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrPorDepreciarNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrResidualNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDesmantelamientoNiif { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametro1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUbicacion { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntDesmantelamientoNiif { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrResidual { get; set; }

        public virtual TblActParametro1 TblActParametro1 { get; set; }

        public virtual TblGrupoActivos TblGrupoActivos { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblUbicaciones TblUbicaciones { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConDetalleDocumentos> TblConDetalleDocumentos { get; set; }
    }
}
