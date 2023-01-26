namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblUbicaciones
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblUbicaciones()
        {
            TblConActivos = new HashSet<TblConActivos>();
            TblMaximoMinimo = new HashSet<TblMaximoMinimo>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdUbicacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int IntEstado { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConActivos> TblConActivos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblMaximoMinimo> TblMaximoMinimo { get; set; }
    }
}
