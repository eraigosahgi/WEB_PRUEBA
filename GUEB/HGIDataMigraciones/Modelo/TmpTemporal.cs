namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpTemporal")]
    public partial class TmpTemporal
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntNomina { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorbase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHoras { get; set; }

        public short? IntHorasDia { get; set; }

        public short? IntMarcado { get; set; }
    }
}
