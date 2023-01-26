namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVariables
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblVariables()
        {
            TblVariablesDetalle = new HashSet<TblVariablesDetalle>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdVariable { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short? IntValor { get; set; }

        [StringLength(200)]
        public string StrDetalle { get; set; }

        [StringLength(50)]
        public string StrArea { get; set; }

        [StringLength(50)]
        public string StrFrecuencia { get; set; }

        [StringLength(50)]
        public string StrFuente { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblVariablesDetalle> TblVariablesDetalle { get; set; }
    }
}
