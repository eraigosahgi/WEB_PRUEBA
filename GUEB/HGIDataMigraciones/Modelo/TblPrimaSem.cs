namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPrimaSem")]
    public partial class TblPrimaSem
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntSemestre { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        public int? IntDocumento { get; set; }

        public short? IntDias { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSalario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
