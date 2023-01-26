namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPuesto")]
    public partial class TblPuesto
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblPuesto()
        {
            TblEmpleados = new HashSet<TblEmpleados>();
            TblTurnoLaboradoPeriodo = new HashSet<TblTurnoLaboradoPeriodo>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdPuesto { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTurnoLaboradoPeriodo> TblTurnoLaboradoPeriodo { get; set; }
    }
}
