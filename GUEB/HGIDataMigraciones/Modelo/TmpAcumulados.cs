namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TmpAcumulados
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntContrato { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntAno { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntMes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor9 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor10 { get; set; }
    }
}
