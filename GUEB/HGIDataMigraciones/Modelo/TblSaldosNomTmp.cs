namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblSaldosNomTmp")]
    public partial class TblSaldosNomTmp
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
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoAnterior { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIngresos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? InTSalidas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoActual { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCuota { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntCuotaFija { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTasa { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
