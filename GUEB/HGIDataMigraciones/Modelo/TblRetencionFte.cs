namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblRetencionFte")]
    public partial class TblRetencionFte
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblRetencionFte()
        {
            TblProductos = new HashSet<TblProductos>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdRetencion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentajePn { get; set; }

        public int IntBaseIca { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentajeIca { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductos> TblProductos { get; set; }
    }
}
