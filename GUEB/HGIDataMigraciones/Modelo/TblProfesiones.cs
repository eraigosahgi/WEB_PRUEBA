namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblProfesiones
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblProfesiones()
        {
            TblCargoProfesion = new HashSet<TblCargoProfesion>();
            TblContactos = new HashSet<TblContactos>();
            TblEmpleadoProfesion = new HashSet<TblEmpleadoProfesion>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdProfesion { get; set; }

        [StringLength(50)]
        public string Strnombre { get; set; }

        public short? IntEducacion { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCargoProfesion> TblCargoProfesion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblContactos> TblContactos { get; set; }

        public virtual TblEducacion TblEducacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleadoProfesion> TblEmpleadoProfesion { get; set; }
    }
}
