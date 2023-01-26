namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCargos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCargos()
        {
            TblCargoProfesion = new HashSet<TblCargoProfesion>();
            TblContactosCargo = new HashSet<TblContactosCargo>();
            TblEmpleados = new HashSet<TblEmpleados>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCargo { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        public string TxtFunciones { get; set; }

        public string TxtPerfil { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCargoProfesion> TblCargoProfesion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblContactosCargo> TblContactosCargo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }
    }
}
