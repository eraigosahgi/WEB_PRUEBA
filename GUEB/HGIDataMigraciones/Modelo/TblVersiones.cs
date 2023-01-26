namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVersiones
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblVersiones()
        {
            TblAplicativosActualizacion = new HashSet<TblAplicativosActualizacion>();
            TblEventos = new HashSet<TblEventos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdVersion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntEstado { get; set; }

        public short IntVisibilidad { get; set; }

        public DateTime? DatFecha { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAplicativosActualizacion> TblAplicativosActualizacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEventos> TblEventos { get; set; }
    }
}
