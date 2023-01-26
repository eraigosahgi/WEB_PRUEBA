namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTarifasArp")]
    public partial class TblTarifasArp
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTarifasArp()
        {
            TblEmpleados = new HashSet<TblEmpleados>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCodigo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [StringLength(50)]
        public string StrCodTrabajo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }
    }
}
