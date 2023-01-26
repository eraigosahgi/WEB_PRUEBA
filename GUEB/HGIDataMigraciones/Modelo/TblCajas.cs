namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblCajas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCajas()
        {
            TblMovimientosCaja = new HashSet<TblMovimientosCaja>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdCaja { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public bool? IntActiva { get; set; }

        public bool? IntEstado { get; set; }

        public bool? IntActivaTope { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorTope { get; set; }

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

        public DateTime? DatFechaA { get; set; }

        [StringLength(50)]
        public string StrIdUsuarioA { get; set; }

        public DateTime? DatFechaC { get; set; }

        [StringLength(50)]
        public string StrIdUsuarioC { get; set; }

        public bool? IntEstado2 { get; set; }

        [StringLength(50)]
        public string StrIdUsuarioO { get; set; }

        public int? Intturno { get; set; }

        public DateTime? DatFechaO { get; set; }

        public short IntPermiteCierreSaldo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblMovimientosCaja> TblMovimientosCaja { get; set; }
    }
}
