namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTiposTercero")]
    public partial class TblTiposTercero
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTiposTercero()
        {
            TblTerceros = new HashSet<TblTerceros>();
        }

        [Key]
        [StringLength(50)]
        public string IntIdTipoTercero { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short? IntPrecio { get; set; }

        public int IntDiasBloqueoCartera { get; set; }

        public int IntListaValor { get; set; }

        public short IntAgrupa { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidadMinima { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorMinimo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTerceros> TblTerceros { get; set; }
    }
}
