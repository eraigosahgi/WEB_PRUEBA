namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblConceptosPago")]
    public partial class TblConceptosPago
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblConceptosPago()
        {
            TblDetallePagos = new HashSet<TblDetallePagos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdConceptoPago { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short? IntTipoConcepto { get; set; }

        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        public int? IntOperacion { get; set; }

        public short? IntCartera { get; set; }

        public int? IntComision { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        public short IntActualizaValor { get; set; }

        public short IntValidasaldocartera { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetallePagos> TblDetallePagos { get; set; }
    }
}
