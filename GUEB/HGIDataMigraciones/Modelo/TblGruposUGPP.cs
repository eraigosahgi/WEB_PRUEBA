namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblGruposUGPP")]
    public partial class TblGruposUGPP
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblGruposUGPP()
        {
            TblConceptosNom = new HashSet<TblConceptosNom>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdGrupoUGPP { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntAgrupa { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConceptosNom> TblConceptosNom { get; set; }
    }
}
