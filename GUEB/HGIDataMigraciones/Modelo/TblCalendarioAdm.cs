namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCalendarioAdm")]
    public partial class TblCalendarioAdm
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCalendarioAdm()
        {
            TblConDocumentos = new HashSet<TblConDocumentos>();
            TblDocPagos = new HashSet<TblDocPagos>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblFisico = new HashSet<TblFisico>();
            TblSaldosBancos = new HashSet<TblSaldosBancos>();
            TblVariablesDetalle = new HashSet<TblVariablesDetalle>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? DatFechaInicial { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? DatFechaFinal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCambio { get; set; }

        public short? IntPer { get; set; }

        public short? IntMes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPaaG { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTasa { get; set; }

        public int? IntDias { get; set; }

        public int? IntFestivos { get; set; }

        [StringLength(100)]
        public string StrTexto1 { get; set; }

        [StringLength(100)]
        public string StrTexto2 { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConDocumentos> TblConDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocPagos> TblDocPagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFisico> TblFisico { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldosBancos> TblSaldosBancos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblVariablesDetalle> TblVariablesDetalle { get; set; }
    }
}
