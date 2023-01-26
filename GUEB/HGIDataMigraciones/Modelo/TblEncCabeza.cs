namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEncCabeza")]
    public partial class TblEncCabeza
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblEncCabeza()
        {
            TblEncDetalle = new HashSet<TblEncDetalle>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEncuesta { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntNroEncuesta { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrReferencia { get; set; }

        [StringLength(50)]
        public string StrUsuario { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrRespondio { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEncuestas TblEncuestas { get; set; }

        public virtual TblReferencias TblReferencias { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEncDetalle> TblEncDetalle { get; set; }
    }
}
