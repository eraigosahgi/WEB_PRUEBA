namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblLotes
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblLotes()
        {
            TblDetalleDocumentos = new HashSet<TblDetalleDocumentos>();
            TblFisico = new HashSet<TblFisico>();
            TblFisicoTmp = new HashSet<TblFisicoTmp>();
        }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrColor { get; set; }

        public DateTime? DatProduccion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuentoMax { get; set; }

        public DateTime? DatVencimiento { get; set; }

        [StringLength(255)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFactor { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUbicacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUltUbicacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuarioUbico { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPeso { get; set; }

        [StringLength(50)]
        public string StrEAN { get; set; }

        [StringLength(50)]
        public string StrSKU { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }

        public int? IntDias { get; set; }

        public int? IntCotizacion { get; set; }

        public int? IntProceso { get; set; }

        public Guid IdSeguridad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPrecio { get; set; }

        public int IntOrden { get; set; }

        public short IntEstado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentos> TblDetalleDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFisico> TblFisico { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFisicoTmp> TblFisicoTmp { get; set; }
    }
}
