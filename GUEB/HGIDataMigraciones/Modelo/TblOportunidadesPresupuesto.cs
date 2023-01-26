namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblOportunidadesPresupuesto")]
    public partial class TblOportunidadesPresupuesto
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblOportunidadesPresupuesto()
        {
            TblOportunidadesEntradas = new HashSet<TblOportunidadesEntradas>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdOportunidadesPresupuesto { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }
    }
}
