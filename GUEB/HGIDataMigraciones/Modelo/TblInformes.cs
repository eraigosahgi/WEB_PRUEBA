namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblInformes
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblInformes()
        {
            TblDetalleInformes = new HashSet<TblDetalleInformes>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdInforme { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrLineaPor { get; set; }

        public short? IntDigitos { get; set; }

        [StringLength(50)]
        public string StrFormato { get; set; }

        [StringLength(50)]
        public string StrLineaAV { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleInformes> TblDetalleInformes { get; set; }
    }
}
