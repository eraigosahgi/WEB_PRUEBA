namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMovimientosCaja")]
    public partial class TblMovimientosCaja
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblMovimientosCaja()
        {
            TblDetalleMovCaja = new HashSet<TblDetalleMovCaja>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdRegistroCaja { get; set; }

        [StringLength(50)]
        public string StrIdCaja { get; set; }

        public DateTime? DatFechaA { get; set; }

        [StringLength(15)]
        public string StrIdUsuarioA { get; set; }

        public DateTime? DatFechaC { get; set; }

        [StringLength(15)]
        public string StrIdUsuarioC { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVentas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRecaudos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRetiros { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        public bool? IntEstado { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCajas TblCajas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleMovCaja> TblDetalleMovCaja { get; set; }
    }
}
