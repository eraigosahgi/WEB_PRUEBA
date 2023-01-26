namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEmpleadoEvaluacion")]
    public partial class TblEmpleadoEvaluacion
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(6)]
        public string StrPeriodo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEvaluacion { get; set; }

        public short? IntCalificacion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }

        public virtual TblEvaluacion TblEvaluacion { get; set; }
    }
}
