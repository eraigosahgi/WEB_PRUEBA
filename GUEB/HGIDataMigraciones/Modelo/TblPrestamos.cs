namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPrestamos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblPrestamos()
        {
            TblSaldosNom = new HashSet<TblSaldosNom>();
        }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        public short IntAno { get; set; }

        public short IntPeriodo { get; set; }

        public int IntValor { get; set; }

        public int IntCuota { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTasa { get; set; }

        [StringLength(200)]
        public string StrObservaciones { get; set; }

        public short IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldosNom> TblSaldosNom { get; set; }
    }
}
