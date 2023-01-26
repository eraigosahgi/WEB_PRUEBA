namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTiposEvento")]
    public partial class TblTiposEvento
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTiposEvento()
        {
            TblDocumentos = new HashSet<TblDocumentos>();
            TblEstadosXTipoEvento = new HashSet<TblEstadosXTipoEvento>();
            TblEventos = new HashSet<TblEventos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdTipo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntTipo { get; set; }

        public short IntControl { get; set; }

        public int IntValor { get; set; }

        public short IntEstado { get; set; }

        public short IntVisibilidad { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEstadosXTipoEvento> TblEstadosXTipoEvento { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEventos> TblEventos { get; set; }
    }
}
