namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCausas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCausas()
        {
            TblEventos = new HashSet<TblEventos>();
            TblOportunidades = new HashSet<TblOportunidades>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCausa { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int? IntTipo { get; set; }

        public short IntEstado { get; set; }

        public short IntVisibilidad { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEventos> TblEventos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidades> TblOportunidades { get; set; }
    }
}
