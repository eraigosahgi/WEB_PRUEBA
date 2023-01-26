namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblResponsabilidadesDIAN")]
    public partial class TblResponsabilidadesDIAN
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblResponsabilidadesDIAN()
        {
            TblResponsabilidadesTerceros = new HashSet<TblResponsabilidadesTerceros>();
        }

        [Key]
        [StringLength(10)]
        public string StrIdCodigo { get; set; }

        [StringLength(100)]
        public string StrDescripcion { get; set; }

        public int IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblResponsabilidadesTerceros> TblResponsabilidadesTerceros { get; set; }
    }
}
