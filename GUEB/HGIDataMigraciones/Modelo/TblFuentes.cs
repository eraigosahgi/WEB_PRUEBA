namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblFuentes
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblFuentes()
        {
            TblOportunidadesEntradas = new HashSet<TblOportunidadesEntradas>();
        }

        [Key]
        [StringLength(50)]
        public string IdFuente { get; set; }

        [StringLength(50)]
        public string Descripcion { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }
    }
}
