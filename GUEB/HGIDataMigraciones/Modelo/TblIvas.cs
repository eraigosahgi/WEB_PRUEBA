namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblIvas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblIvas()
        {
            TblProductos = new HashSet<TblProductos>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdIva { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor2 { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductos> TblProductos { get; set; }
    }
}
