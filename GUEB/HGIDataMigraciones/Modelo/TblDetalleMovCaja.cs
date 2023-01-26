namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDetalleMovCaja")]
    public partial class TblDetalleMovCaja
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblDetalleMovCaja()
        {
            TblDetalleMovCaja1 = new HashSet<TblDetalleMovCaja1>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdDetReg { get; set; }

        public int? IntIdRegCaja { get; set; }

        [StringLength(50)]
        public string StrIdUsuario { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string IntDocumento { get; set; }

        public int? IntTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        public string StrObs { get; set; }

        public int IntTurno { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblMovimientosCaja TblMovimientosCaja { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleMovCaja1> TblDetalleMovCaja1 { get; set; }
    }
}
