namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblBodegas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblBodegas()
        {
            TblDetalleDocumentos = new HashSet<TblDetalleDocumentos>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblFisico = new HashSet<TblFisico>();
            TblMaximoMinimo = new HashSet<TblMaximoMinimo>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdBodega { get; set; }

        [StringLength(50)]
        public string StrBodega { get; set; }

        [StringLength(50)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrTelefono { get; set; }

        [StringLength(50)]
        public string StrResponsable { get; set; }

        [StringLength(15)]
        public string StrTercero { get; set; }

        public int? IntEstado { get; set; }

        public int? IntListaPrecio { get; set; }

        public int? IntEcommerce { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        public virtual TblCiudades TblCiudades { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentos> TblDetalleDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFisico> TblFisico { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblMaximoMinimo> TblMaximoMinimo { get; set; }
    }
}
