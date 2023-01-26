namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblMonedas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblMonedas()
        {
            TblCambioMonedas = new HashSet<TblCambioMonedas>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblProductos = new HashSet<TblProductos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdMoneda { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrCodigoMonedaIso { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblCambioMonedas> TblCambioMonedas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblProductos> TblProductos { get; set; }
    }
}
