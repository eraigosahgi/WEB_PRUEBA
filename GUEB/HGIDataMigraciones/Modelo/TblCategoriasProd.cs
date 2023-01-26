namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCategoriasProd")]
    public partial class TblCategoriasProd
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCategoriasProd()
        {
            TblProductosXCategoria = new HashSet<TblProductosXCategoria>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCategoria { get; set; }

        [StringLength(256)]
        public string StrDescripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdCategoriaPadre { get; set; }

        public bool IntEstado { get; set; }

        public bool IntMenu { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductosXCategoria> TblProductosXCategoria { get; set; }
    }
}
