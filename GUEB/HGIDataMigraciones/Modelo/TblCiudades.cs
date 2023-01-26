namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCiudades
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCiudades()
        {
            TblBodegas = new HashSet<TblBodegas>();
            TblContactos = new HashSet<TblContactos>();
            TblEmpleados = new HashSet<TblEmpleados>();
            TblFletes = new HashSet<TblFletes>();
            TblTerceros = new HashSet<TblTerceros>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCiudad { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrZona { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDivipola { get; set; }

        [StringLength(50)]
        public string StrMunicipio { get; set; }

        [StringLength(50)]
        public string StrDepartamento { get; set; }

        [StringLength(50)]
        public string StrPais { get; set; }

        [StringLength(50)]
        public string StrCodigoPaisIso { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrCentroPoblado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblBodegas> TblBodegas { get; set; }

        public virtual TblZonas TblZonas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblContactos> TblContactos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFletes> TblFletes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTerceros> TblTerceros { get; set; }
    }
}
