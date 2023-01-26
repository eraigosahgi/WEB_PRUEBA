namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblAsambleas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblAsambleas()
        {
            TblAsambleasDetalle = new HashSet<TblAsambleasDetalle>();
        }

        [Key]
        public DateTime DatIdFecha { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntQuorum { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVotaciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAsistentesT { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVotosT { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAsistentes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVotos { get; set; }

        public DateTime? DatApertura { get; set; }

        public DateTime? DatCierre { get; set; }

        public short? IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAsambleasDetalle> TblAsambleasDetalle { get; set; }
    }
}
