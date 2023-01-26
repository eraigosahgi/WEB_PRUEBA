namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTurnos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTurnos()
        {
            TblEmpleados = new HashSet<TblEmpleados>();
            TblNovedadesTurnoG = new HashSet<TblNovedadesTurnoG>();
            TblNovedadesTurnoP = new HashSet<TblNovedadesTurnoP>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdTurno { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string IntHoraI { get; set; }

        [StringLength(50)]
        public string IntHoraF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasBase { get; set; }

        public short? IntTrabajaFestivos { get; set; }

        public short? IntCompensaFestivos { get; set; }

        public short? IntBaseFactura { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTiempoTurno { get; set; }

        public int IntTiempo { get; set; }

        public Guid IdSeguridad { get; set; }

        public short? IntDescanso { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesTurnoG> TblNovedadesTurnoG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesTurnoP> TblNovedadesTurnoP { get; set; }
    }
}
