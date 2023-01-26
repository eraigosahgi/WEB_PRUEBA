namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblClases
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblClases()
        {
            TblDocumentos = new HashSet<TblDocumentos>();
            TblProductos = new HashSet<TblProductos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdClase { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrConcepto { get; set; }

        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        public int IntTipo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdBanco { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdBancoTCredito { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblBancos TblBancos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductos> TblProductos { get; set; }
    }
}
