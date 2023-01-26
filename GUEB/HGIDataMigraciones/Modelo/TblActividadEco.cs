namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblActividadEco")]
    public partial class TblActividadEco
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblActividadEco()
        {
            TblActividadEcoTercero = new HashSet<TblActividadEcoTercero>();
            TblTerceros = new HashSet<TblTerceros>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdActividadEco { get; set; }

        [StringLength(250)]
        public string StrDescripcion { get; set; }

        public int? IntTarifaCree { get; set; }

        [StringLength(1)]
        public string Borrar { get; set; }

        [Column(TypeName = "numeric")]
        public decimal DIntTarCree { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTarifasCree TblTarifasCree { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblActividadEcoTercero> TblActividadEcoTercero { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTerceros> TblTerceros { get; set; }
    }
}
