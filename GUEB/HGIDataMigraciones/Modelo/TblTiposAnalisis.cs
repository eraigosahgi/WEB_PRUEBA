namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTiposAnalisis
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTiposAnalisis()
        {
            TblTiposCalificacionAnalisis = new HashSet<TblTiposCalificacionAnalisis>();
        }

        [Key]
        public int IntIdTipoAnalisis { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPonderacion { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTiposCalificacionAnalisis> TblTiposCalificacionAnalisis { get; set; }
    }
}
