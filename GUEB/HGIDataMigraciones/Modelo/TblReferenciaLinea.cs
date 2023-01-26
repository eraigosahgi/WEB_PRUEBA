namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblReferenciaLinea")]
    public partial class TblReferenciaLinea
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblReferenciaLinea()
        {
            TblOportunidadesEntradas = new HashSet<TblOportunidadesEntradas>();
            TblReferencias = new HashSet<TblReferencias>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdReferenciaLinea { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblReferencias> TblReferencias { get; set; }
    }
}
