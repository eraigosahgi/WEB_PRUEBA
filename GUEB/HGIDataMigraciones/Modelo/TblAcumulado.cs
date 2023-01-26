namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblAcumulado")]
    public partial class TblAcumulado
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntContrato { get; set; }

        public int? IntDiasH { get; set; }

        public int? IntDiasF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntDiasLaborados { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor9 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValor10 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal intValorW { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
