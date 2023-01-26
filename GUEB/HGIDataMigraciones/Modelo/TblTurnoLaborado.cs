namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTurnoLaborado")]
    public partial class TblTurnoLaborado
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 4, TypeName = "date")]
        public DateTime DatFecha { get; set; }

        public int IntTurno { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
