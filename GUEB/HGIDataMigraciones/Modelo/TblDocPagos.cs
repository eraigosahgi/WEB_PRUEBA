namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDocPagos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblDocPagos()
        {
            TblDetallePagos = new HashSet<TblDetallePagos>();
            TblForPagos = new HashSet<TblForPagos>();
        }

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

        public DateTime DatFecha { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string IntVinculado { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntRecibido { get; set; }

        [StringLength(500)]
        public string StrObservaciones { get; set; }

        public short? IntEstado { get; set; }

        public short IntAno { get; set; }

        public short IntPeriodo { get; set; }

        public DateTime DatFechaPago { get; set; }

        public int IntPosFechado { get; set; }

        [StringLength(180)]
        public string StrBeneficiario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntDiferencia { get; set; }

        public short? IntExportado { get; set; }

        [StringLength(50)]
        public string StrCopia { get; set; }

        public DateTime? DatFechaGra { get; set; }

        [StringLength(50)]
        public string StrUsuarioGra { get; set; }

        [StringLength(50)]
        public string IntCaja { get; set; }

        public int? Impresiones { get; set; }

        public int IntActivacion { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametroDoc { get; set; }

        public virtual TblCalendarioAdm TblCalendarioAdm { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetallePagos> TblDetallePagos { get; set; }

        public virtual TblDocParametro1 TblDocParametro1 { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }

        public virtual TblVendedores TblVendedores { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblForPagos> TblForPagos { get; set; }
    }
}
