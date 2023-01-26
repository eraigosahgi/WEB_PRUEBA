namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblMMFormatos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblMMFormatos()
        {
            TblMMConceptosFormato = new HashSet<TblMMConceptosFormato>();
            TblMMParametros = new HashSet<TblMMParametros>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdFormato { get; set; }

        [StringLength(255)]
        public string StrDescripcion { get; set; }

        public int IntVersion { get; set; }

        public short IntEstado { get; set; }

        public short IntManConcepto { get; set; }

        public short IntManTercero2 { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblMMConceptosFormato> TblMMConceptosFormato { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblMMParametros> TblMMParametros { get; set; }
    }
}
