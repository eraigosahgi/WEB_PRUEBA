namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDocParametro1
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblDocParametro1()
        {
            TblDocPagos = new HashSet<TblDocPagos>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblRecaudos = new HashSet<TblRecaudos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCodigo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocPagos> TblDocPagos { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblRecaudos> TblRecaudos { get; set; }
    }
}
