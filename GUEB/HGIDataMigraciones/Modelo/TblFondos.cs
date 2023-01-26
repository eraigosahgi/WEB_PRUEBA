namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblFondos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblFondos()
        {
            TblEmpleados = new HashSet<TblEmpleados>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdFondo { get; set; }

        [StringLength(100)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrNit { get; set; }

        [StringLength(1)]
        public string StrDv { get; set; }

        public short? IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }
    }
}
